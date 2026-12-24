namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Service;

internal class DistributedTaskService
{
    internal ServiceRequest GetVariableGroups(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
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
            Route = "_apis/distributedtask/variablegroups",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetAgentPools(DevOpsOrganization devOpsOrganization)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/",
            Route = "_apis/distributedtask/pools",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetTaskGroups(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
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
            Route = "_apis/distributedtask/taskgroups",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}