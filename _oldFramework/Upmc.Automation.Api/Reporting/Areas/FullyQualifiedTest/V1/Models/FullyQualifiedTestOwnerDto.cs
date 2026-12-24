using System.ComponentModel;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents an owner of a fully qualified test, including owner ID and team name.
/// </summary>
public class FullyQualifiedTestOwnerDto
{
    /// <summary>
    /// Gets or sets the unique identifier for the owner of the test.
    /// </summary>
    [DefaultValue(0)]
    public int OwnerId { get; set; }

    /// <summary>
    /// Gets or sets the name of the team associated with the owner.
    /// </summary>
    [DefaultValue("Keystone")]
    public string TeamName { get; set; }
}