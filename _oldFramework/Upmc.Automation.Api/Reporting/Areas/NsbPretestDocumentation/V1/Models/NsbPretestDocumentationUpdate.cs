namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents the model for updating an existing NSB Pretest Documentation record.
/// </summary>
public class NsbPretestDocumentationUpdate
{
    /// <summary>
    /// Gets or sets the name of the repository associated with the documentation.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the server name or address where the service is hosted.
    /// </summary>
    public string Server { get; set; }

    /// <summary>
    /// Gets or sets the tags associated with the documentation for categorization or filtering.
    /// </summary>
    public string Tags { get; set; }

    /// <summary>
    /// Gets or sets the health check URL for the service.
    /// </summary>
    public string HealthCheckUrl { get; set; }

    /// <summary>
    /// Gets or sets the version check URL for the service.
    /// </summary>
    public string VersionCheckUrl { get; set; }

    /// <summary>
    /// Gets or sets the default check URL for the service.
    /// </summary>
    public string DefaultCheckUrl { get; set; }

    /// <summary>
    /// Gets or sets the info check URL for the service.
    /// </summary>
    public string InfoCheckUrl { get; set; }

    /// <summary>
    /// Gets or sets the reason or notes associated with this documentation entry.
    /// </summary>
    public string Reason { get; set; }

    /// <summary>
    /// Gets or sets the expected HTTP status code for the health check.
    /// </summary>
    public string ExpectedStatusCodeHealth { get; set; }

    /// <summary>
    /// Gets or sets the expected HTTP status code for the version check.
    /// </summary>
    public string ExpectedStatusCodeVersion { get; set; }

    /// <summary>
    /// Gets or sets the expected HTTP status code for the default check.
    /// </summary>
    public string ExpectedStatusCodeDefault { get; set; }

    /// <summary>
    /// Gets or sets the expected HTTP status code for the info check.
    /// </summary>
    public string ExpectedStatusCodeInfo { get; set; }

    /// <summary>
    /// Gets or sets the display name for the documentation entry.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether disaster recovery (DR) mode is enabled for this service.
    /// </summary>
    public bool IsDrMode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the service is dark deployed.
    /// </summary>
    public bool IsDarkDeployed { get; set; }

    /// <summary>
    /// Gets or sets the name of the team associated with this documentation entry.
    /// </summary>
    public string TeamName { get; set; }
}