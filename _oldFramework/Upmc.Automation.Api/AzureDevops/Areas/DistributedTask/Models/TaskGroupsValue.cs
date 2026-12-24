namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the details of a task group.
/// </summary>
public class TaskGroupsValue
{
    /// <summary>
    /// The array of tasks in the task group.
    /// </summary>
    public TaskGroupTask[] tasks { get; set; }

    /// <summary>
    /// The array of agent types the task group runs on.
    /// </summary>
    public string[] runsOn { get; set; }

    /// <summary>
    /// The revision number of the task group.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// The user who created the task group.
    /// </summary>
    public TaskGroupCreatedby createdBy { get; set; }

    /// <summary>
    /// The date and time the task group was created.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// The user who last modified the task group.
    /// </summary>
    public TaskGroupModifiedby modifiedBy { get; set; }

    /// <summary>
    /// The date and time the task group was last modified.
    /// </summary>
    public DateTime modifiedOn { get; set; }

    /// <summary>
    /// The comment associated with the task group.
    /// </summary>
    public string comment { get; set; }

    /// <summary>
    /// The unique identifier of the task group.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// The name of the task group.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// The version information for the task group.
    /// </summary>
    public TaskGroupVersion version { get; set; }

    /// <summary>
    /// The icon URL for the task group.
    /// </summary>
    public string iconUrl { get; set; }

    /// <summary>
    /// The friendly name of the task group.
    /// </summary>
    public string friendlyName { get; set; }

    /// <summary>
    /// The description of the task group.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// The category of the task group.
    /// </summary>
    public string category { get; set; }

    /// <summary>
    /// The definition type of the task group.
    /// </summary>
    public string definitionType { get; set; }

    /// <summary>
    /// The author of the task group.
    /// </summary>
    public string author { get; set; }

    /// <summary>
    /// The demands required by the task group.
    /// </summary>
    public object[] demands { get; set; }

    /// <summary>
    /// The groups defined in the task group.
    /// </summary>
    public object[] groups { get; set; }

    /// <summary>
    /// The inputs for the task group.
    /// </summary>
    public TaskGroupInput[] inputs { get; set; }

    /// <summary>
    /// The satisfies conditions for the task group.
    /// </summary>
    public object[] satisfies { get; set; }

    /// <summary>
    /// The source definitions for the task group.
    /// </summary>
    public object[] sourceDefinitions { get; set; }

    /// <summary>
    /// The data source bindings for the task group.
    /// </summary>
    public object[] dataSourceBindings { get; set; }

    /// <summary>
    /// The format for the instance name.
    /// </summary>
    public string instanceNameFormat { get; set; }

    /// <summary>
    /// The pre-job execution configuration.
    /// </summary>
    public TaskGroupPrejobexecution preJobExecution { get; set; }

    /// <summary>
    /// The execution configuration.
    /// </summary>
    public TaskGroupExecution execution { get; set; }

    /// <summary>
    /// The post-job execution configuration.
    /// </summary>
    public TaskGroupPostjobexecution postJobExecution { get; set; }

    /// <summary>
    /// The build configuration mapping.
    /// </summary>
    public TaskGroup_Buildconfigmapping _buildConfigMapping { get; set; }
}