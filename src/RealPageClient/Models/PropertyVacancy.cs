namespace Shane32.RealPageClient.Models;

/// <summary>Summarizes physical vacancy across the units RealPage returned for a property.</summary>
public sealed class PropertyVacancy
{
    /// <summary>Gets the number of units returned by RealPage, including non-revenue units.</summary>
    public int TotalUnitCount { get; internal set; }

    /// <summary>Gets the number of returned units RealPage marked as vacant.</summary>
    public int VacantUnitCount { get; internal set; }

    /// <summary>Gets the number of returned units without a vacancy flag.</summary>
    public int UnknownVacancyUnitCount { get; internal set; }

    /// <summary>
    /// Gets the percentage of returned units that are vacant, on a scale from 0 to 100.
    /// Returns <see langword="null"/> if no units were returned or any unit lacks a vacancy flag.
    /// </summary>
    public decimal? VacancyPercentage => TotalUnitCount == 0 || UnknownVacancyUnitCount != 0
        ? null
        : 100m * VacantUnitCount / TotalUnitCount;
}
