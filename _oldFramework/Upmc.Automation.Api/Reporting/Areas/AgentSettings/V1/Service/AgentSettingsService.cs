namespace Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Service;

/// <summary>
/// Provides service methods for interacting with Agent Settings API endpoints.
/// </summary>
public class AgentSettingsService
{
    /// <summary>
    /// Creates a service request configuration for retrieving agent settings from the API.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for the agent settings API.
    /// </returns>
    public ServiceRequest GetAgentSettings()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/agentSettings",
            Method = Method.Get
        };
    }
}