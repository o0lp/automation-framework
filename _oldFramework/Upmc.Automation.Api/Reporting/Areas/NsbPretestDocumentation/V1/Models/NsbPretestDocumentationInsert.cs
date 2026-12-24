namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents the data required to insert a new NSB Pretest Documentation record.
/// </summary>
public class NsbPretestDocumentationInsert
{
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
}