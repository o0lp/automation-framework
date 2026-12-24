namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents the details of a dashboard widget.
/// </summary>
public class WidgetsValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the widget.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the entity tag for concurrency control.
    /// </summary>
    public string eTag { get; set; }

    /// <summary>
    /// Gets or sets the name of the widget.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the position of the widget on the dashboard.
    /// </summary>
    public WidgetsPosition position { get; set; }

    /// <summary>
    /// Gets or sets the size of the widget.
    /// </summary>
    public WidgetsSize size { get; set; }

    /// <summary>
    /// Gets or sets the settings for the widget in serialized format.
    /// </summary>
    public string settings { get; set; }

    /// <summary>
    /// Gets or sets the version information for the widget settings.
    /// </summary>
    public WidgetsSettingsversion settingsVersion { get; set; }

    /// <summary>
    /// Gets or sets the artifact identifier associated with the widget.
    /// </summary>
    public string artifactId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the widget is enabled.
    /// </summary>
    public bool isEnabled { get; set; }

    /// <summary>
    /// Gets or sets the content URI for the widget.
    /// </summary>
    public object contentUri { get; set; }

    /// <summary>
    /// Gets or sets the contribution identifier for the widget.
    /// </summary>
    public string contributionId { get; set; }

    /// <summary>
    /// Gets or sets the type identifier for the widget.
    /// </summary>
    public string typeId { get; set; }

    /// <summary>
    /// Gets or sets the configuration contribution identifier for the widget.
    /// </summary>
    public string configurationContributionId { get; set; }

    /// <summary>
    /// Gets or sets the relative configuration contribution identifier for the widget.
    /// </summary>
    public string configurationContributionRelativeId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the widget name is configurable.
    /// </summary>
    public bool isNameConfigurable { get; set; }

    /// <summary>
    /// Gets or sets the URL of the loading image for the widget.
    /// </summary>
    public string loadingImageUrl { get; set; }

    /// <summary>
    /// Gets or sets the lightbox options for the widget.
    /// </summary>
    public WidgetsLightboxoptions lightboxOptions { get; set; }
}