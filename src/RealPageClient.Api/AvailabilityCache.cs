using System.Collections.Concurrent;
using System.Text.Json;

namespace Shane32.RealPageClient.Api;

internal sealed class AvailabilityCache(
    AllowlistConfiguration allowlist,
    IAvailableUnitsSource source,
    TimeProvider timeProvider)
{
    private static readonly TimeSpan _lifetime = TimeSpan.FromHours(4);
    private readonly Dictionary<string, AllowlistConfiguration.AllowedProperty> _allowedProperties = allowlist.GetAllowedProperties();
    private readonly ConcurrentDictionary<string, CachedAvailability> _entries = new(StringComparer.Ordinal);

    // A refresh lock is allocated only after the property passes the allowlist.
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _refreshLocks = new(StringComparer.Ordinal);

    public async Task<string?> GetAsync(string id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_allowedProperties.TryGetValue(id, out var property))
            return null;

        var payload = ReadFresh(id);
        if (payload != null)
            return payload;

        var refreshLock = _refreshLocks.GetOrAdd(id, static _ => new SemaphoreSlim(1, 1));
        await refreshLock.WaitAsync(cancellationToken);
        try {
            payload = ReadFresh(id);
            if (payload != null)
                return payload;

            var units = await source.GetAsync(property.PropertyId, property.PmcId, cancellationToken);
            var fetchedAt = timeProvider.GetUtcNow();
            payload = JsonSerializer.Serialize(units, JsonSerializerOptions.Web);
            _entries[id] = new CachedAvailability(fetchedAt, payload);
            return payload;
        } finally {
            refreshLock.Release();
        }
    }

    private string? ReadFresh(string id)
    {
        if (!_entries.TryGetValue(id, out var entry))
            return null;

        var age = timeProvider.GetUtcNow() - entry.FetchedAt;
        return age >= TimeSpan.Zero && age < _lifetime ? entry.Payload : null;
    }

    private sealed record CachedAvailability(DateTimeOffset FetchedAt, string Payload);
}
