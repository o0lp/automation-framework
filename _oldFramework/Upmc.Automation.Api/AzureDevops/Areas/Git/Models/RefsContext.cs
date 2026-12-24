namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the context for a reference status.
/// </summary>
public class RefsContext
{
    /// <summary>
    /// Gets or sets the name of the context.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the genre of the context.
    /// </summary>
    public string genre { get; set; }
}