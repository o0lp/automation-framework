namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents a repository containing fully qualified tests and the count of tests it contains.
/// </summary>
public class FullyQualifiedTestRepository
{
    /// <summary>
    /// Gets or sets the name of the repository containing fully qualified tests.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the count of fully qualified tests in the repository.
    /// </summary>
    public int Count { get; set; }
}