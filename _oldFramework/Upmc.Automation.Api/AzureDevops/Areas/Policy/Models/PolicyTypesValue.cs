
namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

/// <summary>
/// Represents the details of a single policy type.
/// </summary>
public class PolicyTypesValue
{
    /// <summary>
    /// Gets or sets the description of the policy type.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the links related to the policy type.
    /// </summary>
    public PolicyTypes_Links _links { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the policy type.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the URL to the policy type resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the display name of the policy type.
    /// </summary>
    public string displayName { get; set; }
}