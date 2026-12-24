namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Represents a collection of Azure DevOps teams and their count.
/// </summary>
public class Teams
{
    /// <summary>
    /// Gets or sets the array of team values.
    /// </summary>
    public TeamsValue[] value { get; set; }

    /// <summary>
    /// Gets or sets the total number of teams.
    /// </summary>
    public int count { get; set; }
}