namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Model used for comparing groups by origin, display name, and member list.
/// </summary>
public class GroupsCompareModel
{
    /// <summary>
    /// Gets or sets the origin of the group.
    /// </summary>
    public string origin { get; set; }

    /// <summary>
    /// Gets or sets the display name of the group.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the list of member compare models for the group.
    /// </summary>
    public List<GroupsMemberCompareModel> groupsMemberCompareModelList { get; set; }
}