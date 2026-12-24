namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

/// <summary>
/// Represents a UI Performance record containing heap size and environment details.
/// </summary>
public class UiPerformanceModel
{
    /// <summary>
    /// Gets or sets the unique key for the UI performance record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment name.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the URL associated with the performance record.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the used JavaScript heap size.
    /// </summary>
    public long UsedJSHeapSize { get; set; }

    /// <summary>
    /// Gets or sets the total JavaScript heap size.
    /// </summary>
    public long TotalJSHeapSize { get; set; }

    /// <summary>
    /// Gets or sets the JavaScript heap size limit.
    /// </summary>
    public long JsHeapSizeLimit { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the record was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the record was last updated.
    /// </summary>
    public DateTime UpdatedDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the performance record is archived.
    /// </summary>
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the secondary used JavaScript heap size value.
    /// </summary>
    public long UsedJSHeapSize2 { get; set; }

    /// <summary>
    /// Gets or sets the percentage of used JavaScript heap size.
    /// </summary>
    public double UsedJSHeapSizePercentage { get; set; }
}