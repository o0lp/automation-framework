// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the member who maintains a feature flag.
/// </summary>
public class FeatureFlagMaintainer
{
    /// <summary>
    /// Gets or sets the maintainer's unique identifier.
    /// </summary>
    public string _id { get; set; }

    /// <summary>
    /// Gets or sets the maintainer's role.
    /// </summary>
    public string role { get; set; }

    /// <summary>
    /// Gets or sets the maintainer's email address.
    /// </summary>
    public string email { get; set; }

    /// <summary>
    /// Gets or sets the maintainer's first name.
    /// </summary>
    public string firstName { get; set; }

    /// <summary>
    /// Gets or sets the maintainer's last name.
    /// </summary>
    public string lastName { get; set; }

    /// <summary>
    /// Gets or sets the hypermedia links for the maintainer.
    /// </summary>
    public FeatureFlagLinks _links { get; set; }
}
