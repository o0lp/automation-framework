namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;

/// <summary>
/// Represents a test data requirement, including repository, environment, query, database, and archival status.
/// </summary>
public class TestDataRequirementsModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the test data requirement record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the requirement.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the requirement (e.g., production, staging).
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the query text for the test data requirement.
    /// </summary>
    public string QueryText { get; set; }

    /// <summary>
    /// Gets or sets the database user for the requirement.
    /// </summary>
    public string DbUser { get; set; }

    /// <summary>
    /// Gets or sets the server name or address for the requirement.
    /// </summary>
    public string Server { get; set; }

    /// <summary>
    /// Gets or sets the database name for the requirement.
    /// </summary>
    public string DbName { get; set; }

    /// <summary>
    /// Gets or sets the date and time the requirement was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time the requirement was last updated.
    /// </summary>
    public DateTime UpdatedDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the requirement record is archived.
    /// </summary>
    public bool IsArchived { get; set; }
}