namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Service;

internal class BuildService
{
    public ServiceRequest GetBuildInformationByDefinitionId(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int definitionId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "definitionId", definitionId.ToString() },
            { "__rt", "fps" },
            { "__ver", "2" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_build",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetBuildByBuildId(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int buildId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.2-preview.2" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = $"_apis/build/builds/{buildId}",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetCommittedWorkItemsByBuildId(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int buildId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.2-preview.2" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = $"_apis/build/builds/{buildId}/workitems",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}