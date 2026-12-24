namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a build in Azure DevOps.
/// </summary>
public class Build
{
    /// <summary>
    /// Links related to the build.
    /// </summary>
    public Build_Links _links { get; set; }

    /// <summary>
    /// Properties of the build.
    /// </summary>
    public BuildProperties properties { get; set; }

    /// <summary>
    /// Tags associated with the build.
    /// </summary>
    public object[] tags { get; set; }

    /// <summary>
    /// Validation results for the build.
    /// </summary>
    public object[] validationResults { get; set; }

    /// <summary>
    /// Plans associated with the build.
    /// </summary>
    public BuildPlan[] plans { get; set; }

    /// <summary>
    /// Template parameters for the build.
    /// </summary>
    public BuildTemplateparameters templateParameters { get; set; }

    /// <summary>
    /// Trigger information for the build.
    /// </summary>
    public BuildTriggerinfo triggerInfo { get; set; }

    /// <summary>
    /// Unique identifier of the build.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Build number.
    /// </summary>
    public string buildNumber { get; set; }

    /// <summary>
    /// Status of the build.
    /// </summary>
    public string status { get; set; }

    /// <summary>
    /// Result of the build.
    /// </summary>
    public string result { get; set; }

    /// <summary>
    /// Time when the build was queued.
    /// </summary>
    public DateTime queueTime { get; set; }

    /// <summary>
    /// Time when the build started.
    /// </summary>
    public DateTime startTime { get; set; }

    /// <summary>
    /// Time when the build finished.
    /// </summary>
    public DateTime finishTime { get; set; }

    /// <summary>
    /// URL of the build.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Definition of the build.
    /// </summary>
    public BuildDefinition definition { get; set; }

    /// <summary>
    /// Revision number of the build number.
    /// </summary>
    public int buildNumberRevision { get; set; }

    /// <summary>
    /// Project associated with the build.
    /// </summary>
    public BuildProject1 project { get; set; }

    /// <summary>
    /// URI of the build.
    /// </summary>
    public string uri { get; set; }

    /// <summary>
    /// Source branch for the build.
    /// </summary>
    public string sourceBranch { get; set; }

    /// <summary>
    /// Source version for the build.
    /// </summary>
    public string sourceVersion { get; set; }

    /// <summary>
    /// Queue information for the build.
    /// </summary>
    public BuildQueue queue { get; set; }

    /// <summary>
    /// Priority of the build.
    /// </summary>
    public string priority { get; set; }

    /// <summary>
    /// Reason for the build.
    /// </summary>
    public string reason { get; set; }

    /// <summary>
    /// User for whom the build was requested.
    /// </summary>
    public BuildRequestedfor requestedFor { get; set; }

    /// <summary>
    /// User who requested the build.
    /// </summary>
    public BuildRequestedby requestedBy { get; set; }

    /// <summary>
    /// Date when the build was last changed.
    /// </summary>
    public DateTime lastChangedDate { get; set; }

    /// <summary>
    /// User who last changed the build.
    /// </summary>
    public BuildLastchangedby lastChangedBy { get; set; }

    /// <summary>
    /// Orchestration plan for the build.
    /// </summary>
    public BuildOrchestrationplan orchestrationPlan { get; set; }

    /// <summary>
    /// Logs for the build.
    /// </summary>
    public BuildLogs logs { get; set; }

    /// <summary>
    /// Repository information for the build.
    /// </summary>
    public BuildRepository repository { get; set; }

    /// <summary>
    /// Indicates if the build is retained by a release.
    /// </summary>
    public bool retainedByRelease { get; set; }

    /// <summary>
    /// Build that triggered this build.
    /// </summary>
    public object triggeredByBuild { get; set; }

    /// <summary>
    /// Indicates if the commit message is appended to the run name.
    /// </summary>
    public bool appendCommitMessageToRunName { get; set; }
}