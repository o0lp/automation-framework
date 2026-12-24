namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents links related to a dashboard.
/// </summary>
public class Dashboards_Links
{
    /// <summary>
    /// The self link.
    /// </summary>
    public DashboardsSelf self { get; set; }

    /// <summary>
    /// The group link.
    /// </summary>
    public DashboardsGroup group { get; set; }
}