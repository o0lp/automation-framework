using Newtonsoft.Json;

namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents the fields of a work item.
/// </summary>
public class WorkItemDetailFields
{
    /// <summary>Gets or sets the area path of the work item.</summary>
    [JsonProperty("System.AreaPath")]
    public string SystemAreaPath { get; set; }

    /// <summary>Gets or sets the team project of the work item.</summary>
    [JsonProperty("System.TeamProject")]
    public string SystemTeamProject { get; set; }

    /// <summary>Gets or sets the iteration path of the work item.</summary>
    [JsonProperty("System.IterationPath")]
    public string SystemIterationPath { get; set; }

    /// <summary>Gets or sets the type of the work item.</summary>
    [JsonProperty("System.WorkItemType")]
    public string SystemWorkItemType { get; set; }

    /// <summary>Gets or sets the state of the work item.</summary>
    [JsonProperty("System.State")]
    public string SystemState { get; set; }

    /// <summary>Gets or sets the reason for the current state.</summary>
    [JsonProperty("System.Reason")]
    public string SystemReason { get; set; }

    /// <summary>Gets or sets the user assigned to the work item.</summary>
    [JsonProperty("System.AssignedTo")]
    public WorkItemDetailSystemAssignedTo SystemAssignedTo { get; set; }

    /// <summary>Gets or sets the creation date of the work item.</summary>
    [JsonProperty("System.CreatedDate")]
    public DateTime SystemCreatedDate { get; set; }

    /// <summary>Gets or sets the user who created the work item.</summary>
    [JsonProperty("System.CreatedBy")]
    public WorkItemDetailSystemCreatedBy SystemCreatedBy { get; set; }

    /// <summary>Gets or sets the date the work item was last changed.</summary>
    [JsonProperty("System.ChangedDate")]
    public DateTime SystemChangedDate { get; set; }

    /// <summary>Gets or sets the user who last changed the work item.</summary>
    [JsonProperty("System.ChangedBy")]
    public WorkItemDetailSystemChangedBy SystemChangedBy { get; set; }

    /// <summary>Gets or sets the number of comments on the work item.</summary>
    [JsonProperty("System.CommentCount")]
    public int SystemCommentCount { get; set; }

    /// <summary>Gets or sets the title of the work item.</summary>
    [JsonProperty("System.Title")]
    public string SystemTitle { get; set; }

    /// <summary>Gets or sets the board column of the work item.</summary>
    [JsonProperty("System.BoardColumn")]
    public string SystemBoardColumn { get; set; }

    /// <summary>Gets or sets a value indicating whether the board column is done.</summary>
    [JsonProperty("System.BoardColumnDone")]
    public bool SystemBoardColumnDone { get; set; }

    /// <summary>Gets or sets the date of the last state change.</summary>
    [JsonProperty("Microsoft.VSTS.Common.StateChangeDate")]
    public DateTime MicrosoftVSTSCommonStateChangeDate { get; set; }

    /// <summary>Gets or sets the date the work item was closed.</summary>
    [JsonProperty("Microsoft.VSTS.Common.ClosedDate")]
    public DateTime MicrosoftVSTSCommonClosedDate { get; set; }

    /// <summary>Gets or sets the user who closed the work item.</summary>
    [JsonProperty("Microsoft.VSTS.Common.ClosedBy")]
    public MicrosoftVSTSCommonClosedby MicrosoftVSTSCommonClosedBy { get; set; }

    /// <summary>Gets or sets the priority of the work item.</summary>
    [JsonProperty("Microsoft.VSTS.Common.Priority")]
    public int MicrosoftVSTSCommonPriority { get; set; }

    /// <summary>Gets or sets the severity of the work item.</summary>
    [JsonProperty("Microsoft.VSTS.Common.Severity")]
    public string MicrosoftVSTSCommonSeverity { get; set; }

    /// <summary>Gets or sets the custom issue type.</summary>
    [JsonProperty("Custom.IssueType")]
    public string CustomIssueType { get; set; }

    /// <summary>Gets or sets the value area of the work item.</summary>
    [JsonProperty("Microsoft.VSTS.Common.ValueArea")]
    public string MicrosoftVSTSCommonValueArea { get; set; }

    /// <summary>Gets or sets the custom origin of the work item.</summary>
    [JsonProperty("Custom.Origin")]
    public string CustomOrigin { get; set; }

    /// <summary>Gets or sets the scheduled release for the work item.</summary>
    [JsonProperty("Custom.Scheduled.Release")]
    public string CustomScheduledRelease { get; set; }

    /// <summary>Gets or sets the system info for test case management.</summary>
    [JsonProperty("Microsoft.VSTS.TCM.SystemInfo")]
    public string MicrosoftVSTSTCMSystemInfo { get; set; }

    /// <summary>Gets or sets the repro steps for test case management.</summary>
    [JsonProperty("Microsoft.VSTS.TCM.ReproSteps")]
    public string MicrosoftVSTSTCMReproSteps { get; set; }

    /// <summary>Gets or sets the acceptance criteria for the work item.</summary>
    [JsonProperty("Microsoft.VSTS.Common.AcceptanceCriteria")]
    public string MicrosoftVSTSCommonAcceptanceCriteria { get; set; }

    /// <summary>Gets or sets the tags associated with the work item.</summary>
    [JsonProperty("System.Tags")]
    public string SystemTags { get; set; }
}