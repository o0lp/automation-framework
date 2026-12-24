namespace Upmc.Automation.Domain.Base;

/// <summary>
/// Provides constant property names for test configuration and behavior in automation tests.
/// </summary>
public static class TestProperties
{
    /// <summary>
    /// Indicates whether authentication is required for the test.
    /// </summary>
    public const string AuthenticationRequired = "authenticationRequired";

    /// <summary>
    /// Specifies the zoom level to apply to the browser during the test.
    /// </summary>
    public const string ChangeZoomLevel = "changeZoomLevel";

    /// <summary>
    /// Indicates whether PDF files should be opened externally during the test.
    /// </summary>
    public const string OpenPdfExternally = "openPdfExternally";

    /// <summary>
    /// Indicates whether browser logs should be printed after the test.
    /// </summary>
    public const string PrintBrowserLogs = "printDriverLogs";

    /// <summary>
    /// Indicates whether screenshots should be taken during the test.
    /// </summary>
    public const string TakeScreenShots = "takeScreenShots";
}