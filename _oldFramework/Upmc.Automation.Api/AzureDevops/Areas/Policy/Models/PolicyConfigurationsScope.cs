namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

/// <summary>
/// Represents the scope for a policy configuration.
/// </summary>
public class PolicyConfigurationsScope
{
    /// <summary>
    /// Gets or sets the repository ID to which the policy applies.
    /// </summary>
    public string repositoryId { get; set; }

    /// <summary>
    /// Gets or sets the reference name (branch or tag) to which the policy applies.
    /// </summary>
    public string refName { get; set; }

    /// <summary>
    /// Gets or sets the kind of match for the scope.
    /// </summary>
    public string matchKind { get; set; }
}