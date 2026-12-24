namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

/// <summary>
/// Represents the details of a single policy configuration.
/// </summary>
public class PolicyConfigurationsValue
{
    /// <summary>
    /// Gets or sets a value indicating whether the policy is enabled.
    /// </summary>
    public bool isEnabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the policy is blocking.
    /// </summary>
    public bool isBlocking { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the policy is deleted.
    /// </summary>
    public bool isDeleted { get; set; }

    /// <summary>
    /// Gets or sets the settings for the policy configuration.
    /// </summary>
    public PolicyConfigurationsSettings settings { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the policy is enterprise managed.
    /// </summary>
    public bool isEnterpriseManaged { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the policy configuration.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Gets or sets the type information for the policy configuration.
    /// </summary>
    public PolicyConfigurationsType type { get; set; }
}