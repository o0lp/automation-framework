using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported platforms for automation.
/// </summary>
// applicable platform values android = 0, apple/iOS = 1, windows = 2
public enum Platforms
{
    /// <summary>
    /// Android platform.
    /// </summary>
    [Description("Android")] Android = 0,

    /// <summary>
    /// iOS platform.
    /// </summary>
    [Description("iOS")] Apple = 1,

    /// <summary>
    /// Windows platform.
    /// </summary>
    [Description("Windows")] Windows = 2
}