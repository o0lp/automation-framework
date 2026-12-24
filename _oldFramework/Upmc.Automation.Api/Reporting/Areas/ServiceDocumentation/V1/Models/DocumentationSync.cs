namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

/// <summary>
/// Represents an API request with documentation and method information.
/// </summary>
public class DocumentationSync
{
    /// <summary>
    /// Gets or sets the RepositoryName.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the Environment.
    /// </summary>
    public string Environment { get; set; }
}