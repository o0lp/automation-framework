namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents a collection of dashboard widgets.
/// </summary>
public class Widgets
{
    /// <summary>
    /// The number of widgets.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// The array of widget values.
    /// </summary>
    public WidgetsValue[] value { get; set; }
}