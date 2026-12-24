using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.Queries;

/// <summary>
/// Provides query methods for retrieving Urls data from the database in V1.
/// </summary>
public static class UrlsQueries
{
    /// <summary>
    /// Retrieves all teams from the database.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of teams.
    /// </returns>
    public static QueryResult GetUrls()
    {
        const string query = @"
            SELECT [Id]
              ,[RepositoryName]
              ,[Environment]
              ,[ServiceUri]
              ,[Url]
              ,[TokenUri]
              ,[SwaggerUrl]
              ,[MonolithJsonLocation]
              ,[MonolithAdminJsonLocation]
              ,[IsArchived]
            FROM [dbo].[Urls] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}