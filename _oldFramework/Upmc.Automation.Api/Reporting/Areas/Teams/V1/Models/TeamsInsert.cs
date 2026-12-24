using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;

/// <summary>
/// Represents the data required to insert a new team record.
/// </summary>
public class TeamsInsert
{
    /// <summary>
    /// Gets or sets the name of the team to insert.
    /// </summary>
    [Required]
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the email address for the team to insert.
    /// </summary>
    [Required]
    public string Email { get; set; }
}