using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shane32.RealPageClient.Api;

namespace Shane32.RealPageClient.Tests;

public sealed class AvailabilityApiTests
{
    private const string ORIGIN = "https://brushwatson.example";
    private const string OTHER_ORIGIN = "https://other.example";
    private const string UNITS_PATH = "/api/properties/brush-watson/units";

    private readonly TestTimeProvider _time = new();
    private readonly TestSource _source = new();

    [Fact]
    public async Task EnforcesAllowlistsAndServesOnlyPublicUnitFields()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();
        using var forbiddenOrigin = await GetAsync(client, UNITS_PATH, OTHER_ORIGIN);
        using var unknownProperty = await GetAsync(client, "/api/properties/unknown/units", ORIGIN);
        using var internalPropertyId = await GetAsync(client, "/api/properties/123/units", ORIGIN);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenOrigin.StatusCode);
        Assert.False(forbiddenOrigin.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.Equal(HttpStatusCode.NotFound, unknownProperty.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, internalPropertyId.StatusCode);
        Assert.Equal(0, _source.Calls);

        using var preflight = new HttpRequestMessage(HttpMethod.Options, UNITS_PATH);
        preflight.Headers.Add("Origin", ORIGIN);
        preflight.Headers.Add("Access-Control-Request-Method", "GET");
        using var allowedPreflight = await client.SendAsync(preflight);
        Assert.Equal(ORIGIN, Assert.Single(allowedPreflight.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.Equal(0, _source.Calls);

        using var available = await GetAsync(client, UNITS_PATH, ORIGIN);
        Assert.Equal(HttpStatusCode.OK, available.StatusCode);
        Assert.Equal(ORIGIN, Assert.Single(available.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.True(available.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await available.Content.ReadAsStringAsync());
        var entries = json.RootElement.EnumerateArray().ToArray();
        var unit = Assert.Single(entries);
        Assert.Equal("101", unit.GetProperty("unitNumber").GetString());
        Assert.Equal("AA", unit.GetProperty("floorPlanCode").GetString());
        Assert.Equal(JsonValueKind.Null, unit.GetProperty("buildingNumber").ValueKind);
        Assert.Equal(3, unit.EnumerateObject().Count());
        Assert.Equal(1, _source.Calls);
        Assert.Equal(123, _source.LastPropertyId);
        Assert.Equal(42, _source.LastPmcId);

        using var otherProperty = await GetAsync(client, "/api/properties/other-property/units", ORIGIN);
        Assert.Equal(HttpStatusCode.OK, otherProperty.StatusCode);
        Assert.Equal(2, _source.Calls);
        Assert.Equal(123, _source.LastPropertyId);
        Assert.Equal(67, _source.LastPmcId);
    }

    [Fact]
    public async Task CoalescesConcurrentRefreshesAndExpiresAtFourHours()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();
        var requests = Enumerable.Range(0, 8).Select(_ => client.GetAsync(UNITS_PATH)).ToArray();
        foreach (var response in await Task.WhenAll(requests)) {
            using (response) {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        Assert.Equal(1, _source.Calls);
        _time.Now += TimeSpan.FromHours(4) - TimeSpan.FromTicks(1);
        using var stillFresh = await client.GetAsync(UNITS_PATH);
        Assert.Equal(HttpStatusCode.OK, stillFresh.StatusCode);
        Assert.Equal(1, _source.Calls);

        _time.Now += TimeSpan.FromTicks(1);
        _source.Fail = true;
        using var failed = await client.GetAsync(UNITS_PATH);
        Assert.Equal(HttpStatusCode.BadGateway, failed.StatusCode);
        Assert.Equal(2, _source.Calls);

        _source.Fail = false;
        using var recovered = await client.GetAsync(UNITS_PATH);
        Assert.Equal(HttpStatusCode.OK, recovered.StatusCode);
        Assert.Equal(3, _source.Calls);
    }

    [Fact]
    public async Task ClearsCacheAcrossRestartsAndAppliesAllowlistChanges()
    {
        await using (var factory = CreateFactory()) {
            using var client = factory.CreateClient();
            using var response = await client.GetAsync(UNITS_PATH);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, _source.Calls);
            Assert.Equal(42, _source.LastPmcId);
        }

        await using (var factory = CreateFactory()) {
            using var client = factory.CreateClient();
            using var response = await client.GetAsync(UNITS_PATH);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(2, _source.Calls);
        }

        await using (var factory = CreateFactory(OTHER_ORIGIN, "45")) {
            using var client = factory.CreateClient();
            using var removedOrigin = await GetAsync(client, UNITS_PATH, ORIGIN);
            using var newOrigin = await GetAsync(client, UNITS_PATH, OTHER_ORIGIN);
            Assert.Equal(HttpStatusCode.Forbidden, removedOrigin.StatusCode);
            Assert.Equal(HttpStatusCode.OK, newOrigin.StatusCode);
            Assert.Equal(3, _source.Calls);
            Assert.Equal(45, _source.LastPmcId);
        }

        await using (var factory = CreateFactory(pmcId: null)) {
            using var client = factory.CreateClient();
            using var removedProperty = await client.GetAsync(UNITS_PATH);
            Assert.Equal(HttpStatusCode.NotFound, removedProperty.StatusCode);
            Assert.Equal(3, _source.Calls);
        }

        await using (var factory = CreateFactory(OTHER_ORIGIN, "45")) {
            using var client = factory.CreateClient();
            using var restoredProperty = await client.GetAsync(UNITS_PATH);
            Assert.Equal(HttpStatusCode.OK, restoredProperty.StatusCode);
            Assert.Equal(4, _source.Calls);
        }
    }

    private WebApplicationFactory<IAvailableUnitsSource> CreateFactory(string origin = ORIGIN, string? pmcId = "42")
    {
        var settings = new Dictionary<string, string?> {
            ["AvailabilityApi:AllowedOrigins:0"] = origin,
            ["RealPage:ApiKey"] = "unused-test-key",
        };

        if (pmcId != null) {
            settings["AvailabilityApi:AllowedProperties:0:Id"] = "brush-watson";
            settings["AvailabilityApi:AllowedProperties:0:PropertyId"] = "123";
            settings["AvailabilityApi:AllowedProperties:0:PmcId"] = pmcId;
            settings["AvailabilityApi:AllowedProperties:1:Id"] = "other-property";
            settings["AvailabilityApi:AllowedProperties:1:PropertyId"] = "123";
            settings["AvailabilityApi:AllowedProperties:1:PmcId"] = "67";
        }

        return new AvailabilityApiFactory(settings, _source, _time);
    }

    private sealed class AvailabilityApiFactory(
        Dictionary<string, string?> settings,
        IAvailableUnitsSource source,
        TimeProvider time) : WebApplicationFactory<IAvailableUnitsSource>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(settings));
            builder.ConfigureTestServices(services => {
                services.AddSingleton(source);
                services.AddSingleton(time);
            });
        }
    }

    private static async Task<HttpResponseMessage> GetAsync(HttpClient client, string path, string origin)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("Origin", origin);
        return await client.SendAsync(request);
    }

    private sealed class TestTimeProvider : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class TestSource : IAvailableUnitsSource
    {
        private int _calls;

        public int Calls => Volatile.Read(ref _calls);
        public int LastPropertyId { get; private set; }
        public int LastPmcId { get; private set; }
        public bool Fail { get; set; }

        public async Task<IReadOnlyList<AvailableUnit>> GetAsync(int propertyId, int pmcId, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _calls);
            LastPropertyId = propertyId;
            LastPmcId = pmcId;
            await Task.Delay(25, cancellationToken);
            if (Fail)
                throw new RealPageUnavailableException();

            return [new AvailableUnit("101", "AA", null)];
        }
    }
}
