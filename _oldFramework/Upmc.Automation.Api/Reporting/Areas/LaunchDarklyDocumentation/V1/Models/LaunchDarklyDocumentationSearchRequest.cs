namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating LaunchDarkly feature flag documentation records.
/// </summary>
public class LaunchDarklyDocumentationSearchRequest
{
    /// <summary>
    /// Gets or sets the name of the repository to filter documentation by.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment to filter documentation by.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the name of the feature flag to filter documentation by.
    /// </summary>
    public string FlagName { get; set; }

    /// <summary>
    /// Gets or sets the test path to filter documentation by.
    /// </summary>
    public string TestPath { get; set; }
}