namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides methods to set shared, Azure DevOps, reporting, and authorization settings for the application.
/// </summary>
public class ApiSettings
{
    /// <summary>
    /// Sets shared settings including Azure DevOps, reporting, and authorization settings.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    /// <param name="username">The username for authorization (optional).</param>
    /// <param name="password">The password for authorization (optional).</param>
    /// <param name="settings">Specifies which settings to apply (default is all settings).</param>
    public static void SetSharedSettings(IDictionary<string, object> properties, string username = "", string password = "", ApiSettingsToApply settings = ApiSettingsToApply.All)
    {
        if (settings.HasFlag(ApiSettingsToApply.AzureDevOps))
        {
            SetAzureDevOpsSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.Reporting))
        {
            SetReportingSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.LaunchDarkly))
        {
            SetLaunchDarklySettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.Authentication))
        {
            SetAuthenticationSettings(properties, username, password);
        }

        if (settings.HasFlag(ApiSettingsToApply.SalesForce))
        {
            SetSalesForceSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.TestUserFinder))
        {
            SetTestUserFinderSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.AdminPortal))
        {
            SetAdminPortalSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.Membersite))
        {
            SetMembersiteSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.AbsenceMonitor))
        {
            SetAbsenceMonitorSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.ConsumerPortal))
        {
            SetConsumerPortalSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.EmployerPlace))
        {
            SetEmployerPlaceSettings(properties);
        }

        if (settings.HasFlag(ApiSettingsToApply.EmployerPlaceMuw))
        {
            SetEmployerPlaceMuwSettings(properties);
        }
    }

    /// <summary>
    /// Sets Azure DevOps settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetAzureDevOpsSettings(IDictionary<string, object> properties)
    {
        _ = new AzureDevOpsSettings(properties);
    }

    /// <summary>
    /// Sets reporting settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetReportingSettings(IDictionary<string, object> properties)
    {
        _ = new ReportingSettings(properties);
    }

    /// <summary>
    /// Sets launch darkly settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetLaunchDarklySettings(IDictionary<string, object> properties)
    {
        _ = new LaunchDarklySettings(properties);
    }

    /// <summary>
    /// Sets authorization settings using the provided properties, username, and password.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    /// <param name="username">The username for authorization.</param>
    /// <param name="password">The password for authorization.</param>
    public static void SetAuthenticationSettings(IDictionary<string, object> properties, string username, string password)
    {
        _ = new AuthenticationSettings(properties, username, password);
    }

    /// <summary>
    /// Sets Admin Portal OAuth B2C settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetAdminPortalSettings(IDictionary<string, object> properties)
    {
        _ = new AdminPortalSettings(properties);
    }

    /// <summary>
    /// Sets UPMC MemberSite OAuth B2C settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetMembersiteSettings(IDictionary<string, object> properties)
    {
        _ = new MembersiteSettings(properties);
    }

    /// <summary>
    /// Sets WP Absence Monitor OAuth B2C settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetAbsenceMonitorSettings(IDictionary<string, object> properties)
    {
        _ = new AbsenceMonitorSettings(properties);
    }

    /// <summary>
    /// Sets WP Consumer Portal OAuth B2C settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetConsumerPortalSettings(IDictionary<string, object> properties)
    {
        _ = new ConsumerPortalSettings(properties);
    }

    /// <summary>
    /// Sets Employer Place OAuth B2C settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetEmployerPlaceSettings(IDictionary<string, object> properties)
    {
        _ = new EmployerPlaceSettings(properties);
    }

    /// <summary>
    /// Sets Employer Place MUW OAuth B2C settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetEmployerPlaceMuwSettings(IDictionary<string, object> properties)
    {
        _ = new EmployerPlaceMuwSettings(properties);
    }

    /// <summary>
    /// Sets SalesForce settings using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public static void SetSalesForceSettings(IDictionary<string, object> properties)
    {
        _ = new SalesForceSettings(properties);
    }

    /// <summary>
    /// Sets Test User Finder settings using the provided properties.
    /// </summary>
    /// <param name="properties"></param>
    public static void SetTestUserFinderSettings(IDictionary<string, object> properties)
    {
        _ = new TestUserFinderSettings(properties);
    }
}