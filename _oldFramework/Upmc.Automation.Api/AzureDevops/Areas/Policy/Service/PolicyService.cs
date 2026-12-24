namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Service;

internal class PolicyService
{
    internal ServiceRequest GetPolicyTypes(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject)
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
            Route = "_apis/policy/types",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    internal ServiceRequest GetPolicyConfigurationsByPolicyType(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, string policyType)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "policyType", policyType },
            { "api-version", "5.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = "_apis/policy/configurations",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}