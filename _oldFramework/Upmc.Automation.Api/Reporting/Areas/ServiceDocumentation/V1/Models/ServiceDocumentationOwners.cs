namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

/// <summary>
/// Represents the ownership relationship between a service documentation record and a team owner.
/// </summary>
public class ServiceDocumentationOwners
{
    /// <summary>
    /// Gets or sets the foreign key to the service documentation record.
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