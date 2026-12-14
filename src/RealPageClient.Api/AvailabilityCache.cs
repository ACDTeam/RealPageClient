using System.Collections.Concurrent;
using System.Text.Json;

namespace Shane32.RealPageClient.Api;

internal sealed class AvailabilityCache(
    AllowlistConfiguration allowlist,
    IAvailableUnitsSource source,
    TimeProvider timeProvider)
{
    private static readonly TimeSpan _lifetime = TimeSpan.FromHours(4);
    private readonly Dictionary<int, int> _allowedProperties = allowlist.GetAllowedProperties();
    private readonly ConcurrentDictionary<int, CachedAvailability> _entries = new();

    // A refresh lock is allocated only after the property passes the allowlist.
    private readonly ConcurrentDictionary<int, SemaphoreSlim> _refreshLocks = new();

    public async Task<string?> GetAsync(int propertyId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_allowedProperties.TryGetValue(propertyId, out var pmcId))
            return null;

        var payload = ReadFresh(propertyId);
        if (payload != null)
            return payload;

        var refreshLock = _refreshLocks.GetOrAdd(propertyId, static _ => new SemaphoreSlim(1, 1));
        await refreshLock.WaitAsync(cancellationToken);
        try {
            payload = ReadFresh(propertyId);
            if (payload != null)
                return payload;

            var units = await source.GetAsync(propertyId, pmcId, cancellationToken);
            var fetchedAt = timeProvider.GetUtcNow();
            payload = JsonSerializer.Serialize(units, JsonSerializerOptions.Web);
            _entries[propertyId] = new CachedAvailability(fetchedAt, payload);
            return payload;
        } finally {
            refreshLock.Release();
        }
    }

    private string? ReadFresh(int propertyId)
    {
        if (!_entries.TryGetValue(propertyId, out var entry))
            return null;

        var age = timeProvider.GetUtcNow() - entry.FetchedAt;
        return age >= TimeSpan.Zero && age < _lifetime ? entry.Payload : null;
    }

    private sealed record CachedAvailability(DateTimeOffset FetchedAt, string Payload);
}
