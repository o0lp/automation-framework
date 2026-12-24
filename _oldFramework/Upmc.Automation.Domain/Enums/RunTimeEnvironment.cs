using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported runtime environments for automation.
/// </summary>
public enum RunTimeEnvironment
{
    /// <summary>
    /// Development environment
    /// </summary>
    [Description("dev")] Development,

    /// <summary>
    /// Production environment
    /// </summary>
    [Description("prd")] Production,

    /// <summary>
    /// Staging environment
    /// </summary>
    [Description("stg")] Staging,

    /// <summary>
    /// Test environment
    /// </summary>
    [Description("tst")] Test
}