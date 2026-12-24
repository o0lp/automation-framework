namespace Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Models;

/// <summary>
/// Represents configuration settings for an agent, including deployment and user information.
/// </summary>
public class AgentSettingsModel
{
    /// <summary>
    /// Gets or sets the unique identifier for the agent settings record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the file drop location used by the agent for deployments or data exchange.
    /// </summary>
    public string DropLocation { get; set; }

    /// <summary>
    /// Gets or sets the directory path where agent settings are deployed.
    /// </summary>
    public string SettingsDeployLocation { get; set; }

    /// <summary>
    /// Gets or sets the name of the machine associated with the agent.
    /// </summary>
    public string MachineName { get; set; }

    /// <summary>
    /// Gets or sets the shared folder path where screenshots are stored.
    /// </summary>
    public string ScreenshotsSharedFolder { get; set; }

    /// <summary>
    /// Gets or sets the email address of the test user associated with the agent.
    /// </summary>
    public string TestUserEmail { get; set; }
}