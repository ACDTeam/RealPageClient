namespace Shane32.RealPageClient.Models;

/// <summary>
/// Defines the available criterion names for unit list filtering.
/// </summary>
public enum UnitListCriteriaName
{
    /// <summary>
    /// Filter by building ID.
    /// </summary>
    BuildingID,

    /// <summary>
    /// Filter by building number.
    /// </summary>
    BuildingNumber,

    /// <summary>
    /// Filter by date needed.
    /// </summary>
    DateNeeded,

    /// <summary>
    /// Filter by floor level.
    /// </summary>
    FloorLevel,

    /// <summary>
    /// Filter by floor plan group ID.
    /// </summary>
    FloorPlanGroupID,

    /// <summary>
    /// Filter by floor plan ID.
    /// </summary>
    FloorPlanID,

    /// <summary>
    /// Filter by floor plan code.
    /// </summary>
    FloorPlanCode,

    /// <summary>
    /// Filter by lease term ID.
    /// </summary>
    LeaseTermID,

    /// <summary>
    /// Filter by lease term.
    /// </summary>
    LeaseTerm,

    /// <summary>
    /// Filter by number of bathrooms.
    /// </summary>
    NumberBathrooms,

    /// <summary>
    /// Filter by number of bedrooms.
    /// </summary>
    NumberBedrooms,

    /// <summary>
    /// Filter by price range ID.
    /// </summary>
    PriceRangeID,

    /// <summary>
    /// Filter by unit ID.
    /// </summary>
    UnitID,

    /// <summary>
    /// Filter by unit number.
    /// </summary>
    UnitNumber,

    /// <summary>
    /// Controls the RealPage result cap. Use <c>True</c> to enable it or <c>False</c> to disable it.
    /// </summary>
    LimitResults,
}
