namespace Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Models;

/// <summary>
/// Represents the data required to insert a new testing page record.
/// </summary>
public class TestingPageInsert
{
    /// <summary>
    /// Gets or sets the text content for the testing page to insert.
    /// </summary>
    public string Text { get; set; }
}