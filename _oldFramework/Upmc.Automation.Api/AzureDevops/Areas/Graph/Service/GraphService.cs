namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Service;

internal class GraphService
{
    internal ServiceRequest GetUsers(DevOpsOrganization devOpsOrganization, string continuationToken, string scopeDescriptor)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "continuationToken", continuationToken },
            { "scopeDescriptor", scopeDescriptor },
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://vssps.dev.azure.com/{organization}/",
            Route = "_apis/graph/users",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetDescriptorsByStorageKey(DevOpsOrganization devOpsOrganization, string storageKey)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://vssps.dev.azure.com/{organization}/",
            Route = $"_apis/graph/descriptors/{storageKey}",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetGroups(DevOpsOrganization devOpsOrganization, string continuationToken, string scopeDescriptor)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "continuationToken", continuationToken },
            { "scopeDescriptor", scopeDescriptor },
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://vssps.dev.azure.com/{organization}/",
            Route = "_apis/graph/groups",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}