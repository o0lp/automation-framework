using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for handling LaunchDarkly documentation data, including deserialization from service responses and database retrieval.
/// </summary>
public static class LaunchDarklyDocumentationSharedSteps
{
    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a <see cref="LaunchDarklyDocumentationModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized LaunchDarkly documentation data.</param>
    /// <returns>
    /// A <see cref="LaunchDarklyDocumentationModel"/> object representing the deserialized documentation.
    /// </returns>
    public static LaunchDarklyDocumentationModel GetLaunchDarklyDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<LaunchDarklyDocumentationModel>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a list of <see cref="LaunchDarklyDocumentationModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized LaunchDarkly documentation data.</param>
    /// <returns>
    /// A list of <see cref="LaunchDarklyDocumentationModel"/> objects representing the deserialized documentation.
    /// </returns>
    public static List<LaunchDarklyDocumentationModel> GetAllLaunchDarklyDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<LaunchDarklyDocumentationModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves the most recently updated LaunchDarkly documentation record from the database.
    /// </summary>
    /// <returns>
    /// A <see cref="LaunchDarklyDocumentationModel"/> object representing the latest documentation entry, or <c>null</c> if no records exist.
    /// </returns>
    public static LaunchDarklyDocumentationModel GetLaunchDarklyDocumentationDb()
    {
        var result = LaunchDarklyDocumentationQueries.GetLaunchDarklyDocumentation();
        return result.Rows.Select(row => new LaunchDarklyDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            FlagName = row.Field<string>("FlagName"),
            OnOff = row.Field<bool>("OnOff"),
            IsRunning = row.Field<bool>("IsRunning"),
            TestPath = row.Field<string>("TestPath"),
            IsArchived = row.Field<bool>("IsArchived"),
            LastUpdated = DateTime.SpecifyKind(row.Field<DateTime>("LastUpdated"), DateTimeKind.Local)
        }).OrderByDescending(x => x.LastUpdated).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves the most recently updated LaunchDarkly documentation record from the database after an update operation.
    /// </summary>
    /// <returns>
    /// A <see cref="LaunchDarklyDocumentationModel"/> object representing the latest updated documentation entry, or <c>null</c> if no records exist.
    /// </returns>
    public static LaunchDarklyDocumentationModel GetLaunchDarklyDocumentationUpdateDb()
    {
        var result = LaunchDarklyDocumentationQueries.GetLaunchDarklyDocumentationUpdate();
        return result.Rows.Select(row => new LaunchDarklyDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            FlagName = row.Field<string>("FlagName"),
            OnOff = row.Field<bool>("OnOff"),
            IsRunning = row.Field<bool>("IsRunning"),
            TestPath = row.Field<string>("TestPath"),
            IsArchived = row.Field<bool>("IsArchived"),
            LastUpdated = DateTime.SpecifyKind(row.Field<DateTime>("LastUpdated"), DateTimeKind.Local)
        }).OrderByDescending(x => x.LastUpdated).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all non-archived LaunchDarkly documentation records from the database, excluding entries from filtered repository names.
    /// </summary>
    /// <returns>
    /// A list of <see cref="LaunchDarklyDocumentationModel"/> objects that are not archived and do not belong to filtered repositories.
    /// </returns>
    public static List<LaunchDarklyDocumentationModel> GetAllLaunchDarklyDocumentationDb()
    {
        var result = LaunchDarklyDocumentationQueries.GetLaunchDarklyDocumentation();
        List<string> filteredRepositoryNames =
        [
            "_",
            "PC-Automation",
            "PC-LaunchDarkly",
            "Microservice-Test",
            "Upmc.QA.Automation.Utilities",
            "Upmc.QA.Automation.DataAccess"
        ];
        return result.Rows.Select(row => new LaunchDarklyDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            FlagName = row.Field<string>("FlagName"),
            OnOff = row.Field<bool>("OnOff"),
            IsRunning = row.Field<bool>("IsRunning"),
            TestPath = row.Field<string>("TestPath"),
            IsArchived = row.Field<bool>("IsArchived"),
            LastUpdated = DateTime.SpecifyKind(row.Field<DateTime>("LastUpdated"), DateTimeKind.Local)
        }).Where(i => !filteredRepositoryNames.Any(e => i.RepositoryName.ToLower().Contains(e.ToLower()))).ToList();
    }
}