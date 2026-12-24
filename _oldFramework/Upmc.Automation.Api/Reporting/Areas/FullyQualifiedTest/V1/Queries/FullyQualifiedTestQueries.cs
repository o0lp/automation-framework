using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Queries;

/// <summary>
/// Provides methods for querying Fully Qualified Test data from the database.
/// </summary>
public static class FullyQualifiedTestQueries
{
    /// <summary>
    /// Executes a database query to retrieve all fully qualified test records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of fully qualified test data from the database.
    /// </returns>
    public static QueryResult GetFullyQualifiedTest()
    {
        const string query = @"
            SELECT [Id],
	            [RepositoryName],
	            [TestTag],
	            [TestPath],
	            [CreatedDate],
	            [UpdatedDate],
	            [IsArchived],
                [TeamName]
            FROM [dbo].[FullyQualifiedTest] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}