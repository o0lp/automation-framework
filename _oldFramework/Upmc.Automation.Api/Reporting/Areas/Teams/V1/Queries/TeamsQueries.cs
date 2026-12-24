using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.Queries;

/// <summary>
/// Provides methods for querying Teams data from the database.
/// </summary>
public static class TeamsQueries
{
    /// <summary>
    /// Executes a database query to retrieve all team records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of team data from the database.
    /// </returns>
    public static QueryResult GetTeams()
    {
        const string query = @"
            SELECT [Id],
	            [TeamName],
                [Email],
                [IsArchived]
            FROM [dbo].[Teams] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}