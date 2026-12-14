namespace Shane32.RealPageClient.Api;

internal interface IAvailableUnitsSource
{
    public Task<IReadOnlyList<AvailableUnit>> GetAsync(int propertyId, int pmcId, CancellationToken cancellationToken);
}
