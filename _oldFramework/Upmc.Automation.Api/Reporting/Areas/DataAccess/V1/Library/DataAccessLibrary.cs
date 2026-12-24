using Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Library;

/// <summary>
/// Provides static methods for executing Data Access service tests and retrieving results.
/// </summary>
public static class DataAccessLibrary
{
    /// <summary>
    /// Executes the service test to retrieve data access information asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the data access information.
    /// </returns>
    public static async Task<ReportingResponse> GetDataAccess(bool suppressLogging = true)
    {
        // Calls the API runner to execute the DataAccessService and retrieve data access information
        return await new DataAccessService()
            .GetDataAccess()
            .RunService(suppressLogging);
    }
}