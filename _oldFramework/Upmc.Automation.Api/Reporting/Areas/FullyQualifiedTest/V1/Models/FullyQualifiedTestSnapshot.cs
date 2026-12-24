namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents a snapshot of fully qualified tests, including counts and collections of repositories and test records.
/// </summary>
public class FullyQualifiedTestSnapshot
{
    /// <summary>
    /// Gets or sets the total count of fully qualified tests in the snapshot.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the count of fully qualified tests created or updated in the last 30 days.
    /// </summary>
    public int Count30Days { get; set; }

    /// <summary>
    /// Gets or sets the collection of repositories containing fully qualified tests.
    /// </summary>
    public IEnumerable<FullyQualifiedTestRepository> Repositories { get; set; }

    /// <summary>
    /// Gets or sets the collection of the newest fully qualified tests in the snapshot.
    /// </summary>
    public IEnumerable<FullyQualifiedTestModel> Newest { get; set; }

    /// <summary>
    /// Gets or sets the collection of the oldest fully qualified tests in the snapshot.
    /// </summary>
    public IEnumerable<FullyQualifiedTestModel> Oldest { get; set; }
}