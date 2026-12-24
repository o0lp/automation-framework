namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating NSB Pretest Documentation records.
/// </summary>
public class NsbPretestDocumentationSearchRequest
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
    /// Gets or sets the token name to filter documentation by.
    /// </summary>
    public string TokenName { get; set; }

    /// <summary>
    /// Gets or sets the port number to filter documentation by.
    /// </summary>
    public string PortNumber { get; set; }
}