namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents a repository containing NSB Pretest Documentation records and the count of records it contains.
/// </summary>
public class NsbPretestDocumentationRepository
{
    /// <summary>
    /// Gets or sets the name of the repository containing NSB Pretest Documentation records.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the count of NSB Pretest Documentation records in the repository.
    /// </summary>
    public int Count { get; set; }
}