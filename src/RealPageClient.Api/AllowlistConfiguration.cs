namespace Shane32.RealPageClient.Api;

internal sealed class AllowlistConfiguration
{
    public string[] AllowedOrigins { get; init; } = [];
    public AllowedProperty[] AllowedProperties { get; init; } = [];

    public string[] GetAllowedOrigins() => AllowedOrigins.Select(NormalizeOrigin).Distinct(StringComparer.Ordinal).ToArray();

    public Dictionary<int, int> GetAllowedProperties()
    {
        var properties = new Dictionary<int, int>();

        foreach (var property in AllowedProperties) {
            if (property.PropertyId <= 0 || property.PmcId <= 0 || !properties.TryAdd(property.PropertyId, property.PmcId)) {
                throw new InvalidOperationException(
                    "AllowedProperties must have unique, positive PropertyId values and positive PmcId values.");
            }
        }

        return properties;
    }

    private static string NormalizeOrigin(string origin)
    {
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) ||
            uri.Host.Length == 0 || uri.UserInfo.Length != 0 || uri.AbsolutePath != "/" ||
            uri.Query.Length != 0 || uri.Fragment.Length != 0) {
            throw new InvalidOperationException(
                "AllowedOrigins must contain HTTP or HTTPS origins with no path, query, fragment, or credentials.");
        }

        return new UriBuilder(uri) { Host = uri.IdnHost }.Uri.GetLeftPart(UriPartial.Authority);
    }

    public sealed class AllowedProperty
    {
        public int PropertyId { get; init; }
        public int PmcId { get; init; }
    }
}
