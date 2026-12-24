namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a repository for a build.
/// </summary>
public class BuildRepository
{
    /// <summary>
    /// Identifier of the repository.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Type of the repository.
    /// </summary>
    public string type { get; set; }

    /// <summary>
    /// Name of the repository.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// URL of the repository.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Indicates if the repository is cleaned.
    /// </summary>
    public object clean { get; set; }

    /// <summary>
    /// Indicates if submodules are checked out.
    /// </summary>
    public bool checkoutSubmodules { get; set; }
}