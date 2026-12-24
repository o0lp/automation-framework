namespace Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Models;

/// <summary>
/// Represents a testing page, including text, date, and archival status.
/// </summary>
public class TestingPageModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the testing page record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the text content of the testing page.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Gets or sets the date and time associated with the testing page.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the testing page record is archived.
    /// </summary>
    public bool IsArchived { get; set; }
}