using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.Library;

/// <summary>
/// Provides static methods for executing Teams service operations and retrieving results.
/// </summary>
public static class TeamsLibrary
{
    /// <summary>
    /// Executes the service operation to retrieve all teams asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the teams retrieval operation.
    /// </returns>
    public static async Task<ReportingResponse> GetTeams(bool suppressLogging = true)
    {
        return await new TeamsService()
            .GetTeams()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to delete a team by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key of the team to delete.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the delete operation.
    /// </returns>
    public static async Task<ReportingResponse> DeleteTeamByKey(int key, bool suppressLogging = true)
    {
        return await new TeamsService()
            .DeleteTeamByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to insert a new team asynchronously.
    /// </summary>
    /// <param name="data">The <see cref="TeamsInsert"/> object containing the team data to insert.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the insert operation.
    /// </returns>
    public static async Task<ReportingResponse> InsertTeam(TeamsInsert data, bool suppressLogging = true)
    {
        return await new TeamsService()
            .InsertTeam(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to update an existing team by a specific key asynchronously.
    /// </summary>
    /// <param name="data">The <see cref="TeamsUpdate"/> object containing the updated team data.</param>
    /// <param name="key">The unique identifier key of the team to update.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the update operation.
    /// </returns>
    public static async Task<ReportingResponse> UpdateTeam(TeamsUpdate data, int key, bool suppressLogging = true)
    {
        return await new TeamsService()
            .UpdateTeam(data, key)
            .RunService(suppressLogging);
    }
}