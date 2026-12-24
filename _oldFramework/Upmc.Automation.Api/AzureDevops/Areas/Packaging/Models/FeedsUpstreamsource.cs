namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents an upstream source for a feed.
/// </summary>
public class FeedsUpstreamsource
{
    /// <summary>
    /// Gets or sets the unique identifier of the upstream source.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the upstream source.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the protocol used by the upstream source.
    /// </summary>
    public string protocol { get; set; }

    /// <summary>
    /// Gets or sets the location of the upstream source.
    /// </summary>
    public string location { get; set; }

    /// <summary>
    /// Gets or sets the display location of the upstream source.
    /// </summary>
    public string displayLocation { get; set; }

    /// <summary>
    /// Gets or sets the type of the upstream source.
    /// </summary>
    public string upstreamSourceType { get; set; }

    /// <summary>
    /// Gets or sets the status of the upstream source.
    /// </summary>
    public string status { get; set; }
}