namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Service;

internal class PipelinesService
{
    public ServiceRequest GetAllEnvironments(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int top)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "expands", "resourceReferences" },
            { "$top", top.ToString() },
            { "api-version", "7.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_apis/pipelines/environments",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetEnvironmentsByName(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string name)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "name", name},
            { "api-version", "7.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_apis/pipelines/environments",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetEnvironmentByEnvironmentId(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int environmentId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "expands", "resourceReferences" },
            { "api-version", "7.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = $"_apis/pipelines/environments/{environmentId}",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetBuilds(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_apis/pipelines",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}