namespace Shane32.RealPageClient;

/// <summary>
/// Configures authentication and transport settings for the RealPage client.
/// </summary>
public sealed class RealPageClientOptions
{
    /// <summary>
    /// The default configuration section name.
    /// </summary>
    public const string ConfigurationSectionName = "RealPage";

    /// <summary>
    /// The default RealPage Pricing and Availability API endpoint.
    /// </summary>
    public const string DefaultEndpoint = "https://api.realpage.com/os-lr/webservices/pricingandavailability/service.asmx";

    /// <summary>The default RealPage Prospect Management API endpoint.</summary>
    public const string DefaultProspectManagementEndpoint = "https://api.realpage.com/os-lr/webservices/prospectmanagement/service.asmx";

    /// <summary>Gets or sets the Pricing and Availability API endpoint.</summary>
    public Uri Endpoint { get; set; } = new Uri(DefaultEndpoint);

    /// <summary>Gets or sets the Prospect Management API endpoint used to retrieve unit inventory for vacancy.</summary>
    public Uri ProspectManagementEndpoint { get; set; } = new Uri(DefaultProspectManagementEndpoint);

    /// <summary>
    /// Gets or sets the RealPage API key.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the default RealPage site identifier.
    /// </summary>
    /// <remarks>A site identifier may instead be supplied for each call.</remarks>
    public int? SiteId { get; set; }

    /// <summary>
    /// Gets or sets the default RealPage property management company identifier.
    /// </summary>
    /// <remarks>A property management company identifier may instead be supplied for each call.</remarks>
    public int? PmcId { get; set; }

    /// <summary>
    /// Gets or sets the timeout applied to SOAP operations.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
}
