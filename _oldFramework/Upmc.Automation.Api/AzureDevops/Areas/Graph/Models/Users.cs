namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents a collection of Azure DevOps users and their count.
/// </summary>
public class Users
{
    /// <summary>
    /// Gets or sets the total number of users.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of user values.
    /// </summary>
    public UsersValue[] value { get; set; }
}