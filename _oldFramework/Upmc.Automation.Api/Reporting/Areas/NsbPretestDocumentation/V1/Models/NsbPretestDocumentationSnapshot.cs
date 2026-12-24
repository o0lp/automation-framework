namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;

/// <summary>
/// Represents a snapshot of NSB Pretest Documentation, including counts and collections of repositories and documentation records.
/// </summary>
public class NsbPretestDocumentationSnapshot
{
    /// <summary>
    /// Gets or sets the total count of NSB Pretest Documentation records in the snapshot.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the count of NSB Pretest Documentation records created or updated in the last 30 days.
    /// </summary>
    public int Count30Days { get; set; }

    /// <summary>
    /// Gets or sets the collection of repositories containing NSB Pretest Documentation records.
    /// </summary>
    public IEnumerable<NsbPretestDocumentationRepository> Repositories { get; set; }

    /// <summary>
    /// Gets or sets the collection of the newest NSB Pretest Documentation records in the snapshot.
    /// </summary>
    public IEnumerable<NsbPretestDocumentationModel> Newest { get; set; }

    /// <summary>
    /// Gets or sets the collection of the oldest NSB Pretest Documentation records in the snapshot.
    /// </summary>
    public IEnumerable<NsbPretestDocumentationModel> Oldest { get; set; }
}