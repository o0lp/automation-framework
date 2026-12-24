namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.SharedSteps;

/// <summary>
/// Provides shared step query templates for Azure DevOps work items.
/// </summary>
public class WitSharedSteps
{
    /// <summary>
    /// Gets a WIQL query for active bugs linked to a specific work item.
    /// </summary>
    /// <param name="workItem">The ID of the source work item.</param>
    /// <returns>A JSON string containing the WIQL query.</returns>
    public static string VstsActiveBugsJson(int workItem)
    {
        var jsonBody =
            @"{
                      ""query"": 
                      ""Select 
                      [System.Title],
                      [System.State]
                      FROM WorkItemLinks 
                      WHERE Source.Id = '" + workItem + @"'
                      AND Target.[System.WorkItemType] IN GROUP 'Microsoft.BugCategory'
                      AND Target.State IN ('Approved', 'Committed', 'New', 'Under review')
                      ""
                }";
        return jsonBody;
    }

    /// <summary>
    /// Gets a WIQL query to check if a work item is marked as a known issue.
    /// </summary>
    /// <param name="workItem">The ID of the work item to check.</param>
    /// <returns>A JSON string containing the WIQL query.</returns>
    public static string VstsCheckForKnownIssueJson(int workItem)
    {
        var jsonBody =
            @"{
                      ""query"": 
                      ""Select 
                      [System.Id]
                      FROM WorkItems
                      WHERE [System.Id] = " + workItem + @"
                      AND [Tags] Contains 'Known Issue'
                      ""
                }";
        return jsonBody;
    }
}