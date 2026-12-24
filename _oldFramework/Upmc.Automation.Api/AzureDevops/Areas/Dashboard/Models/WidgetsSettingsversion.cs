namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents the version of widget settings.
/// </summary>
public class WidgetsSettingsversion
{
    /// <summary>
    /// Gets or sets the major version number of the widget settings.
    /// </summary>
    public int major { get; set; }

    /// <summary>
    /// Gets or sets the minor version number of the widget settings.
    /// </summary>
    public int minor { get; set; }

    /// <summary>
    /// Gets or sets the patch version number of the widget settings.
    /// </summary>
    public int patch { get; set; }
}