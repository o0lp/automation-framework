namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents user details for a group member item.
/// </summary>
public class GroupMembersUser1
{
    /// <summary>
    /// Gets or sets the kind of subject (e.g., User).
    /// </summary>
    public string subjectKind { get; set; }

    /// <summary>
    /// Gets or sets the meta type of the user.
    /// </summary>
    public string metaType { get; set; }

    /// <summary>
    /// Gets or sets the directory alias of the user.
    /// </summary>
    public string directoryAlias { get; set; }

    /// <summary>
    /// Gets or sets the domain of the user.
    /// </summary>
    public string domain { get; set; }

    /// <summary>
    /// Gets or sets the principal name of the user.
    /// </summary>
    public string principalName { get; set; }

    /// <summary>
    /// Gets or sets the mail address of the user.
    /// </summary>
    public string mailAddress { get; set; }

    /// <summary>
    /// Gets or sets the origin of the user.
    /// </summary>
    public string origin { get; set; }

    /// <summary>
    /// Gets or sets the origin ID of the user.
    /// </summary>
    public string originId { get; set; }

    /// <summary>
    /// Gets or sets the display name of the user.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the links related to the user.
    /// </summary>
    public GroupMembers_Links1 _links { get; set; }

    /// <summary>
    /// Gets or sets the URL to the user resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the user.
    /// </summary>
    public string descriptor { get; set; }
}