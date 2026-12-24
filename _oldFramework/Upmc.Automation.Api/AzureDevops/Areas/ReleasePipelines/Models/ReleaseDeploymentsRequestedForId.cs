namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents requested for ID information.
/// </summary>
public class ReleaseDeploymentsRequestedForId
{
    /// <summary>
    /// Gets or sets the ID.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public object name { get; set; }
}