namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Service;

internal class PackagingService
{
    internal ServiceRequest GetFeedsOrganization(DevOpsOrganization devOpsOrganization)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://feeds.dev.azure.com/{organization}/",
            Route = "_apis/packaging/feeds",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetFeedsProject(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://feeds.dev.azure.com/{organization}/{project}/",
            Route = "_apis/packaging/feeds",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetFeedPackagesByFeedIdOrganization(DevOpsOrganization devOpsOrganization, string feedId, int top, Guid directUpstreamId, bool isListed)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "$top", top.ToString() },
            { "directUpstreamId", directUpstreamId.ToString() },
            { "isListed", isListed.ToString() },
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://feeds.dev.azure.com/{organization}/",
            Route = $"_apis/packaging/feeds/{feedId}/packages",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetFeedPackagesByFeedIdProject(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string feedId, int top, Guid directUpstreamId, bool isListed)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "$top", top.ToString() },
            { "directUpstreamId", directUpstreamId.ToString() },
            { "isListed", isListed.ToString() },
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://feeds.dev.azure.com/{organization}/{project}/",
            Route = $"_apis/packaging/feeds/{feedId}/packages",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}