namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Service;

internal class GitService
{
    internal ServiceRequest GetRepositories(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "4.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_apis/git/repositories",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetRepositoryCommits(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string repositoryId, string version, int top)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "searchCriteria.itemVersion.version", version },
            { "searchCriteria.$top", top.ToString() },
            { "api-version", "4.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_apis/git/repositories/{repositoryId}/commits",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetDefaultBranch(DevOpsOrganization devOpsOrg, DevOpsProject devOpsProject, string repositoryId)
    {
        var organization = devOpsOrg == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrg.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = $"_apis/git/repositories/{repositoryId}",
            Method = Method.Get,
            QueryParams = new Dictionary<string, string>
            {
                { "api-version", "7.1" }
            }
        };
    }
}