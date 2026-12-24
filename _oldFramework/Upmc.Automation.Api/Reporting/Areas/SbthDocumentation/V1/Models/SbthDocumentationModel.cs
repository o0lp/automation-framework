using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;

/// <summary>
/// Represents SBTH documentation details for a repository, including environment, endpoint, command type, and status information.
/// </summary>
public class SbthDocumentationModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the SBTH documentation record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the documentation.
    /// </summary>
    public string RepoName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the documentation (e.g., production, staging).
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the endpoint name for the documentation.
    /// </summary>
    public string EndpointName { get; set; }

    /// <summary>
    /// Gets or sets the command type for the documentation.
    /// </summary>
    [Required]
    public string CommandType { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the documentation is currently running.
    /// </summary>
    [Required]
    public bool IsRunning { get; set; }

    /// <summary>
    /// Gets or sets the test path associated with the documentation.
    /// </summary>
    public string TestPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the documentation record is archived.
    /// </summary>
    [Required]
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the documentation was last updated.
    /// </summary>
    public DateTime? LastUpdated { get; set; }
}