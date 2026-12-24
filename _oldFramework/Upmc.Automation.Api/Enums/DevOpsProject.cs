using System.ComponentModel;

namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Represents the available Azure DevOps projects.
/// </summary>
public enum DevOpsProject
{
    /// <summary>
    /// The Apollo project.
    /// </summary>
    [Description("Apollo")]
    Apollo,

    /// <summary>
    /// The HealthPlaNET-UI project.
    /// </summary>
    [Description("HealthPlaNET-UI")]
    HealthPlaNETUI,

    /// <summary>
    /// The IT Payer Applications project.
    /// </summary>
    [Description("IT Payer Applications")]
    ITPayerApplications,

    /// <summary>
    /// The default project value.
    /// </summary>
    Default
}