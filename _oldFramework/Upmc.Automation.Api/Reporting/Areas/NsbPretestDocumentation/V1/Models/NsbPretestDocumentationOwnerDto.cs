using System.ComponentModel;

namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents an owner of a NSB Pretest Documentation record, including owner ID and team name.
/// </summary>
public class NsbPretestDocumentationOwnerDto
{
    /// <summary>
    /// Gets or sets the unique identifier for the owner of the documentation record.
    /// </summary>
    [DefaultValue(0)]
    public int OwnerId { get; set; }

    /// <summary>
    /// Gets or sets the name of the team associated with the owner.
    /// </summary>
    [DefaultValue("Keystone")]
    public string TeamName { get; set; }
}