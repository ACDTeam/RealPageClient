namespace Shane32.RealPageClient.Api;

internal sealed class AllowlistConfiguration
{
    public string[] AllowedOrigins { get; init; } = [];
    public AllowedProperty[] AllowedProperties { get; init; } = [];

    public string[] GetAllowedOrigins() => AllowedOrigins.Select(NormalizeOrigin).Distinct(StringComparer.Ordinal).ToArray();

    public Dictionary<string, AllowedProperty> GetAllowedProperties()
    {
        var properties = new Dictionary<string, AllowedProperty>(StringComparer.Ordinal);

        foreach (var property in AllowedProperties) {
            if (string.IsNullOrWhiteSpace(property.Id) || property.Id is "." or ".." ||
                property.Id.Contains('/') || property.Id.Contains('\\') || !properties.TryAdd(property.Id, property)) {
                throw new InvalidOperationException(
                    "AllowedProperties must have unique, non-empty Id values that fit in one URL path segment.");
            }

            if (property.PropertyId <= 0 || property.PmcId <= 0)
                throw new InvalidOperationException("AllowedProperties must have positive PropertyId and PmcId values.");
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
        public string Id { get; init; } = "";
        public int PropertyId { get; init; }
        public int PmcId { get; init; }
    }
}
