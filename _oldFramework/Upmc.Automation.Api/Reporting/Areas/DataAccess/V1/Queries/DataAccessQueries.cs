using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Queries;

/// <summary>
/// Provides methods for querying Data Access information from the database.
/// </summary>
public static class DataAccessQueries
{
    /// <summary>
    /// Executes a database query to retrieve all data access records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of data access records from the database.
    /// </returns>
    public static QueryResult GetDataAccess()
    {
        const string query = @"
            SELECT [Id],
            	[Resource],
            	[Value]
            FROM [dbo].[DataAccess] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}