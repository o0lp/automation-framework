namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents the links related to a descriptor.
/// </summary>
public class Descriptor_Links
{
    /// <summary>
    /// Gets or sets the self link for the descriptor.
    /// </summary>
    public DescriptorSelf self { get; set; }

    /// <summary>
    /// Gets or sets the storage key link for the descriptor.
    /// </summary>
    public DescriptorStoragekey storageKey { get; set; }

    /// <summary>
    /// Gets or sets the subject link for the descriptor.
    /// </summary>
    public DescriptorSubject subject { get; set; }
}