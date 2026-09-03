using System.ServiceModel;
using System.Xml;
using Microsoft.Extensions.Options;
using PublicListCriterion = global::Shane32.RealPageClient.Models.ListCriterion;
using PublicOptions = global::Shane32.RealPageClient.RealPageClientOptions;
using PublicUnitListCriteria = global::Shane32.RealPageClient.Models.UnitListCriteria;

namespace Shane32.RealPageClient.Internal.PricingAndAvailability;

internal sealed class ServiceSoapClientFactory
{
    private readonly IOptions<PublicOptions> _options;

    public ServiceSoapClientFactory(IOptions<PublicOptions> options)
    {
        _options = options;
    }

    public string ApiKey => _options.Value.ApiKey;

    public (int SiteId, int PmcId) ResolveIdentifiers(int? siteId, int? pmcId)
    {
        var options = _options.Value;
        var effectiveSiteId = siteId ?? options.SiteId;
        var effectivePmcId = pmcId ?? options.PmcId;

        if (!effectiveSiteId.HasValue || effectiveSiteId.Value <= 0)
            throw new InvalidOperationException("A site ID must be supplied to the call or configured in RealPageClientOptions.");
        if (!effectivePmcId.HasValue || effectivePmcId.Value <= 0)
            throw new InvalidOperationException("A PMC ID must be supplied to the call or configured in RealPageClientOptions.");

        return (effectiveSiteId.Value, effectivePmcId.Value);
    }

    public ServiceSoapClient CreateClient()
    {
        var options = _options.Value;
        var securityMode = options.Endpoint.Scheme == Uri.UriSchemeHttps
            ? BasicHttpSecurityMode.Transport
            : BasicHttpSecurityMode.None;
        var binding = new BasicHttpBinding(securityMode) {
            AllowCookies = true,
            CloseTimeout = options.Timeout,
            MaxBufferSize = int.MaxValue,
            MaxReceivedMessageSize = int.MaxValue,
            OpenTimeout = options.Timeout,
            ReaderQuotas = XmlDictionaryReaderQuotas.Max,
            ReceiveTimeout = options.Timeout,
            SendTimeout = options.Timeout,
        };
        var client = new ServiceSoapClient(binding, new EndpointAddress(options.Endpoint));
        return client;
    }

    public static UserAuthInfo CreateUserAuthInfo(int siteId, int pmcId)
    {
        return new UserAuthInfo {
            PmcID = pmcId,
            SiteID = siteId,
        };
    }

    public static CallBackAuthInfo CreateCallBackAuthInfo(int siteId, int pmcId)
    {
        return new CallBackAuthInfo {
            PmcID = pmcId,
            SiteID = siteId,
        };
    }

    public static ListCriterion[]? CreateListCriteria(
        IEnumerable<PublicListCriterion>? criteria,
        int siteId,
        int pmcId)
    {
        if (criteria == null)
            return null;

        return criteria.Select(item => new ListCriterion {
            MaxValue = item.MaxValue,
            MinValue = item.MinValue,
            Name = item.Name,
            PmcID = pmcId,
            SingleValue = item.SingleValue,
            SiteID = siteId,
        }).ToArray();
    }

    public static ListCriterion[]? CreateUnitListCriteria(
        IEnumerable<PublicUnitListCriteria>? criteria,
        int siteId,
        int pmcId)
    {
        if (criteria == null)
            return null;

        return criteria.Select(item => new ListCriterion {
            MaxValue = item.MaxValue,
            MinValue = item.MinValue,
            Name = item.Name.ToString(),
            PmcID = pmcId,
            SingleValue = item.SingleValue,
            SiteID = siteId,
        }).ToArray();
    }
}
