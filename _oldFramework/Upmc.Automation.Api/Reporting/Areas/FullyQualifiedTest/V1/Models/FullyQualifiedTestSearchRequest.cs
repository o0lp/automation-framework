namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating fully qualified test records.
/// </summary>
public class FullyQualifiedTestSearchRequest
{
    /// <summary>
    /// Gets or sets the name of the repository to filter tests by.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the tag to filter tests by.
    /// </summary>
    public string TestTag { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified path to filter tests by.
    /// </summary>
    public string TestPath { get; set; }

    /// <summary>
    /// Gets or sets the name of the team to filter tests by.
    /// </summary>
    public string TeamName { get; set; }
}