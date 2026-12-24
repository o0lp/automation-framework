namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a deployment condition.
/// </summary>
public class ReleaseDeploymentsCondition
{
    /// <summary>
    /// Gets or sets the condition name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the condition type.
    /// </summary>
    public string conditionType { get; set; }

    /// <summary>
    /// Gets or sets the condition value.
    /// </summary>
    public string value { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the condition result is true.
    /// </summary>
    public bool result { get; set; }
}