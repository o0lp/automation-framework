namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Service;

internal class WitService
{
    public ServiceRequest WorkItemQueryLanguageByQuery(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, object data)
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
            Route = "_apis/wit/wiql",
            Method = Method.Post,
            DataObject = data,
            QueryParams = queryParams
        };
    }

    public ServiceRequest WorkItemByWorkItemId(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int workItemId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "5.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = $"_apis/wit/workItems/{workItemId}",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetQueries(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string expand, int depth)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "$expand", expand },
            { "$depth", depth.ToString() },
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}",
            Route = "_apis/wit/queries",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetClassificationNodesByStructureGroup(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string structureGroup, int depth)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "$depth", depth.ToString() },
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}",
            Route = $"_apis/wit/classificationnodes/{structureGroup}",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}