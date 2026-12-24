namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

/// <summary>
/// Represents service documentation details for a repository, including environment, API, method, automation, and owner information.
/// </summary>
public class ServiceDocumentationModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the service documentation record.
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
    /// Gets or sets the API documentation details for the service.
    /// </summary>
    public string ApiDocumentation { get; set; }

    /// <summary>
    /// Gets or sets the HTTP method for the API request.
    /// </summary>
    public string Method { get; set; }

    /// <summary>
    /// Gets or sets the API automation details for the service.
    /// </summary>
    public string ApiAutomation { get; set; }

    /// <summary>
    /// Gets or sets the reason or notes associated with this documentation entry.
    /// </summary>
    public string Reason { get; set; }

    /// <summary>
    /// Gets or sets the date and time of the last run for this documentation entry.
    /// </summary>
    public DateTime LastRunDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the documentation is currently running.
    /// </summary>
    public bool IsRunning { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the documentation record is archived.
    /// </summary>
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the name of the team associated with this documentation entry.
    /// </summary>
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the list of owners associated with the service documentation, each represented by a <see cref="ServiceDocumentationOwnerDto"/>.
    /// </summary>
    public virtual List<ServiceDocumentationOwnerDto> Owners { get; set; }
}