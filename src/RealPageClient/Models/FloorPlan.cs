namespace Shane32.RealPageClient.Models;

/// <summary>
/// Describes a RealPage floor plan.
/// </summary>
public sealed class FloorPlan
{
    /// <summary>Gets the floor plan identifier.</summary>
    public int Id { get; internal set; }

    /// <summary>Gets the floor plan code.</summary>
    public string? Code { get; internal set; }

    /// <summary>Gets the floor plan name.</summary>
    public string? Name { get; internal set; }

    /// <summary>Gets the marketing name.</summary>
    public string? MarketingName { get; internal set; }

    /// <summary>Gets the floor plan description.</summary>
    public string? Description { get; internal set; }

    /// <summary>Gets the bedroom value returned by RealPage.</summary>
    public string? Bedrooms { get; internal set; }

    /// <summary>Gets the bathroom value returned by RealPage.</summary>
    public string? Bathrooms { get; internal set; }

    /// <summary>Gets the floor plan group identifier.</summary>
    public string? GroupId { get; internal set; }

    /// <summary>Gets the floor plan group name.</summary>
    public string? GroupName { get; internal set; }

    /// <summary>Gets the maximum occupancy value returned by RealPage.</summary>
    public string? MaximumOccupants { get; internal set; }

    /// <summary>Gets whether the floor plan is excluded from occupancy.</summary>
    public string? ExcludedFromOccupancy { get; internal set; }

    /// <summary>Gets the gross square footage value returned by RealPage.</summary>
    public string? GrossSquareFootage { get; internal set; }

    /// <summary>Gets the rentable square footage value returned by RealPage.</summary>
    public string? RentableSquareFootage { get; internal set; }

    /// <summary>Gets the minimum rent value returned by RealPage.</summary>
    public string? MinimumRent { get; internal set; }

    /// <summary>Gets the maximum rent value returned by RealPage.</summary>
    public string? MaximumRent { get; internal set; }
}
