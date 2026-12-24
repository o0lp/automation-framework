using Upmc.Automation.Domain.DB;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Queries;

/// <summary>
/// Provides database queries for NSB Pretest Documentation.
/// </summary>
public static class NsbPretestDocumentationQueries
{
    /// <summary>
    /// Gets NSB Pretest Documentation query result from the database.
    /// </summary>
    /// <returns>A <see cref="QueryResult"/> containing the documentation data.</returns>
    public static QueryResult GetNsbPretestDocumentation()
    {
        const string query = @"
            SELECT [Id]
              ,[RepositoryName]
              ,[Environment]
              ,[TokenName]
              ,[PortNumber]
              ,[Server]
              ,[Tags]
              ,[HealthCheckUrl]
              ,[VersionCheckUrl]
              ,[DefaultCheckUrl]
              ,[InfoCheckUrl]
              ,[Reason]
              ,[LastRunDate]
              ,[IsRunningHealth]
              ,[IsRunningVersion]
              ,[IsRunningDefault]
              ,[IsRunningInfo]
              ,[IsArchived]
              ,[ExpectedStatusCode]
              ,[ExpectedStatusCodeHealth]
              ,[ExpectedStatusCodeVersion]
              ,[ExpectedStatusCodeDefault]
              ,[ExpectedStatusCodeInfo]
              ,[Name]
              ,[IsDrMode]
              ,[IsDarkDeployed]
              ,[TeamName]
            FROM [dbo].[NsbPretestDocumentation] WITH (NOLOCK)";
        return new SelectQuery(query)
            .RunQuery(ReportingSettings.REPORTING_AUTOMATION_DB_CONNECTION,
                isNonSelect: false,
                formatQuery: true,
                suppressLogs: false);
    }
}