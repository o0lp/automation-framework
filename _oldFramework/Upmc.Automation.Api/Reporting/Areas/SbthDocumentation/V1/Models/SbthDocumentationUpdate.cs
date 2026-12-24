using System.ComponentModel;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;

/// <summary>
/// Represents the model for updating an existing SBTH documentation record.
/// </summary>
public class SbthDocumentationUpdate
{
    /// <summary>
    /// Gets or sets the endpoint name for the documentation.
    /// </summary>
    [DefaultValue("EndpointNameFromSql2")]
    public string EndpointName { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the documentation.
    /// </summary>
    [DefaultValue("PC-Automation")]
    public string RepoName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the documentation (e.g., production, staging).
    /// </summary>
    [DefaultValue("EnvironmentFromSql")]
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the command type for the documentation.
    /// </summary>
    [DefaultValue("CommandTypeFromSql")]
    public string CommandType { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the documentation is currently running.
    /// </summary>
    [DefaultValue(false)]
    public bool IsRunning { get; set; }

    /// <summary>
    /// Gets or sets the test path associated with the documentation (optional).
    /// </summary>
    [DefaultValue("tests/EndpointNameFromSql")]
    public string TestPath { get; set; }
}