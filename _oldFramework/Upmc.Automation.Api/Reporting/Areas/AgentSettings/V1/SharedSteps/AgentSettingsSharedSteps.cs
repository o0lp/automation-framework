using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for handling Agent Settings data, including deserialization and database retrieval.
/// </summary>
public static class AgentSettingsSharedSteps
{
    /// <summary>
    /// Deserializes agent settings values from the specified service response.
    /// </summary>
    /// <param name="response">The service response containing serialized agent settings data.</param>
    /// <returns>A list of <see cref="AgentSettingsModel"/> objects representing the deserialized agent settings.</returns>
    public static List<AgentSettingsModel> GetAllAgentSettingsValuesFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<AgentSettingsModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves the first agent settings record from the database.
    /// </summary>
    /// <returns>
    /// An <see cref="AgentSettingsModel"/> object representing the first agent settings record, or null if no records exist.
    /// </returns>
    public static AgentSettingsModel GetAgentSettingsDb()
    {
        var result = AgentSettingsQueries.GetAgentSettings();
        return result.Rows.Select(row => new AgentSettingsModel
        {
            Key = row.Field<int>("Id"),
            DropLocation = row.Field<string>("DropLocation"),
            SettingsDeployLocation = row.Field<string>("SettingsDeployLocation"),
            MachineName = row.Field<string>("MachineName"),
            ScreenshotsSharedFolder = row.Field<string>("ScreenshotsSharedFolder"),
            TestUserEmail = row.Field<string>("TestUserEmail")
        }).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all agent settings records from the database.
    /// </summary>
    /// <returns>
    /// A list of <see cref="AgentSettingsModel"/> objects representing all agent settings records in the database.
    /// </returns>
    public static List<AgentSettingsModel> GetAllAgentSettingsDb()
    {
        var result = AgentSettingsQueries.GetAgentSettings();
        return result.Rows.Select(row => new AgentSettingsModel
        {
            Key = row.Field<int>("Id"),
            DropLocation = row.Field<string>("DropLocation"),
            SettingsDeployLocation = row.Field<string>("SettingsDeployLocation"),
            MachineName = row.Field<string>("MachineName"),
            ScreenshotsSharedFolder = row.Field<string>("ScreenshotsSharedFolder"),
            TestUserEmail = row.Field<string>("TestUserEmail")
        }).ToList();
    }
}