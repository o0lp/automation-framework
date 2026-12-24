using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Queries;

/// <summary>
/// Provides database query methods for UI Performance (version 1).
/// </summary>
public static class UiPerformanceQueries
{
    /// <summary>
    /// Gets UI Performance query result from the database.
    /// </summary>
    /// <returns>A <see cref="QueryResult"/> containing the UI Performance data.</returns>
    public static QueryResult GetUiPerformance()
    {
        const string query = @"
            SELECT [Id],
	            [RepositoryName],
	            [Environment],
	            [Url],
	            [UsedJSHeapSize],
	            [TotalJSHeapSize],
	            [JsHeapSizeLimit],
	            [CreatedDate],
	            [UpdatedDate],
	            [IsArchived],
	            [UsedJSHeapSize2],
	            [UsedJSHeapSizePercentage]
            FROM [dbo].[UiPerformance] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}