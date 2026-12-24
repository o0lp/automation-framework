using Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents the details of a single Azure DevOps group.
/// </summary>
public class GroupsValue
{
    /// <summary>
    /// Gets or sets the kind of subject (e.g., Group, User).
    /// </summary>
    public string subjectKind { get; set; }

    /// <summary>
    /// Gets or sets the description of the group.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the domain of the group.
    /// </summary>
    public string domain { get; set; }

    /// <summary>
    /// Gets or sets the principal name of the group.
    /// </summary>
    public string principalName { get; set; }

    /// <summary>
    /// Gets or sets the mail address of the group.
    /// </summary>
    public string mailAddress { get; set; }

    /// <summary>
    /// Gets or sets the origin of the group.
    /// </summary>
    public string origin { get; set; }

    /// <summary>
    /// Gets or sets the origin ID of the group.
    /// </summary>
    public string originId { get; set; }

    /// <summary>
    /// Gets or sets the display name of the group.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the links associated with the group.
    /// </summary>
    public Groups_Links _links { get; set; }

    /// <summary>
    /// Gets or sets the URL to the group resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the group.
    /// </summary>
    public string descriptor { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the group is cross-project.
    /// </summary>
    public bool isCrossProject { get; set; }

    /// <summary>
    /// Gets or sets the members of the group.
    /// </summary>
    public GroupMembers groupMembers { get; set; }

    /// <summary>
    /// Gets or sets the list of member compare models for the group.
    /// </summary>
    public List<GroupsMemberCompareModel> groupsMemberCompareModelList { get; set; }
}