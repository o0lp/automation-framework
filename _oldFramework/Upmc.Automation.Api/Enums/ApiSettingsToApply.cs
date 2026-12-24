namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Specifies which settings to apply during shared settings configuration.
/// </summary>
/// <remarks>
/// This is a [Flags] enum that uses powers of 2 for each value (1, 2, 4, 8, 16, 32, etc.).
/// This allows multiple settings to be combined using bitwise OR operations without conflict.
/// 
/// <para><strong>How to add a new setting:</strong></para>
/// <list type="number">
/// <item>Add a new enum value using the next power of 2 (e.g., if last value is 16, use 32)</item>
/// <item>Update the <see cref="All"/> flag to include the new value using the bitwise OR operator (|)</item>
/// </list>
/// 
/// <para><strong>Why powers of 2?</strong></para>
/// <para>
/// Each value represents a unique bit position in binary, allowing multiple flags to be set simultaneously:
/// <code>
/// var settings = ApiSettingsToApply.Authentication | ApiSettingsToApply.SalesForce;  // Combine flags
/// if (settings.HasFlag(ApiSettingsToApply.SalesForce)) { ... }  // Check individual flag
/// </code>
/// </para>
/// 
/// <para><strong>Example:</strong> To add a new "Database" setting:</para>
/// <code>
/// Database = 32,  // Next power of 2 after 16
/// All = AzureDevOps | Reporting | LaunchDarkly | Authentication | SalesForce | Database
/// </code>
/// </remarks>
[Flags]
public enum ApiSettingsToApply
{
    /// <summary>
    /// No settings will be applied.
    /// </summary>
    None = 0,

    /// <summary>
    /// Apply Azure DevOps settings.
    /// </summary>
    AzureDevOps = 1,

    /// <summary>
    /// Apply reporting settings.
    /// </summary>
    Reporting = 2,

    /// <summary>
    /// Apply LaunchDarkly settings.
    /// </summary>
    LaunchDarkly = 4,

    /// <summary>
    /// Apply authentication settings.
    /// </summary>
    Authentication = 8,

    /// <summary>
    /// Apply SalesForce settings.
    /// </summary>
    SalesForce = 16,

    /// <summary>
    /// Apply Test User Finder settings.
    /// </summary>
    TestUserFinder = 32,

    /// <summary>
    /// Apply Admin Portal settings.
    /// </summary>
    AdminPortal = 64,

    /// <summary>
    /// Apply UPMC MemberSite settings.
    /// </summary>
    Membersite = 128,

    /// <summary>
    /// Apply WP Absence Monitor settings.
    /// </summary>
    AbsenceMonitor = 256,

    /// <summary>
    /// Apply WP Consumer Portal settings.
    /// </summary>
    ConsumerPortal = 512,

    /// <summary>
    /// Apply Employer Place settings.
    /// </summary>
    EmployerPlace = 1024,

    /// <summary>
    /// Apply Employer Place MUW settings.
    /// </summary>
    EmployerPlaceMuw = 2048,

    /// <summary>
    /// Apply all settings.
    /// </summary>
    All = AzureDevOps | Reporting | LaunchDarkly | Authentication | SalesForce | TestUserFinder | AdminPortal | Membersite | AbsenceMonitor | ConsumerPortal | EmployerPlace | EmployerPlaceMuw
}