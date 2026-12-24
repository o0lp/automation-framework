using System.ComponentModel;

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Represents the available Azure DevOps organizations.
/// </summary>
public enum DevOpsOrganization
{
    /// <summary>
    /// The UPMC App Services organization.
    /// </summary>
    [Description("upmcappsvcs")]
    Upmcappsvcs,

    /// <summary>
    /// The IT Payer Applications organization.
    /// </summary>
    [Description("ITPayerApplications")]
    ITPayerApplications,

    /// <summary>
    /// The default organization value.
    /// </summary>
    Default
}