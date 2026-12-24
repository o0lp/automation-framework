namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents NSB Pretest Documentation details for a repository, including environment, token, server, status, and owner information.
/// </summary>
public class NsbPretestDocumentationModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the NSB Pretest Documentation record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the documentation.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the documentation (e.g., production, staging).
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the token name associated with the documentation.
    /// </summary>
    public string TokenName { get; set; }

    /// <summary>
    /// Gets or sets the port number for the service.
    /// </summary>
    public string PortNumber { get; set; }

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
    /// Gets or sets the date and time of the last run for this documentation entry.
    /// </summary>
    public DateTime LastRunDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the health check is currently running.
    /// </summary>
    public bool IsRunningHealth { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the version check is currently running.
    /// </summary>
    public bool IsRunningVersion { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the default check is currently running.
    /// </summary>
    public bool IsRunningDefault { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the info check is currently running.
    /// </summary>
    public bool IsRunningInfo { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the documentation record is archived.
    /// </summary>
    public bool IsArchived { get; set; }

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

    /// <summary>
    /// Gets or sets the list of owners associated with this documentation record, each represented by a <see cref="NsbPretestDocumentationOwnerDto"/>.
    /// This property is not mapped to the database and is used for data transfer purposes.
    /// </summary>
    public List<NsbPretestDocumentationOwnerDto> Owners { get; set; }
}