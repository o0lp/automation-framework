using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Queries;

/// <summary>
/// Provides methods for querying LaunchDarkly documentation data from the database.
/// </summary>
public static class LaunchDarklyDocumentationQueries
{
    /// <summary>
    /// Executes a database query to retrieve all LaunchDarkly documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of LaunchDarkly documentation data from the database.
    /// </returns>
    public static QueryResult GetLaunchDarklyDocumentation()
    {
        const string query = @"
            SELECT [Id],
	            [RepositoryName],
	            [Environment],
	            [FlagName],
	            [LastUpdated],
	            [IsArchived],
	            [OnOff],
	            [IsRunning],
	            [TestPath]
            FROM [dbo].[LaunchDarklyDocumentation] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }

    /// <summary>
    /// Executes a database query to retrieve updated LaunchDarkly documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of updated LaunchDarkly documentation data from the database.
    /// </returns>
    public static QueryResult GetLaunchDarklyDocumentationUpdate()
    {
        const string query = @"
            SELECT [Id],
	            [RepositoryName],
	            [Environment],
	            [FlagName],
	            [LastUpdated],
	            [IsArchived],
	            [OnOff],
	            [IsRunning],
	            [TestPath]
            FROM [dbo].[LaunchDarklyDocumentation] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}