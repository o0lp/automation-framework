namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Service;

internal class ReleaseService
{
    public ServiceRequest GetReleasesByDefinition(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int releaseDefinitionId, int definitionEnvironmentId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "definitionId", releaseDefinitionId.ToString()},
            { "definitionEnvironmentId", definitionEnvironmentId.ToString()},
            { "$top", "2"},
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://vsrm.dev.azure.com/{organization}/{project}/",
            Route = "_apis/release/releases",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetDeploymentArtifactAlias(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int releaseDefinitionId, int environmentDefinitionId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "definitionId", releaseDefinitionId.ToString()},
            { "definitionEnvironmentId", environmentDefinitionId.ToString()},
            { "$top", "1"},
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://vsrm.dev.azure.com/{organization}/{project}/",
            Route = "_apis/release/deployments",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetReleaseDefinitions(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://vsrm.dev.azure.com/{organization}/{project}/",
            Route = "_apis/release/definitions",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetCommittedWorkItemsByArtifact(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int currentReleaseId, int previousReleaseId, string artifactAlias)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "baseReleaseId", previousReleaseId.ToString() },
            { "artifactAlias", artifactAlias },
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://vsrm.dev.azure.com/{organization}/{project}/",
            Route = $"_apis/release/releases/{currentReleaseId}/workitems",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    public ServiceRequest GetReleases(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, int releaseDefinitionId, int definitionEnvironmentId)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "definitionId", releaseDefinitionId.ToString() },
            { "definitionEnvironmentId", definitionEnvironmentId.ToString() },
            { "$top", "2" },
            { "api-version", "7.2-preview.2" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://vsrm.dev.azure.com/{organization}/{project}/",
            Route = "_apis/release/releases",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}