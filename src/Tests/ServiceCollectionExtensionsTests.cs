using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shane32.RealPageClient;
using Shane32.RealPageClient.Internal.PricingAndAvailability;
using PublicListCriterion = global::Shane32.RealPageClient.Models.ListCriterion;

namespace Shane32.RealPageClient.Tests;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddRealPageClient_configures_options()
    {
        var services = new ServiceCollection();

        services.AddRealPageClient(options => {
            options.ApiKey = "api-key";
            options.SiteId = 123;
            options.PmcId = 456;
        });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<RealPageClientOptions>>().Value;
        Assert.Equal("api-key", options.ApiKey);
        Assert.Equal(123, options.SiteId);
        Assert.Equal(456, options.PmcId);
        Assert.Equal(new Uri(RealPageClientOptions.DefaultEndpoint), options.Endpoint);
    }

    [Fact]
    public void AddRealPageClient_rejects_invalid_options()
    {
        var services = new ServiceCollection();
        services.AddRealPageClient();

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<RealPageClientOptions>>();
        var exception = Assert.Throws<OptionsValidationException>(() => options.Value);

        Assert.Contains(exception.Failures, failure => failure.Contains(nameof(RealPageClientOptions.ApiKey)));
    }

    [Fact]
    public void RealPageClient_options_do_not_require_default_identifiers()
    {
        var services = new ServiceCollection();
        services.AddRealPageClient(options => options.ApiKey = "api-key");

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<RealPageClientOptions>>().Value;
        var factory = new ServiceSoapClientFactory(Options.Create(options));
        var identifiers = factory.ResolveIdentifiers(siteId: 5044729, pmcId: 1182800);

        Assert.Null(options.SiteId);
        Assert.Null(options.PmcId);
        Assert.Equal(5044729, identifiers.SiteId);
        Assert.Equal(1182800, identifiers.PmcId);
    }

    [Fact]
    public void AddRealPageClient_rejects_a_null_configuration_delegate()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentNullException>(() => services.AddRealPageClient((Action<RealPageClientOptions>)null!));
    }

    [Fact]
    public void AddRealPageClient_rejects_a_null_configuration_section()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentNullException>(() => services.AddRealPageClient((IConfiguration)null!));
    }

    [Fact]
    public void AddRealPageClient_configures_options_from_configuration_section()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> {
                ["ApiKey"] = "api-key",
                ["SiteId"] = "123",
                ["PmcId"] = "456",
                ["Timeout"] = "00:00:30",
            })
            .Build();

        var services = new ServiceCollection();
        services.AddRealPageClient(configuration);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<RealPageClientOptions>>().Value;
        Assert.Equal("api-key", options.ApiKey);
        Assert.Equal(123, options.SiteId);
        Assert.Equal(456, options.PmcId);
        Assert.Equal(TimeSpan.FromSeconds(30), options.Timeout);
    }

    [Fact]
    public void AddRealPageClient_configures_the_service_client_and_authentication_headers()
    {
        var timeout = TimeSpan.FromSeconds(30);
        var services = new ServiceCollection();
        services.AddRealPageClient(options => {
            options.ApiKey = "api-key";
            options.SiteId = 123;
            options.PmcId = 456;
            options.Timeout = timeout;
        });

        using var provider = services.BuildServiceProvider();
        var factory = new ServiceSoapClientFactory(
            provider.GetRequiredService<IOptions<RealPageClientOptions>>());
        var client = factory.CreateClient();
        Assert.IsType<ServiceSoapClient>(client);

        var identifiers = factory.ResolveIdentifiers(siteId: null, pmcId: null);

        var userAuthInfo = ServiceSoapClientFactory.CreateUserAuthInfo(identifiers.SiteId, identifiers.PmcId);
        Assert.Equal("api-key", factory.ApiKey);
        Assert.Null(userAuthInfo.UserName);
        Assert.Null(userAuthInfo.Password);
        Assert.Equal(123, userAuthInfo.SiteID);
        Assert.Equal(456, userAuthInfo.PmcID);
        Assert.Null(userAuthInfo.InternalUser);

        var callBackAuthInfo = ServiceSoapClientFactory.CreateCallBackAuthInfo(identifiers.SiteId, identifiers.PmcId);
        Assert.Null(callBackAuthInfo.App);
        Assert.Null(callBackAuthInfo.SessionID);
        Assert.Null(callBackAuthInfo.EncryptionKey);
        Assert.Equal(123, callBackAuthInfo.SiteID);
        Assert.Equal(456, callBackAuthInfo.PmcID);

        var criterion = Assert.Single(ServiceSoapClientFactory.CreateListCriteria(new[] {
            new PublicListCriterion {
                Name = "Bedrooms",
                SingleValue = "2",
                MinValue = "1",
                MaxValue = "3",
            },
        }, identifiers.SiteId, identifiers.PmcId)!);
        Assert.Equal("Bedrooms", criterion.Name);
        Assert.Equal("2", criterion.SingleValue);
        Assert.Equal("1", criterion.MinValue);
        Assert.Equal("3", criterion.MaxValue);
        Assert.Equal(123, criterion.SiteID);
        Assert.Equal(456, criterion.PmcID);

        var siteOverride = factory.ResolveIdentifiers(siteId: 5044729, pmcId: null);
        Assert.Equal(5044729, siteOverride.SiteId);
        Assert.Equal(456, siteOverride.PmcId);

        var pmcOverride = factory.ResolveIdentifiers(siteId: null, pmcId: 1182800);
        Assert.Equal(123, pmcOverride.SiteId);
        Assert.Equal(1182800, pmcOverride.PmcId);
    }
}
