namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents lightbox options for a widget.
/// </summary>
public class WidgetsLightboxoptions
{
    /// <summary>
    /// Gets or sets the width of the lightbox in pixels.
    /// </summary>
    public int width { get; set; }

    /// <summary>
    /// Gets or sets the height of the lightbox in pixels.
    /// </summary>
    public int height { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the lightbox is resizable by the user.
    /// </summary>
    public bool resizable { get; set; }
}