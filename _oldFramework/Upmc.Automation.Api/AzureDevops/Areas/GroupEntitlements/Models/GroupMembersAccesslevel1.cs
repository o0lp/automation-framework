namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents access level information for a group member item.
/// </summary>
public class GroupMembersAccesslevel1
{
    /// <summary>
    /// Gets or sets the licensing source.
    /// </summary>
    public string licensingSource { get; set; }

    /// <summary>
    /// Gets or sets the account license type.
    /// </summary>
    public string accountLicenseType { get; set; }

    /// <summary>
    /// Gets or sets the MSDN license type.
    /// </summary>
    public string msdnLicenseType { get; set; }

    /// <summary>
    /// Gets or sets the GitHub license type.
    /// </summary>
    public string gitHubLicenseType { get; set; }

    /// <summary>
    /// Gets or sets the license display name.
    /// </summary>
    public string licenseDisplayName { get; set; }

    /// <summary>
    /// Gets or sets the status of the access level.
    /// </summary>
    public string status { get; set; }

    /// <summary>
    /// Gets or sets the status message for the access level.
    /// </summary>
    public string statusMessage { get; set; }

    /// <summary>
    /// Gets or sets the assignment source for the access level.
    /// </summary>
    public string assignmentSource { get; set; }
}