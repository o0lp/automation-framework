using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.Teams.V1.Service;

/// <summary>
/// Provides service methods for Testing Page operations in version 1.
/// </summary>
public class TeamsService
{
    /// <summary>
    /// Creates a <see cref="ServiceRequest"/> for retrieving all teams via the Teams API.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured to call the <c>/api/v1/teams</c> endpoint using HTTP GET.
    /// </returns>
    public ServiceRequest GetTeams()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/teams",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a <see cref="ServiceRequest"/> for deleting a team by its key via the Teams API.
    /// </summary>
    /// <param name="key">The unique key of the team to delete.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured to call the <c>/api/v1/teams/{key}</c> endpoint using HTTP DELETE.
    /// </returns>
    public ServiceRequest DeleteTeamByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/teams/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Creates a <see cref="ServiceRequest"/> for inserting a new team via the Teams API.
    /// </summary>
    /// <param name="data">The <see cref="TeamsInsert"/> object containing the team data to insert.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured to call the <c>/api/v1/teams</c> endpoint using HTTP POST.
    /// </returns>
    public ServiceRequest InsertTeam(TeamsInsert data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/teams",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a <see cref="ServiceRequest"/> for updating an existing team via the Teams API.
    /// </summary>
    /// <param name="data">The <see cref="TeamsUpdate"/> object containing the updated team data.</param>
    /// <param name="key">The unique key of the team to update.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured to call the <c>/api/v1/teams/{key}</c> endpoint using HTTP PUT.
    /// </returns>
    public ServiceRequest UpdateTeam(TeamsUpdate data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/teams/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }
}