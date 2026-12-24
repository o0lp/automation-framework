namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating service documentation records.
/// </summary>
public class ServiceDocumentationSearchRequest
{
    /// <summary>
    /// Gets or sets the name of the repository to filter documentation by.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment to filter documentation by.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the API documentation details to filter documentation by.
    /// </summary>
    public string ApiDocumentation { get; set; }

    /// <summary>
    /// Gets or sets the HTTP method to filter documentation by.
    /// </summary>
    public string Method { get; set; }

    /// <summary>
    /// Gets or sets the name of the team to filter documentation by.
    /// </summary>
    public string TeamName { get; set; }
}