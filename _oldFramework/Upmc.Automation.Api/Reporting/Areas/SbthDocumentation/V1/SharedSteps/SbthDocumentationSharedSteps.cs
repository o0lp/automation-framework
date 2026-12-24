using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for handling SBTH Documentation data, including deserialization from service responses and database retrieval.
/// </summary>
public static class SbthDocumentationSharedSteps
{
    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a <see cref="SbthDocumentationModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized SBTH documentation data.</param>
    /// <returns>
    /// A <see cref="SbthDocumentationModel"/> object representing the deserialized documentation.
    /// </returns>
    public static SbthDocumentationModel GetSbthDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<SbthDocumentationModel>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a list of <see cref="SbthDocumentationModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized SBTH documentation data.</param>
    /// <returns>
    /// A list of <see cref="SbthDocumentationModel"/> objects representing the deserialized documentation.
    /// </returns>
    public static List<SbthDocumentationModel> GetAllSbthDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<SbthDocumentationModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves the most recently updated SBTH documentation record from the database.
    /// </summary>
    /// <returns>
    /// A <see cref="SbthDocumentationModel"/> object representing the latest documentation entry, or <c>null</c> if no records exist.
    /// </returns>
    public static SbthDocumentationModel GetSbthDocumentationDb()
    {
        var result = SbthDocumentationQueries.GetSbthDocumentation();
        return result.Rows.Select(row => new SbthDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepoName = row.Field<string>("RepoName"),
            Environment = row.Field<string>("Environment"),
            EndpointName = row.Field<string>("EndpointName"),
            CommandType = row.Field<string>("CommandType"),
            IsRunning = row.Field<bool>("IsRunning"),
            TestPath = row.Field<string>("TestPath"),
            IsArchived = row.Field<bool>("IsArchived"),
            LastUpdated = DateTime.SpecifyKind(row.Field<DateTime>("LastUpdated"), DateTimeKind.Local)
        }).OrderByDescending(x => x.LastUpdated).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves the most recently updated SBTH documentation record from the update query in the database.
    /// </summary>
    /// <returns>
    /// A <see cref="SbthDocumentationModel"/> object representing the latest updated documentation entry, or <c>null</c> if no records exist.
    /// </returns>
    public static SbthDocumentationModel GetSbthDocumentationUpdateDb()
    {
        var result = SbthDocumentationQueries.GetSbthDocumentationUpdate();
        return result.Rows.Select(row => new SbthDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepoName = row.Field<string>("RepoName"),
            Environment = row.Field<string>("Environment"),
            EndpointName = row.Field<string>("EndpointName"),
            CommandType = row.Field<string>("CommandType"),
            IsRunning = row.Field<bool>("IsRunning"),
            TestPath = row.Field<string>("TestPath"),
            IsArchived = row.Field<bool>("IsArchived"),
            LastUpdated = DateTime.SpecifyKind(row.Field<DateTime>("LastUpdated"), DateTimeKind.Local)
        }).OrderByDescending(x => x.LastUpdated).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all non-archived SBTH documentation records from the database, excluding entries from filtered repository names.
    /// </summary>
    /// <returns>
    /// A list of <see cref="SbthDocumentationModel"/> objects that are not archived and do not belong to filtered repositories.
    /// </returns>
    public static List<SbthDocumentationModel> GetAllSbthDocumentationDb()
    {
        List<string> filteredRepositoryNames =
        [
            "_",
            "PC-Automation",
            "PC-LaunchDarkly",
            "Microservice-Test",
            "Upmc.QA.Automation.Utilities",
            "Upmc.QA.Automation.DataAccess"
        ];
        var result = SbthDocumentationQueries.GetSbthDocumentation();
        return result.Rows.Select(row => new SbthDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepoName = row.Field<string>("RepoName"),
            Environment = row.Field<string>("Environment"),
            EndpointName = row.Field<string>("EndpointName"),
            CommandType = row.Field<string>("CommandType"),
            IsRunning = row.Field<bool>("IsRunning"),
            TestPath = row.Field<string>("TestPath"),
            IsArchived = row.Field<bool>("IsArchived"),
            LastUpdated = DateTime.SpecifyKind(row.Field<DateTime>("LastUpdated"), DateTimeKind.Local)
        }).Where(i => !filteredRepositoryNames.Any(e => i.RepoName.ToLower().Contains(e.ToLower()))).ToList();
    }
}