namespace Shane32.RealPageClient.Models;

/// <summary>
/// Describes a RealPage unit and its current pricing and availability.
/// </summary>
public sealed class Unit
{
    /// <summary>Gets the property number identifier.</summary>
    public int PropertyNumberId { get; internal set; }

    /// <summary>Gets the non-revenue description.</summary>
    public string? NonRevenueDescription { get; internal set; }

    /// <summary>Gets the base rent.</summary>
    public decimal BaseRentAmount { get; internal set; }

    /// <summary>Gets the effective rent.</summary>
    public decimal EffectiveRent { get; internal set; }

    /// <summary>Gets the effective non-rent amount.</summary>
    public decimal EffectiveRentNonRent { get; internal set; }

    /// <summary>Gets the floor plan market rent.</summary>
    public decimal FloorPlanMarketRent { get; internal set; }

    /// <summary>Gets the unit market rent.</summary>
    public decimal UnitMarketRent { get; internal set; }

    /// <summary>Gets the non-revenue flag.</summary>
    public byte NonRevenueFlag { get; internal set; }

    /// <summary>Gets the non-refundable fee.</summary>
    public decimal NonRefundableFee { get; internal set; }

    /// <summary>Gets the deposit amount.</summary>
    public decimal DepositAmount { get; internal set; }

    /// <summary>Gets accessibility information.</summary>
    public UnitAccessibility? Accessibility { get; internal set; }

    /// <summary>Gets address information.</summary>
    public UnitAddress? Address { get; internal set; }

    /// <summary>Gets availability information.</summary>
    public UnitAvailability? Availability { get; internal set; }

    /// <summary>Gets floor plan information.</summary>
    public UnitFloorPlan? FloorPlan { get; internal set; }

    /// <summary>Gets unit details.</summary>
    public UnitDetails? Details { get; internal set; }

    /// <summary>Gets the unit rent matrix.</summary>
    public UnitRentMatrix? RentMatrix { get; internal set; }
}

/// <summary>
/// Describes unit accessibility features.
/// </summary>
public sealed class UnitAccessibility
{
    /// <summary>Gets whether the unit has hearing accessibility features.</summary>
    public bool Hearing { get; internal set; }

    /// <summary>Gets whether the unit has mobility accessibility features.</summary>
    public bool Mobility { get; internal set; }

    /// <summary>Gets whether the unit has vision accessibility features.</summary>
    public bool Vision { get; internal set; }
}

/// <summary>
/// Describes a unit address.
/// </summary>
public sealed class UnitAddress
{
    /// <summary>Gets the first address line.</summary>
    public string? Address1 { get; internal set; }

    /// <summary>Gets the second address line.</summary>
    public string? Address2 { get; internal set; }

    /// <summary>Gets the building identifier.</summary>
    public int BuildingId { get; internal set; }

    /// <summary>Gets the building number.</summary>
    public string? BuildingNumber { get; internal set; }

    /// <summary>Gets the city.</summary>
    public string? City { get; internal set; }

    /// <summary>Gets the country.</summary>
    public string? Country { get; internal set; }

    /// <summary>Gets the county.</summary>
    public string? County { get; internal set; }

    /// <summary>Gets the state.</summary>
    public string? State { get; internal set; }

    /// <summary>Gets the unit identifier.</summary>
    public string? UnitId { get; internal set; }

    /// <summary>Gets the unit number.</summary>
    public string? UnitNumber { get; internal set; }

    /// <summary>Gets the postal code.</summary>
    public string? ZipCode { get; internal set; }
}

/// <summary>
/// Describes current unit availability.
/// </summary>
public sealed class UnitAvailability
{
    /// <summary>Gets the unavailable code.</summary>
    public string? UnavailableCode { get; internal set; }

    /// <summary>Gets whether the unit has been made ready.</summary>
    public bool IsMadeReady { get; internal set; }

    /// <summary>Gets the made-ready date returned by RealPage.</summary>
    public string? MadeReadyDate { get; internal set; }

    /// <summary>Gets the available date returned by RealPage.</summary>
    public string? AvailableDate { get; internal set; }

    /// <summary>Gets whether the unit is available.</summary>
    public bool IsAvailable { get; internal set; }

    /// <summary>Gets the last action code.</summary>
    public string? LastActionCode { get; internal set; }

    /// <summary>Gets the last action description.</summary>
    public string? LastActionDescription { get; internal set; }

    /// <summary>Gets the vacant date returned by RealPage.</summary>
    public string? VacantDate { get; internal set; }

    /// <summary>Gets whether the unit is vacant.</summary>
    public bool IsVacant { get; internal set; }

    /// <summary>Gets whether the unit is on hold.</summary>
    public bool IsOnHold { get; internal set; }
}

/// <summary>
/// Describes the floor plan associated with a unit.
/// </summary>
public sealed class UnitFloorPlan
{
    /// <summary>Gets the floor plan identifier.</summary>
    public int Id { get; internal set; }

    /// <summary>Gets the floor plan code.</summary>
    public string? Code { get; internal set; }

    /// <summary>Gets the floor plan name.</summary>
    public string? Name { get; internal set; }

