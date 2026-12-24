namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;

/// <summary>
/// Represents a snapshot of test data requirements, including counts and collections of repositories and requirement records.
/// </summary>
public class TestDataRequirementsSnapshot
{
    /// <summary>
    /// Gets or sets the total count of test data requirements records in the snapshot.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the count of test data requirements records created or updated in the last 30 days.
    /// </summary>
    public int Count30Days { get; set; }

    /// <summary>
    /// Gets or sets the collection of repositories containing test data requirements records.
    /// </summary>
    public IEnumerable<TestDataRequirementsRepository> Repositories { get; set; }

    /// <summary>
    /// Gets or sets the collection of the newest test data requirements records in the snapshot.
    /// </summary>
    public IEnumerable<TestDataRequirementsModel> Newest { get; set; }

    /// <summary>
    /// Gets or sets the collection of the oldest test data requirements records in the snapshot.
    /// </summary>
    public IEnumerable<TestDataRequirementsModel> Oldest { get; set; }
}