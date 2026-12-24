namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Service;

internal class GroupEntitlementsService
{
    internal ServiceRequest GetGroupEntitlementsMembers(DevOpsOrganization devOpsOrganization, string groupId, int maxResults, string pagingToken)
    {
        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "maxResults", maxResults.ToString() },
            { "pagingToken", pagingToken },
            { "api-version", "7.1-preview.1" }
        };
        return new ServiceRequest
        {
            BaseUrl = $"https://vsaex.dev.azure.com/{organization}/",
            Route = $"_apis/GroupEntitlements/{groupId}/members",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}