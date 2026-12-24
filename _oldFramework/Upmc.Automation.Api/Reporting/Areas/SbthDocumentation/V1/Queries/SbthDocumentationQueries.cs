using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Queries;

/// <summary>
/// Provides methods for querying SBTH Documentation data from the database.
/// </summary>
public static class SbthDocumentationQueries
{
    /// <summary>
    /// Executes a database query to retrieve all SBTH documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of SBTH documentation records from the database.
    /// </returns>
    public static QueryResult GetSbthDocumentation()
    {
        const string query = @"
            SELECT [Id],
                [RepoName],
                [Environment],
                [EndpointName],
                [LastUpdated],
                [IsArchived],
                [CommandType],
                [IsRunning],
                [TestPath]
            FROM [dbo].[SbthDocumentation] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }

    /// <summary>
    /// Executes a database query to retrieve updated SBTH documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of updated SBTH documentation records from the database.
    /// </returns>
    public static QueryResult GetSbthDocumentationUpdate()
    {
        const string query = @"
            SELECT [Id],
                [RepoName],
                [Environment],
                [EndpointName],
                [LastUpdated],
                [IsArchived],
                [CommandType],
                [IsRunning],
                [TestPath]
            FROM [dbo].[SbthDocumentation] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}