namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents the ownership relationship between a NSB Pretest Documentation record and a team owner.
/// </summary>
public class NsbPretestDocumentationOwners
{
    /// <summary>
    /// Gets or sets the foreign key to the NSB Pretest Documentation record.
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