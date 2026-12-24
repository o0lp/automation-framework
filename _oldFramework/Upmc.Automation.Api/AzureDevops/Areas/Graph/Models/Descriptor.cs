namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents a descriptor object in Azure DevOps Graph API.
/// </summary>
public class Descriptor
{
    /// <summary>
    /// Gets or sets the descriptor value.
    /// </summary>
    public string value { get; set; }

    /// <summary>
    /// Gets or sets the links associated with the descriptor.
    /// </summary>
    public Descriptor_Links _links { get; set; }
}