using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported run settings attributes for automation configuration.
/// </summary>
public enum RunSettingsAttributes
{
    /// <summary>Application path attribute.</summary>
    [Description("appPath")] AppPath,
    /// <summary>AVD name attribute.</summary>
    [Description("avdName")] AvdName,
    /// <summary>Browser type attribute.</summary>
    [Description("browserType")] BrowserType,
    /// <summary>Capture screenshots attribute.</summary>
    [Description("captureScreenShots")] CaptureScreenShots,
    /// <summary>Clear cache attribute.</summary>
    [Description("clearCache")] ClearCache,
    /// <summary>Device name attribute.</summary>
    [Description("deviceName")] DeviceName,
    /// <summary>Device platform attribute.</summary>
    [Description("devicePlatform")] DevicePlatform,
    /// <summary>Download directory attribute.</summary>
    [Description("downloadDirectory")] DownloadDirectory,
    /// <summary>Emulator name attribute.</summary>
    [Description("emulatorName")] EmulatorName,
    /// <summary>Environment attribute.</summary>
    [Description("environment")] Environment,
    /// <summary>Full screen attribute.</summary>
    [Description("fullScreen")] FullScreen,
    /// <summary>Headless attribute.</summary>
    [Description("headless")] Headless,
    /// <summary>Implicit timeout attribute.</summary>
    [Description("implicitTimeout")] ImplicitTimeout,
    /// <summary>Incognito or InPrivate attribute.</summary>
    [Description("incognitoOrInPrivate")] IncognitoOrInPrivate,
    /// <summary>Maximize attribute.</summary>
    [Description("maximize")] Maximize,
    /// <summary>Open PDF externally attribute.</summary>
    [Description("openPdfExternally")] OpenPdfExternally,
    /// <summary>Page load strategy attribute.</summary>
    [Description("pageLoadStrategy")] PageLoadingStrategy,
    /// <summary>Package attribute.</summary>
    [Description("package")] Package,
    /// <summary>Page load timeout attribute.</summary>
    [Description("pageLoadTimeout")] PageLoadTimeout,
    /// <summary>Platform version attribute.</summary>
    [Description("platformVersion")] PlatformVersion,
    /// <summary>Runtime environment attribute.</summary>
    [Description("runTimeEnvironment")] RunTimeEnvironment,
    /// <summary>Scale factor attribute.</summary>
    [Description("scaleFactor")] ScaleFactor,
    /// <summary>Screenshot format file extension attribute.</summary>
    [Description("screenShotFormatFileExtension")] ScreenShotFormatFileExtension,
    /// <summary>Tag attribute.</summary>
    [Description("tag")] Tag,
    /// <summary>Use ITakeScreenShots attribute.</summary>
    [Description("useITakeScreenShots")] UseITakeScreenShots,
    /// <summary>Use reporting engine attribute.</summary>
    [Description("useReportingEngine")] UseReportingEngine
}