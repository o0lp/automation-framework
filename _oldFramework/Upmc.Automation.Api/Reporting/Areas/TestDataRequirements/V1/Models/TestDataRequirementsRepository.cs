namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;

/// <summary>
/// Represents a repository containing test data requirements records and the count of records it contains.
/// </summary>
public class TestDataRequirementsRepository
{
    /// <summary>
    /// Gets or sets the name of the repository containing test data requirements records.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the count of test data requirements records in the repository.
    /// </summary>
    public int Count { get; set; }
}