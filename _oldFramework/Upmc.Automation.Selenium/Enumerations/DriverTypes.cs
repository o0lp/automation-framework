using System.ComponentModel;

namespace Upmc.Automation.Selenium.Enumerations;

/// <summary>
/// Specifies supported driver types for automation.
/// </summary>
public enum DriverTypes
{
    /// <summary>Android driver type.</summary>
    [Description("android")] Android = 8,
    /// <summary>Apple driver type.</summary>
    [Description("apple")] Apple = 9,
    /// <summary>Chrome driver type.</summary>
    [Description("chrome")] Chrome = 2,
    /// <summary>Edge driver type.</summary>
    [Description("edge")] Edge = 3,
    /// <summary>Firefox driver type.</summary>
    [Description("firefox")] Firefox = 4,
    /// <summary>No driver type.</summary>
    [Description("none")] None = 7,
    /// <summary>Safari driver type.</summary>
    [Description("safari")] Safari = 6,
    /// <summary>Chromium driver type.</summary>
    [Description("chromium")] Chromium = 10
}