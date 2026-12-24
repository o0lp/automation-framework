using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Queries;

/// <summary>
/// Provides methods for querying Committed Work Items data from the database.
/// </summary>
public static class CommittedWorkItemsQueries
{
    /// <summary>
    /// Executes a database query to retrieve all committed work items records.
    /// </summary>
    /// <returns>
    /// A <see cref="QueryResult"/> containing the result set of committed work items data from the database.
    /// </returns>
    public static QueryResult GetCommittedWorkItems()
    {
        const string query = @"
            SELECT [Id],
	            [ReleaseDefinitionId],
	            [ReleaseName],
	            [Url],
	            [EnvironmentDefinitionId],
	            [PreviousReleaseDefinitionId],
	            [ArtifactAlias],
	            [WorkItemId],
	            [Type],
	            [Title],
	            [State],
	            [AreaPath],
	            [IterationPath],
	            [ScheduledRelease],
	            [LastRunDate],
	            [IsArchived],
	            [ReleaseIdentifier]
            FROM [dbo].[CommittedWorkItems] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}