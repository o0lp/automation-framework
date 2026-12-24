namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents a fully qualified test, including repository, tag, path, team, and owner information.
/// </summary>
public class FullyQualifiedTestModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the fully qualified test.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository containing the test.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the tag associated with the test for categorization or filtering.
    /// </summary>
    public string TestTag { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified path to the test.
    /// </summary>
    public string TestPath { get; set; }

    /// <summary>
    /// Gets or sets the date and time the test was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time the test was last updated.
    /// </summary>
    public DateTime UpdatedDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the test is archived and excluded from active queries.
    /// </summary>
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the name of the team associated with the test.
    /// </summary>
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the list of owners associated with the test, each represented by a <see cref="FullyQualifiedTestOwnerDto"/>.
    /// </summary>
    public List<FullyQualifiedTestOwnerDto> Owners { get; set; }
}