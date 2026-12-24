namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Model used for comparing environments by resources and name.
/// </summary>
public class EnvironmentCompareModel
{
    /// <summary>
    /// Gets or sets the resources associated with the environment.
    /// </summary>
    public Resource[] resources { get; set; }

    /// <summary>
    /// Gets or sets the name of the environment for comparison.
    /// </summary>
    public string name { get; set; }
}