namespace Upmc.Automation.Selenium.Elements;

/// <summary>
/// Represents the body section of a data table, providing access to its rows and row count.
/// </summary>
public class DataTableBody(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase)
{
    /// <summary>
    /// Gets the number of rows in the data table body.
    /// </summary>
    public int DataTableRowCount => DataTableRows.ToList().Count;

    /// <summary>
    /// Gets the collection of table rows in the data table body.
    /// </summary>
    public IEnumerable<TableRow> DataTableRows => GetWebControls<TableRow>(By.CssSelector(RowSelector), this);

    private static string RowSelector => "tr";
}
