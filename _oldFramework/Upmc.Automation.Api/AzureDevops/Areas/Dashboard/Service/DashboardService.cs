namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Service;

internal class DashboardService
{
    internal ServiceRequest GetDashboardsByTeam(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string team)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1-preview.3" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/{team}",
            Route = "_apis/dashboard/dashboards",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetDashboardsWidgetsByTeam(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string team, string dashboardId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1-preview.2" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/{team}",
            Route = $"_apis/dashboard/dashboards/{dashboardId}/widgets",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}