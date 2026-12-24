namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Model used for comparing group members by directory alias and principal name.
/// </summary>
public class GroupsMemberCompareModel
{
    /// <summary>
    /// Gets or sets the directory alias of the group member.
    /// </summary>
    public string groupMemberDirectoryAlias { get; set; }

    /// <summary>
    /// Gets or sets the principal name of the group member.
    /// </summary>
    public string groupMemberPrincipalName { get; set; }
}