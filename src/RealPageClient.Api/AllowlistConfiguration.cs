using Microsoft.EntityFrameworkCore;

namespace Shane32.RealPageClient.Api;

internal sealed class AllowlistConfiguration
{
    public string[] AllowedOrigins { get; init; } = [];
    public AllowedProperty[] AllowedProperties { get; init; } = [];

    public async Task<string[]> SynchronizeAsync(AvailabilityDatabase database, CancellationToken cancellationToken)
    {
        var configuredOrigins = AllowedOrigins.Select(NormalizeOrigin).ToHashSet(StringComparer.Ordinal);
        var configuredProperties = new Dictionary<int, AllowedProperty>();

        foreach (var property in AllowedProperties) {
            if (property.PropertyId <= 0 || property.PmcId <= 0 || !configuredProperties.TryAdd(property.PropertyId, property)) {
                throw new InvalidOperationException(
                    "AllowedProperties must have unique, positive PropertyId values and positive PmcId values.");
            }
        }

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        var databaseOrigins = await database.AllowedOrigins.ToListAsync(cancellationToken);
        database.AllowedOrigins.RemoveRange(databaseOrigins.Where(entry => !configuredOrigins.Contains(entry.Origin)));
        database.AllowedOrigins.AddRange(configuredOrigins
            .Except(databaseOrigins.Select(entry => entry.Origin), StringComparer.Ordinal)
            .Select(origin => new AllowedOrigin { Origin = origin }));

        var databaseProperties = await database.AllowedProperties.ToListAsync(cancellationToken);
        foreach (var property in databaseProperties) {
            if (!configuredProperties.Remove(property.PropertyId, out var configured)) {
                database.AllowedProperties.Remove(property);
            } else if (property.PmcId != configured.PmcId) {
                await database.UnitCaches.Where(entry => entry.PropertyId == property.PropertyId).ExecuteDeleteAsync(cancellationToken);
                property.PmcId = configured.PmcId;
            }
        }

        database.AllowedProperties.AddRange(configuredProperties.Values);
        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await database.AllowedOrigins.Select(entry => entry.Origin).ToArrayAsync(cancellationToken);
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
}
