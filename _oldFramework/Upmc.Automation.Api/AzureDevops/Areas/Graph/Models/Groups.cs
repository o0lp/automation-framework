namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents a collection of Azure DevOps groups and their count.
/// </summary>
public class Groups
{
    /// <summary>
    /// Gets or sets the total number of groups.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of group values.
    /// </summary>
    public GroupsValue[] value { get; set; }
}