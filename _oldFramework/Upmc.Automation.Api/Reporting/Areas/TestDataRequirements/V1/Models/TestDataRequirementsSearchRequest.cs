namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating test data requirements records.
/// </summary>
public class TestDataRequirementsSearchRequest
{
    /// <summary>
    /// Gets or sets the name of the repository to filter requirements by.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment to filter requirements by.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the query text to filter requirements by.
    /// </summary>
    public string QueryText { get; set; }
}