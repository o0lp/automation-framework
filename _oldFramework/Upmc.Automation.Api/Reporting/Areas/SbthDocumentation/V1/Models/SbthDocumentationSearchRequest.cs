namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating SBTH documentation records.
/// </summary>
public class SbthDocumentationSearchRequest
{
    /// <summary>
    /// Gets or sets the name of the repository to filter documentation by.
    /// </summary>
    public string RepoName { get; set; }

    /// <summary>
    /// Gets or sets the environment to filter documentation by.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the endpoint name to filter documentation by.
    /// </summary>
    public string EndpointName { get; set; }

    /// <summary>
    /// Gets or sets the test path to filter documentation by.
    /// </summary>
    public string TestPath { get; set; }
}