    /// <summary>Gets the floor plan group name.</summary>
    public string? GroupName { get; internal set; }

    /// <summary>Gets the floor plan group identifier.</summary>
    public string? GroupId { get; internal set; }
}

/// <summary>
/// Describes physical details for a unit.
/// </summary>
public sealed class UnitDetails
{
    /// <summary>Gets the bedroom value returned by RealPage.</summary>
    public string? Bedrooms { get; internal set; }

    /// <summary>Gets the bathroom value returned by RealPage.</summary>
    public string? Bathrooms { get; internal set; }

    /// <summary>Gets the gross square footage.</summary>
    public int GrossSquareFootage { get; internal set; }

    /// <summary>Gets the rentable square footage.</summary>
    public int RentableSquareFootage { get; internal set; }

    /// <summary>Gets the floor number.</summary>
    public int FloorNumber { get; internal set; }

    /// <summary>Gets the unit description.</summary>
    public string? Description { get; internal set; }

    /// <summary>Gets additional notes.</summary>
    public string? Notes { get; internal set; }
}

/// <summary>
/// Describes rent options returned for a unit.
/// </summary>
public sealed class UnitRentMatrix
{
    /// <summary>Gets the rent matrix rows.</summary>
    public IReadOnlyList<UnitRentMatrixRow> Rows { get; internal set; } = Array.Empty<UnitRentMatrixRow>();

    /// <summary>Gets the requested lease term.</summary>
    public string? LeaseTerm { get; internal set; }

    /// <summary>Gets the maximum lease term.</summary>
    public string? MaximumLeaseTerm { get; internal set; }

    /// <summary>Gets the minimum lease term.</summary>
    public string? MinimumLeaseTerm { get; internal set; }

    /// <summary>Gets the needed-by date returned by RealPage.</summary>
    public string? NeededByDate { get; internal set; }

    /// <summary>Gets the property identifier.</summary>
    public string? PropertyId { get; internal set; }
}

/// <summary>
/// Describes a row in a unit rent matrix.
/// </summary>
public sealed class UnitRentMatrixRow
{
    /// <summary>Gets the option groups.</summary>
    public IReadOnlyList<UnitRentMatrixOptionGroup> OptionGroups { get; internal set; } = Array.Empty<UnitRentMatrixOptionGroup>();

    /// <summary>Gets the building value.</summary>
    public string? Building { get; internal set; }

    /// <summary>Gets the lease end date returned by RealPage.</summary>
    public string? LeaseEndDate { get; internal set; }

    /// <summary>Gets the lease start date returned by RealPage.</summary>
    public string? LeaseStartDate { get; internal set; }

    /// <summary>Gets the make-ready date returned by RealPage.</summary>
    public string? MakeReadyDate { get; internal set; }

    /// <summary>Gets the maximum rent returned by RealPage.</summary>
    public string? MaximumRent { get; internal set; }

    /// <summary>Gets the minimum rent returned by RealPage.</summary>
    public string? MinimumRent { get; internal set; }

    /// <summary>Gets the rent returned by RealPage.</summary>
    public string? Rent { get; internal set; }

    /// <summary>Gets the unit value.</summary>
    public string? Unit { get; internal set; }

    /// <summary>Gets the quote identifier.</summary>
    public string? QuoteId { get; internal set; }
}

/// <summary>
/// Groups rent options by lease start date.
/// </summary>
public sealed class UnitRentMatrixOptionGroup
{
    /// <summary>Gets the rent options.</summary>
    public IReadOnlyList<UnitRentMatrixOption> Options { get; internal set; } = Array.Empty<UnitRentMatrixOption>();

    /// <summary>Gets the lease start date returned by RealPage.</summary>
    public string? LeaseStartDate { get; internal set; }
}

/// <summary>
/// Describes an individual rent option.
/// </summary>
public sealed class UnitRentMatrixOption
{
    /// <summary>Gets the concessions.</summary>
    public IReadOnlyList<RentConcession> Concessions { get; internal set; } = Array.Empty<RentConcession>();

    /// <summary>Gets whether this is the preferred option.</summary>
    public bool IsBest { get; internal set; }

    /// <summary>Gets the lease end date returned by RealPage.</summary>
    public string? LeaseEndDate { get; internal set; }

    /// <summary>Gets the lease term returned by RealPage.</summary>
    public string? LeaseTerm { get; internal set; }

    /// <summary>Gets the rent returned by RealPage.</summary>
    public string? Rent { get; internal set; }
}

/// <summary>
/// Describes a rent concession.
/// </summary>
public sealed class RentConcession
{
    /// <summary>Gets the total concession value.</summary>
    public string? Total { get; internal set; }

    /// <summary>Gets the monthly fixed concession value.</summary>
    public string? MonthlyFixed { get; internal set; }

    /// <summary>Gets the monthly percentage concession value.</summary>
    public string? MonthlyPercent { get; internal set; }

    /// <summary>Gets the number of months.</summary>
    public string? Months { get; internal set; }

    /// <summary>Gets the one-time fixed concession value.</summary>
    public string? OneTimeFixed { get; internal set; }
}
