namespace Upmc.Automation.Api.AzureDevops;

/// <summary>
/// Represents information about an environment server, including its name and associated tags.
/// </summary>
public class EnvironmentServerInformation
{
    /// <summary>
    /// Gets or sets the name of the server.
    /// </summary>
    public string Server { get; set; }

    /// <summary>
    /// Gets or sets the tags associated with the server.
    /// </summary>
    public string[] tags { get; set; }
}