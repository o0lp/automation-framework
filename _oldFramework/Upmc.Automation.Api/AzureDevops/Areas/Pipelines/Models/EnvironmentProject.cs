namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents the project associated with an environment.
/// </summary>
public class EnvironmentProject
{
    /// <summary>
    /// Gets or sets the unique identifier of the project.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the project.
    /// </summary>
    public object name { get; set; }
}