namespace Upmc.Automation.Selenium.Elements;

/// <summary>
/// Represents the header section of a data table, providing access to header cells and column headers.
/// </summary>
public class DataTableHeader(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase)
{
    /// <summary>
    /// Gets the header cell at the specified column index.
    /// </summary>
    /// <param name="columnIndex">The zero-based index of the column.</param>
    /// <returns>The <see cref="TableCell"/> at the specified column index.</returns>
    public TableCell HeaderCell(int columnIndex) => HeaderCellsExample.ElementAt(columnIndex);

    /// <summary>
    /// Gets the header cell for the specified column name.
    /// </summary>
    /// <param name="columnName">The name of the column.</param>
    /// <returns>The <see cref="TableCell"/> for the specified column name.</returns>
    public TableCell HeaderCell(string columnName)
    {
        var index = ColumnHeadersList.FindIndex(x => x.HasValue(columnName));
        return HeaderCellsExample.ElementAt(index);
    }

    /// <summary>
    /// Gets the list of column header names in the data table header.
    /// </summary>
    public List<string> ColumnHeadersList => [.. HeaderCellsExample
        .Select(e => GeneralExtensions.RegExGenerator(@"\*").Replace(e.Text.Replace("\r\n", " "), string.Empty).Trim())];

    private const string HeaderSelector = "tr > th:not(:empty)";
    private IEnumerable<TableCell> HeaderCellsExample => [.. GetWebControls<TableCell>(By.CssSelector(HeaderSelector), this)];
}
