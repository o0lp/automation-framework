namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Service;

internal class ProjectsService
{
    public ServiceRequest GetTeamsByProject(DevOpsOrganization devOpsOrganization, string projectId, int top)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "$top", top.ToString() },
            { "api-version", "7.1-preview.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/",
            Route = $"_apis/projects/{projectId}/teams",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetProjects(DevOpsOrganization devOpsOrganization)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default
            ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION
            : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1-preview.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/",
            Route = "_apis/projects",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}