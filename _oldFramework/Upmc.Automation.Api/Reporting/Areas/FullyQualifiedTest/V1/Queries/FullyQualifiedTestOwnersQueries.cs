using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Queries;

/// <summary>
/// Provides methods for querying Fully Qualified Test owner data from the database.
/// </summary>
public static class FullyQualifiedTestOwnersQueries
{
    /// <summary>
    /// Executes a database query to retrieve all fully qualified test owner records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of fully qualified test owner data from the database.
    /// </returns>
    public static QueryResult GetFullyQualifiedTestOwners()
    {
        const string query = @"
            SELECT [FullyQualifiedTestId]
                  ,[OwnerId]
                  ,[IsArchived]
            FROM [dbo].[FullyQualifiedTestOwners] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}