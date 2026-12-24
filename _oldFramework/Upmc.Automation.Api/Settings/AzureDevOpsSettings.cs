// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides configuration settings and utilities for Azure DevOps and database access.
/// </summary>
public class AzureDevOpsSettings
{
    /// <summary>
    /// Gets or sets the Azure DevOps organization name.
    /// </summary>
    public static string DEV_OPS_ORGANIZATION { get; set; }

    /// <summary>
    /// Gets or sets the Azure DevOps project name.
    /// </summary>
    public static string DEV_OPS_PROJECT { get; set; }

    /// <summary>
    /// Gets or sets the Azure DevOps personal access token.
    /// </summary>
    public static string DEV_OPS_PAT { get; set; }

    /// <summary>
    /// Gets or sets the Azure DevOps PAT for IT Payer Applications.
    /// </summary>
    public static string DEV_OPS_PAT_IT_PAYER_APPLICATIONS { get; set; }

    /// <summary>
    /// Gets or sets the Azure DevOps PAT for UPMC App Services.
    /// </summary>
    public static string DEV_OPS_PAT_UPMC_APP_SVCS { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AzureDevOpsSettings"/> class using a property dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public AzureDevOpsSettings(IDictionary<string, object> properties)
    {
        SetAzureDevOpsSettings(properties);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AzureDevOpsSettings"/> class using explicit parameters.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization name.</param>
    /// <param name="project">The Azure DevOps project name.</param>
    /// <param name="pat">The Azure DevOps personal access token.</param>
    /// <param name="patUpmcAppSvcs">The Azure DevOps PAT for UPMC App Services.</param>
    /// <param name="patItPayerApplications">The Azure DevOps PAT for IT Payer Applications.</param>
    public AzureDevOpsSettings(string organization, string project, string pat, string patUpmcAppSvcs, string patItPayerApplications)
    {
        SetAppSettings(organization, project, pat, patUpmcAppSvcs, patItPayerApplications);
    }

    /// <summary>
    /// Sets Azure DevOps settings from a property dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    internal static void SetAzureDevOpsSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(DEV_OPS_ORGANIZATION),
            nameof(DEV_OPS_PAT),
            nameof(DEV_OPS_PAT_IT_PAYER_APPLICATIONS),
            nameof(DEV_OPS_PAT_UPMC_APP_SVCS),
            nameof(DEV_OPS_PROJECT)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue?.ToString() : null;
            switch (attribute)
            {
                case nameof(DEV_OPS_ORGANIZATION):
                    DEV_OPS_ORGANIZATION = contextValue;
                    break;
                case nameof(DEV_OPS_PAT):
                    DEV_OPS_PAT = Encryption.TryDecrypt(contextValue);
                    break;
                case nameof(DEV_OPS_PAT_IT_PAYER_APPLICATIONS):
                    DEV_OPS_PAT_IT_PAYER_APPLICATIONS = Encryption.TryDecrypt(contextValue);
                    break;
                case nameof(DEV_OPS_PAT_UPMC_APP_SVCS):
                    DEV_OPS_PAT_UPMC_APP_SVCS = Encryption.TryDecrypt(contextValue);
                    break;
                case nameof(DEV_OPS_PROJECT):
                    DEV_OPS_PROJECT = contextValue;
                    break;
            }
        });
    }

    /// <summary>
    /// Sets Azure DevOps settings using explicit parameters.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization name.</param>
    /// <param name="project">The Azure DevOps project name.</param>
    /// <param name="pat">The Azure DevOps personal access token.</param>
    /// <param name="patUpmcAppSvcs">The Azure DevOps PAT for UPMC App Services.</param>
    /// <param name="patItPayerApplications">The Azure DevOps PAT for IT Payer Applications.</param>
    internal static void SetAppSettings(string organization, string project, string pat, string patUpmcAppSvcs, string patItPayerApplications)
    {
        // Assign DevOps organization and project settings.
        DEV_OPS_ORGANIZATION = organization;
        DEV_OPS_PROJECT = project;

        // Assign and decrypt PAT values.
        DEV_OPS_PAT = Encryption.TryDecrypt(pat);
        DEV_OPS_PAT_UPMC_APP_SVCS = Encryption.TryDecrypt(patUpmcAppSvcs);
        DEV_OPS_PAT_IT_PAYER_APPLICATIONS = Encryption.TryDecrypt(patItPayerApplications);
    }
}