namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents the details of a dashboard.
/// </summary>
public class DashboardsValue
{
    /// <summary>
    /// The unique identifier of the dashboard.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// The name of the dashboard.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// The refresh interval for the dashboard.
    /// </summary>
    public int refreshInterval { get; set; }

    /// <summary>
    /// The position of the dashboard.
    /// </summary>
    public int position { get; set; }

    /// <summary>
    /// The entity tag for the dashboard.
    /// </summary>
    public string eTag { get; set; }

    /// <summary>
    /// The group identifier associated with the dashboard.
    /// </summary>
    public string groupId { get; set; }

    /// <summary>
    /// The owner identifier of the dashboard.
    /// </summary>
    public string ownerId { get; set; }

    /// <summary>
    /// The scope of the dashboard.
    /// </summary>
    public string dashboardScope { get; set; }

    /// <summary>
    /// The date the dashboard was last modified.
    /// </summary>
    public DateTime modifiedDate { get; set; }

    /// <summary>
    /// The date the dashboard was last accessed.
    /// </summary>
    public DateTime lastAccessedDate { get; set; }

    /// <summary>
    /// The global parameters configuration for the dashboard.
    /// </summary>
    public object globalParametersConfig { get; set; }

    /// <summary>
    /// The URL of the dashboard.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Links related to the dashboard.
    /// </summary>
    public Dashboards_Links _links { get; set; }

    /// <summary>
    /// The list of widget comparison models for the dashboard.
    /// </summary>
    public List<WidgetsCompareModel> WidgetsCompareModel { get; set; }
}