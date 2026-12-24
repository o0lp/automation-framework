using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for handling Committed Work Items data, including deserialization from service responses and database retrieval.
/// </summary>
public static class CommittedWorkItemsSharedSteps
{
    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a single <see cref="CommittedWorkItemsModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized committed work item data.</param>
    /// <returns>
    /// A <see cref="CommittedWorkItemsModel"/> object representing the deserialized committed work item.
    /// </returns>
    public static CommittedWorkItemsModel GetCommittedWorkItemsFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<CommittedWorkItemsModel>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a list of <see cref="CommittedWorkItemsModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized committed work items data.</param>
    /// <returns>
    /// A list of <see cref="CommittedWorkItemsModel"/> objects representing the deserialized committed work items.
    /// </returns>
    public static List<CommittedWorkItemsModel> GetAllCommittedWorkItemsFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<CommittedWorkItemsModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves all committed work items from the database by executing the relevant query and mapping the results to <see cref="CommittedWorkItemsModel"/> objects.
    /// </summary>
    /// <returns>
    /// A list of <see cref="CommittedWorkItemsModel"/> objects representing all committed work items in the database.
    /// </returns>
    public static List<CommittedWorkItemsModel> GetAllCommittedWorkItemsDb()
    {
        var result = CommittedWorkItemsQueries.GetCommittedWorkItems();
        return result.Rows.Select(row => new CommittedWorkItemsModel
        {
            Key = row.Field<int>("Id"),
            ReleaseDefinitionId = row.Field<string>("ReleaseDefinitionId"),
            ReleaseName = row.Field<string>("ReleaseName"),
            Url = row.Field<string>("Url"),
            EnvironmentDefinitionId = row.Field<string>("EnvironmentDefinitionId"),
            PreviousReleaseDefinitionId = row.Field<string>("PreviousReleaseDefinitionId"),
            ArtifactAlias = row.Field<string>("ArtifactAlias"),
            WorkItemId = row.Field<string>("WorkItemId"),
            Type = row.Field<string>("Type"),
            Title = row.Field<string>("Title"),
            State = row.Field<string>("State"),
            AreaPath = row.Field<string>("AreaPath"),
            IterationPath = row.Field<string>("IterationPath"),
            ScheduledRelease = row.Field<string>("ScheduledRelease"),
            LastRunDate = DateTime.SpecifyKind(row.Field<DateTime>("LastRunDate"), DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived"),
            ReleaseIdentifier = row.Field<string>("ReleaseIdentifier")
        }).ToList();
    }

    /// <summary>
    /// Retrieves all committed work items from the database that are not archived.
    /// </summary>
    /// <returns>
    /// A list of <see cref="CommittedWorkItemsModel"/> objects where <c>IsArchived</c> is <c>false</c>.
    /// </returns>
    public static List<CommittedWorkItemsModel> GetAllUnarchivedCommittedWorkItemsDb()
    {
        var result = GetAllCommittedWorkItemsDb();
        return result.Where(x => x.IsArchived == false).ToList();
    }

    /// <summary>
    /// Retrieves the first committed work item from the database, or <c>null</c> if no records exist.
    /// </summary>
    /// <returns>
    /// A <see cref="CommittedWorkItemsModel"/> object representing the first committed work item, or <c>null</c> if the database contains no committed work items.
    /// </returns>
    public static CommittedWorkItemsModel GetCommittedWorkItemsDb()
    {
        var result = GetAllCommittedWorkItemsDb();
        return result.FirstOrDefault();
    }
}