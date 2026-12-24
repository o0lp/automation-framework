namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the default values and metadata for a variable group.
/// </summary>
public class ValueTokenDefaults
{
    /// <summary>
    /// Gets or sets the variables contained in the group.
    /// </summary>
    public dynamic variables { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the variable group.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the type of the variable group.
    /// </summary>
    public string type { get; set; }

    /// <summary>
    /// Gets or sets the name of the variable group.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the description of the variable group.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the user who created the variable group.
    /// </summary>
    public Createdby createdBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the variable group was created.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// Gets or sets the user who last modified the variable group.
    /// </summary>
    public Modifiedby modifiedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the variable group was last modified.
    /// </summary>
    public DateTime modifiedOn { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the variable group is shared.
    /// </summary>
    public bool isShared { get; set; }

    /// <summary>
    /// Gets or sets the project references for the variable group.
    /// </summary>
    public object variableGroupProjectReferences { get; set; }
}