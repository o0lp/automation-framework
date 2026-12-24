using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Queries;

/// <summary>
/// Provides database query methods for Service Documentation operations in version 1.
/// </summary>
public static class ServiceDocumentationQueries
{
    /// <summary>
    /// Gets Service Documentation query result from the database.
    /// </summary>
    /// <returns>A <see cref="QueryResult"/> containing the Service Documentation data.</returns>
    public static QueryResult GetServiceDocumentation()
    {
        const string query = @"
            SELECT [Id],
	            [RepositoryName],
	            [Environment],
	            [ApiDocumentation],
	            [Method],
	            [ApiAutomation],
	            [Reason],
	            [LastRunDate],
	            [IsRunning],
	            [IsArchived],
                [TeamName]
            FROM [dbo].[ServiceDocumentation] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}