namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Model used for comparing users by selected properties.
/// </summary>
public class UsersCompareModel
{
    /// <summary>
    /// Gets or sets the domain of the user.
    /// </summary>
    public string domain { get; set; }

    /// <summary>
    /// Gets or sets the origin of the user.
    /// </summary>
    public string origin { get; set; }

    /// <summary>
    /// Gets or sets the kind of subject (e.g., User).
    /// </summary>
    public string subjectKind { get; set; }

    /// <summary>
    /// Gets or sets the display name of the user.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the directory alias of the user.
    /// </summary>
    public string directoryAlias { get; set; }

    /// <summary>
    /// Gets or sets the principal name of the user.
    /// </summary>
    public string principalName { get; set; }
}