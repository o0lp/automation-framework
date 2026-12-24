using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;
/// <summary>
/// Specifies browser log types for automation logging.
/// </summary>
public enum BrowserLogTypes
{
    /// <summary>Browser log type.</summary>
    [Description("browser")] Browser,
    /// <summary>Client log type.</summary>
    [Description("client")] Client,
    /// <summary>Driver log type.</summary>
    [Description("driver")] Driver,
    /// <summary>Performance log type.</summary>
    [Description("performance")] Performance,
    /// <summary>Profiler log type.</summary>
    [Description("profiler")] Profiler,
    /// <summary>Server log type.</summary>
    [Description("server")] Server
}