// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents a collection of group members, including members, items, and metadata.
/// </summary>
public class GroupMembers
{
    /// <summary>
    /// Gets or sets the array of group members.
    /// </summary>
    public GroupMembersMember[] members { get; set; }

    /// <summary>
    /// Gets or sets the continuation token for paginated results.
    /// </summary>
    public string continuationToken { get; set; }

    /// <summary>
    /// Gets or sets the total count of group members.
    /// </summary>
    public int totalCount { get; set; }

    /// <summary>
    /// Gets or sets the array of group member items.
    /// </summary>
    public GroupMembersItem[] items { get; set; }
}