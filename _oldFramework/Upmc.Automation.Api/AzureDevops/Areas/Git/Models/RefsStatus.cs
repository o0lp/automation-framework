namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the status of a Git reference.
/// </summary>
public class RefsStatus
{
    /// <summary>
    /// Gets or sets the unique identifier of the status.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the state of the status (e.g., succeeded, failed).
    /// </summary>
    public string state { get; set; }

    /// <summary>
    /// Gets or sets the description of the status.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the context of the status.
    /// </summary>
    public RefsContext context { get; set; }

    /// <summary>
    /// Gets or sets the creation date of the status.
    /// </summary>
    public DateTime creationDate { get; set; }

    /// <summary>
    /// Gets or sets the user who created the status.
    /// </summary>
    public RefsCreatedby createdBy { get; set; }

    /// <summary>
    /// Gets or sets the target URL associated with the status.
    /// </summary>
    public string targetUrl { get; set; }
}