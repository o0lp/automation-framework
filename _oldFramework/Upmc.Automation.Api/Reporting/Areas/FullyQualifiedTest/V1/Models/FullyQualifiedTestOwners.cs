namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents the ownership relationship between a fully qualified test and a team owner.
/// </summary>
public class FullyQualifiedTestOwners
{
    /// <summary>
    /// Gets or sets the foreign key to the fully qualified test.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the team owner.
    /// </summary>
    public int OwnerId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the ownership record is archived.
    /// </summary>
    public bool IsArchived { get; set; }
}