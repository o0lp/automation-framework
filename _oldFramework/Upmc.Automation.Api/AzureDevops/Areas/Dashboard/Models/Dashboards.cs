namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents a collection of dashboards.
/// </summary>
public class Dashboards
{
    /// <summary>
    /// The number of dashboards.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// The array of dashboard values.
    /// </summary>
    public DashboardsValue[] value { get; set; }
}