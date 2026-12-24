namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Model used for comparing references by name.
/// </summary>
public class RefsCompareModel
{
    /// <summary>
    /// Gets or sets the name of the reference for comparison.
    /// </summary>
    public string name { get; set; }
}