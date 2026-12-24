using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;

/// <summary>
/// Represents the model for updating an existing team record.
/// </summary>
public class TeamsUpdate
{
    /// <summary>
    /// Gets or sets the name of the team to update.
    /// </summary>
    [Required]
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the email address for the team to update.
    /// </summary>
    [Required]
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the team is archived and excluded from active queries.
    /// </summary>
    [Required]
    public bool IsArchived { get; set; } = false;
}