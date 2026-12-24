using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Queries;

/// <summary>
/// Provides methods for querying Agent Settings data from the database.
/// </summary>
public static class AgentSettingsQueries
{
    /// <summary>
    /// Executes a database query to retrieve all agent settings records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of agent settings data from the database.
    /// </returns>
    public static QueryResult GetAgentSettings()
    {
        const string query = @"
            SELECT [Id],
             [DropLocation],
             [SettingsDeployLocation],
             [MachineName],
             [ScreenshotsSharedFolder],
             [TestUserEmail]
            FROM [dbo].[AgentSettings] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}