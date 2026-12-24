using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;

/// <summary>
/// Represents the data required to insert a new SBTH documentation record.
/// </summary>
public class SbthDocumentationInsert
{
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
    /// Gets or sets the test path associated with the documentation.
    /// </summary>
    public string TestPath { get; set; }
}