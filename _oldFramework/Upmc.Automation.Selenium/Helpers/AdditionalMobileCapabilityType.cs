namespace Upmc.Automation.Selenium.Helpers;

/// <summary>
/// Represents additional mobile capability types that can be used to configure mobile automation sessions.
/// </summary>
/// <remarks>
/// This class provides predefined constants for additional mobile capabilities, such as enabling CORS, 
/// setting command timeouts, and specifying whether to reset the app state during automation.
/// </remarks>
public sealed class AdditionalMobileCapabilityType
{

    /// <summary>
    /// Allows Cross-Origin Resource Sharing (CORS) for the mobile automation session.
    /// </summary>
    public static readonly string AllowCors = "allow-cors";

    /// <summary>
    /// Specifies the timeout for new commands in the mobile automation session.
    /// </summary>
    public static readonly string NewCommandTimeout = "newCommandTimeout";

    /// <summary>
    /// Specifies whether to reset the app state during the mobile automation session.
    /// </summary>
    public static readonly string NoReset = "noReset";
}