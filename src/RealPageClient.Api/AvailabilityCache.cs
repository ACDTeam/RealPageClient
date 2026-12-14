using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Shane32.RealPageClient.Api;

internal sealed class AvailabilityCache(
    IDbContextFactory<AvailabilityDatabase> databases,
    IAvailableUnitsSource source,
    TimeProvider timeProvider)
{
    private static readonly TimeSpan _lifetime = TimeSpan.FromHours(4);

    // A refresh lock is allocated only after the property passes the allowlist.
    private readonly ConcurrentDictionary<int, SemaphoreSlim> _refreshLocks = new();

    public async Task<string?> GetAsync(int propertyId, CancellationToken cancellationToken)
    {
        await using var database = await databases.CreateDbContextAsync(cancellationToken);
        var property = await database.AllowedProperties.AsNoTracking()
            .SingleOrDefaultAsync(entry => entry.PropertyId == propertyId, cancellationToken);
        if (property == null)
            return null;

        var payload = await ReadFreshAsync(database, property, cancellationToken);
        if (payload != null)
            return payload;

        var refreshLock = _refreshLocks.GetOrAdd(propertyId, static _ => new SemaphoreSlim(1, 1));
        await refreshLock.WaitAsync(cancellationToken);
        try {
            payload = await ReadFreshAsync(database, property, cancellationToken);
            if (payload != null)
                return payload;

            var units = await source.GetAsync(propertyId, property.PmcId, cancellationToken);
            var fetchedUtcTicks = timeProvider.GetUtcNow().UtcTicks;
            payload = JsonSerializer.Serialize(units, JsonSerializerOptions.Web);

            await database.Database.ExecuteSqlAsync($"""
                INSERT INTO UnitCaches (PropertyId, PmcId, FetchedUtcTicks, Payload)
                VALUES ({propertyId}, {property.PmcId}, {fetchedUtcTicks}, {payload})
                ON CONFLICT(PropertyId) DO UPDATE SET
                  PmcId = excluded.PmcId, FetchedUtcTicks = excluded.FetchedUtcTicks, Payload = excluded.Payload;
                """, cancellationToken);

            return payload;
        } finally {
            refreshLock.Release();
        }
    }

    private Task<string?> ReadFreshAsync(AvailabilityDatabase database, AllowedProperty property, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        return database.UnitCaches
            .Where(entry => entry.PropertyId == property.PropertyId && entry.PmcId == property.PmcId &&
                entry.FetchedUtcTicks > now.UtcTicks - _lifetime.Ticks && entry.FetchedUtcTicks <= now.UtcTicks)
            .Select(entry => entry.Payload)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
