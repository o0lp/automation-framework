namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

/// <summary>
/// Represents a repository containing service documentation records and the count of records it contains.
/// </summary>
public class ServiceDocumentationRepository
{
    /// <summary>
    /// Gets or sets the name of the repository containing service documentation records.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the count of service documentation records in the repository.
    /// </summary>
    public int Count { get; set; }
}