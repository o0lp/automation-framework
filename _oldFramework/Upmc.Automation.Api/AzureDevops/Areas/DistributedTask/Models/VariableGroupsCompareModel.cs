namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Model used for comparing variable groups by name and variables.
/// </summary>
public class VariableGroupsCompareModel
{
    /// <summary>
    /// Gets or sets the name of the variable group.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the variables for comparison.
    /// </summary>
    public dynamic variables { get; set; }
}