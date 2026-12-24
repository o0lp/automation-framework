namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents the details of an individual artifact packaging feed.
/// </summary>
public class FeedsValue
{
    /// <summary>
    /// Gets or sets the description of the feed.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the URL of the feed.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links associated with the feed.
    /// </summary>
    public Feeds_Links _links { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether deleted package versions are hidden.
    /// </summary>
    public bool hideDeletedPackageVersions { get; set; }

    /// <summary>
    /// Gets or sets the default view ID of the feed.
    /// </summary>
    public string defaultViewId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the feed.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the feed.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether upstream sources are enabled.
    /// </summary>
    public bool upstreamEnabled { get; set; }

    /// <summary>
    /// Gets or sets the view ID associated with the feed.
    /// </summary>
    public object viewId { get; set; }

    /// <summary>
    /// Gets or sets the view name associated with the feed.
    /// </summary>
    public object viewName { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified name of the feed.
    /// </summary>
    public string fullyQualifiedName { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified ID of the feed.
    /// </summary>
    public string fullyQualifiedId { get; set; }

    /// <summary>
    /// Gets or sets the array of upstream sources for the feed.
    /// </summary>
    public FeedsUpstreamsource[] upstreamSources { get; set; }

    /// <summary>
    /// Gets or sets the capabilities of the feed.
    /// </summary>
    public string capabilities { get; set; }

    /// <summary>
    /// Gets or sets the project associated with the feed.
    /// </summary>
    public FeedsProject project { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feed is enabled.
    /// </summary>
    public bool isEnabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether badges are enabled for the feed.
    /// </summary>
    public bool badgesEnabled { get; set; }

    /// <summary>
    /// Gets or sets the date when upstream was enabled or changed.
    /// </summary>
    public DateTime upstreamEnabledChangedDate { get; set; }
}