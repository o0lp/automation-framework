using Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Represents the details of a single Azure DevOps team.
/// </summary>
public class TeamsValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the team.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the team.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the team resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the description of the team.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the identity URL of the team.
    /// </summary>
    public string identityUrl { get; set; }

    /// <summary>
    /// Gets or sets the name of the project to which the team belongs.
    /// </summary>
    public string projectName { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the project to which the team belongs.
    /// </summary>
    public string projectId { get; set; }

    /// <summary>
    /// Gets or sets the list of dashboards associated with the team.
    /// </summary>
    public List<DashboardsCompareModel> Dashboards { get; set; }
}