using Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Service;

internal class SearchService
{
    public ServiceRequest Search(DevOpsOrganization devOpsOrganization, DevOpsProject devOpsProject, SearchModel data)
    {
        var json = data.GetJsonFromModel();
        // Replace "top" with "$top" and "skip" with "$skip" in the JSON string
        json = json.Replace("\"top\"", "\"$top\"").Replace("\"skip\"", "\"$skip\"");

        var organization = devOpsOrganization == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrganization.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();
        var queryParams = new Dictionary<string, string>
        {
            { "api-version", "7.1" }
        };

        return new ServiceRequest
        {
            BaseUrl = $"https://almsearch.dev.azure.com/{organization}/{project}/",
            Route = "_apis/search/codesearchresults",
            Method = Method.Post,
            Json = json,
            QueryParams = queryParams
        };
    }
}