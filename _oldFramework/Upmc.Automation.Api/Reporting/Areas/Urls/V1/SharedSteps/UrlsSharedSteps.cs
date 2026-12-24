using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.SharedSteps;

/// <summary>
/// Provides shared step methods for Urls operations in V1.
/// </summary>
public static class UrlsSharedSteps
{
    /// <summary>
    /// Deserializes the teams data from a <see cref="ReportingResponse"/> into a list of <see cref="UrlsModel"/> objects.
    /// </summary>
    /// <param name="response">The service response containing serialized teams data.</param>
    /// <returns>
    /// A list of <see cref="UrlsModel"/> objects representing the teams.
    /// </returns>
    public static List<UrlsModel> GetUrls(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<UrlsModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves a list of <see cref="UrlsModel"/> objects from the database.
    /// </summary>
    /// <returns>
    /// A list of <see cref="UrlsModel"/> objects representing the teams retrieved from the database.
    /// </returns>
    public static List<UrlsModel> GetUrlsDb()
    {
        var result = UrlsQueries.GetUrls();
        return result.Rows.Select(row => new UrlsModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            ServiceUri = row.Field<string>("ServiceUri"),
            Url = row.Field<string>("Url"),
            TokenUri = row.Field<string>("TokenUri"),
            SwaggerUrl = row.Field<string>("SwaggerUrl"),
            MonolithJsonLocation = row.Field<string>("MonolithJsonLocation"),
            MonolithAdminJsonLocation = row.Field<string>("MonolithAdminJsonLocation"),
            IsArchived = row.Field<bool>("IsArchived"),
        }).ToList();
    }
}