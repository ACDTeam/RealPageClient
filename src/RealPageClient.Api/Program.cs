using Microsoft.Extensions.DependencyInjection.Extensions;
using Shane32.RealPageClient;
using Shane32.RealPageClient.Api;

var builder = WebApplication.CreateBuilder(args);

// Register the in-memory cache, RealPage client, and API services.
builder.Services.AddCors();
builder.Services.AddSingleton(services => services.GetRequiredService<IConfiguration>()
    .GetSection("AvailabilityApi").Get<AllowlistConfiguration>() ?? new());
builder.Services.AddRealPageClient(builder.Configuration.GetSection(RealPageClientOptions.ConfigurationSectionName));
builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.TryAddSingleton<IAvailableUnitsSource, AvailableUnitsSource>();
builder.Services.AddSingleton<AvailabilityCache>();

var app = builder.Build();

// Load and validate the configured allowlists before serving requests.
var allowedOrigins = app.Services.GetRequiredService<AllowlistConfiguration>().GetAllowedOrigins();
var cache = app.Services.GetRequiredService<AvailabilityCache>();
var originSet = allowedOrigins.ToHashSet(StringComparer.Ordinal);
app.Use(async (context, next) => {
    if (context.Request.Headers.TryGetValue("Origin", out var origins) &&
        (origins.Count != 1 || !originSet.Contains(origins[0]!))) {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }

    await next(context);
});
app.UseCors(policy => policy.WithOrigins(allowedOrigins).WithMethods(HttpMethods.Get));

app.MapGet("/api/properties/{id}/units", async (
    string id,
    HttpContext context,
    CancellationToken cancellationToken) => {
        context.Response.Headers.CacheControl = "no-store";

        try {
            var payload = await cache.GetAsync(id, cancellationToken);
            return payload == null ? Results.NotFound() : Results.Text(payload, "application/json");
        } catch (RealPageUnavailableException) {
            return Results.Problem("RealPage availability is temporarily unavailable.", statusCode: StatusCodes.Status502BadGateway);
        }
    });

await app.RunAsync();
