using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for handling Teams data, including deserialization from service responses and database retrieval.
/// </summary>
public static class TeamsSharedSteps
{

    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a list of <see cref="TeamsModel"/> objects.
    /// </summary>
    /// <param name="response">The service response containing serialized teams data.</param>
    /// <returns>
    /// A list of <see cref="TeamsModel"/> objects representing the deserialized teams.
    /// </returns>
    public static List<TeamsModel> GetTeams(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<TeamsModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves all team records from the database.
    /// </summary>
    /// <returns>
    /// A list of <see cref="TeamsModel"/> objects representing the teams retrieved from the database.
    /// </returns>
    public static List<TeamsModel> GetTeamsDb()
    {
        var result = TeamsQueries.GetTeams();
        return result.Rows.Select(row => new TeamsModel
        {
            Key = row.Field<int>("Id"),
            TeamName = row.Field<string>("TeamName"),
            Email = row.Field<string>("Email"),
            IsArchived = row.Field<bool>("IsArchived"),
        }).ToList();
    }
}