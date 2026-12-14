using System.ServiceModel;

namespace Shane32.RealPageClient.Api;

internal sealed record AvailableUnit(string UnitNumber, string FloorPlanCode, string? BuildingNumber);

internal interface IAvailableUnitsSource
{
    Task<IReadOnlyList<AvailableUnit>> GetAsync(int propertyId, int pmcId, CancellationToken cancellationToken);
}

internal sealed class AvailableUnitsSource(RealPageClient client) : IAvailableUnitsSource
{
    public async Task<IReadOnlyList<AvailableUnit>> GetAsync(int propertyId, int pmcId, CancellationToken cancellationToken)
    {
        try {
            var source = await client.GetUnitListAsync(siteId: propertyId, pmcId: pmcId, cancellationToken: cancellationToken);
            var units = new List<AvailableUnit>();

            foreach (var unit in source) {
                if (unit.Availability == null)
                    throw new RealPageUnavailableException();
                if (!unit.Availability.IsAvailable)
                    continue;

                var unitNumber = unit.Address?.UnitNumber?.Trim();
                var floorPlanCode = unit.FloorPlan?.Code?.Trim();
                if (string.IsNullOrEmpty(unitNumber) || string.IsNullOrEmpty(floorPlanCode))
                    throw new RealPageUnavailableException();

                var buildingNumber = unit.Address?.BuildingNumber?.Trim();
                units.Add(new AvailableUnit(unitNumber, floorPlanCode, string.IsNullOrEmpty(buildingNumber) ? null : buildingNumber));
            }

            return units;
        } catch (Exception exception) when (exception is CommunicationException or TimeoutException) {
            throw new RealPageUnavailableException();
        }
    }
}

internal sealed class RealPageUnavailableException : Exception
{
}
