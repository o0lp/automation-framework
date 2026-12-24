using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported mobile OS versions for automation.
/// </summary>
public enum MobileOsVersions
{
    /// <summary>Android 10 version.</summary>
    [Description("10")] Android_10,
    /// <summary>Android 11 version.</summary>
    [Description("11")] Android_11,
    /// <summary>iOS 11 version.</summary>
    [Description("11")] Ios_11,
    /// <summary>iOS 12 version.</summary>
    [Description("12")] Ios_12,
    /// <summary>iOS 13 version.</summary>
    [Description("13")] Ios_13,
    /// <summary>iOS 14 version.</summary>
    [Description("14")] Ios_14
}