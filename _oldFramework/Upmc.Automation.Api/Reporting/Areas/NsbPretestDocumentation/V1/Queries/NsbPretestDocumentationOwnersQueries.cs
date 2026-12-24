using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Queries;

/// <summary>
/// Provides database queries for NSB Pretest Documentation.
/// </summary>
public static class NsbPretestDocumentationOwnersQueries
{
    /// <summary>
    /// Gets NSB Pretest Documentation query result from the database.
    /// </summary>
    /// <returns>A <see cref="QueryResult"/> containing the documentation data.</returns>
    public static QueryResult GetNsbPretestDocumentationOwners()
    {
        const string query = @"
            SELECT [NsbPretestDocumentationId]
                  ,[OwnerId]
                  ,[IsArchived]
            FROM [dbo].[NsbPretestDocumentationOwners] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}