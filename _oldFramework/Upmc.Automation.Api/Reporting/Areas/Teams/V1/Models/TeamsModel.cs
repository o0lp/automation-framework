using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;

/// <summary>
/// Represents a team entity, including name, email, and archival status.
/// </summary>
public class TeamsModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the team.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the team.
    /// </summary>
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the email address for the team.
    /// </summary>
    [Required]
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the team is archived and excluded from active queries.
    /// </summary>
    [Required]
    public bool IsArchived { get; set; }
}