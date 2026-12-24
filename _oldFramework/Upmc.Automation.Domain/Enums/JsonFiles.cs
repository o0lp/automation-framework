using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported JSON configuration files.
/// </summary>
public enum JsonFiles
{
    /// <summary>Represents the appSettings.json configuration file.</summary>
    [Description("appSettings.json")] AppSettings,
}