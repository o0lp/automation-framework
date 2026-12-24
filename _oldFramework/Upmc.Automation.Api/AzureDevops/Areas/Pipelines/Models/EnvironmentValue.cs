namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents the details of a single pipeline environment.
/// </summary>
public class EnvironmentValue
{
    /// <summary>
    /// Gets or sets the resources associated with the environment.
    /// </summary>
    public Resource[] resources { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the environment.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the name of the environment.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the description of the environment.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the user who created the environment.
    /// </summary>
    public EnvironmentCreatedby createdBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the environment was created.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// Gets or sets the user who last modified the environment.
    /// </summary>
    public EnvironmentLastmodifiedby lastModifiedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the environment was last modified.
    /// </summary>
    public DateTime lastModifiedOn { get; set; }

    /// <summary>
    /// Gets or sets the project associated with the environment.
    /// </summary>
    public EnvironmentProject project { get; set; }
}