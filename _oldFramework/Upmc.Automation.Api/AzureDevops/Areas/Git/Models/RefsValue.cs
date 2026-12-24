namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the details of a single Git reference.
/// </summary>
public class RefsValue
{
    /// <summary>
    /// Gets or sets the name of the reference (e.g., branch or tag name).
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the object ID (commit SHA) the reference points to.
    /// </summary>
    public string objectId { get; set; }

    /// <summary>
    /// Gets or sets the creator information for the reference.
    /// </summary>
    public RefsCreator creator { get; set; }

    /// <summary>
    /// Gets or sets the URL to the reference resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the array of status objects associated with the reference.
    /// </summary>
    public RefsStatus[] statuses { get; set; }
}