namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

/// <summary>
/// Represents a snapshot of service documentation, including counts and collections of repositories and documentation records.
/// </summary>
public class ServiceDocumentationSnapshot
{
    /// <summary>
    /// Gets or sets the total count of service documentation records in the snapshot.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the count of service documentation records created or updated in the last 30 days.
    /// </summary>
    public int Count30Days { get; set; }

    /// <summary>
    /// Gets or sets the collection of repositories containing service documentation records.
    /// </summary>
    public IEnumerable<ServiceDocumentationRepository> Repositories { get; set; }

    /// <summary>
    /// Gets or sets the collection of the newest service documentation records in the snapshot.
    /// </summary>
    public IEnumerable<ServiceDocumentationModel> Newest { get; set; }

    /// <summary>
    /// Gets or sets the collection of the oldest service documentation records in the snapshot.
    /// </summary>
    public IEnumerable<ServiceDocumentationModel> Oldest { get; set; }
}