using Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Library;

/// <summary>
/// Provides static methods for executing Agent Settings service tests and retrieving results.
/// </summary>
public static class AgentSettingsLibrary
{
    /// <summary>
    /// Executes the agent settings service test and retrieves the agent settings asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the agent settings data.
    /// </returns>
    public static async Task<ReportingResponse> GetAgentSettingsTest(bool suppressLogging = true)
    {
        return await new AgentSettingsService()
            .GetAgentSettings()
            .RunService(suppressLogging);
    }
}