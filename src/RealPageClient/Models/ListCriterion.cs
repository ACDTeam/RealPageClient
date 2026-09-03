namespace Shane32.RealPageClient.Models;

/// <summary>
/// Defines a criterion used to filter RealPage list operations.
/// </summary>
public sealed class ListCriterion
{
    /// <summary>
    /// Gets or sets the RealPage criterion name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value for an equality criterion.
    /// </summary>
    public string? SingleValue { get; set; }

    /// <summary>
    /// Gets or sets the inclusive minimum value for a range criterion.
    /// </summary>
    public string? MinValue { get; set; }

    /// <summary>
    /// Gets or sets the inclusive maximum value for a range criterion.
    /// </summary>
    public string? MaxValue { get; set; }
}
