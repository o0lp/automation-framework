using System.Data;
using System.Globalization;
using ExpectedConditions = Upmc.Automation.Selenium.Extensions.ExpectedConditions;

namespace Upmc.Automation.Selenium.Elements;

/// <summary>
/// Represents a data table grid element, providing access to its headers, rows, and sorting functionality.
/// </summary>
public class DataTableGrid(IWebElement element, SeleniumBase seleniumBase) : Table(element, seleniumBase)
{
    /// <summary>
    /// Gets the data from the table grid as a <see cref="DataTable"/>.
    /// </summary>
    /// <returns>A <see cref="DataTable"/> containing the grid data.</returns>
    public DataTable GetDataTableGridData()
    {
        var columnHeaders = ColumnHeaders;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(RowSelectorBy));
        var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };

        columnHeaders.ForEach(h => dataTable.Columns.Add(h));
        SeleniumBaseInstance.WaitFor(() => condition, ApplicationTimeouts.SuperShort, ApplicationTimeouts.SuperFast);

        foreach (var tr in TableRows)
        {
            var dataRow = dataTable.NewRow();
            var innerText = tr.InnerText;
            var textData = (innerText.Contains("\r\n")
                ? innerText.EnumerateDelimitedText()
                : innerText.EnumerateGridRowText(StringSplitOptions.None)).ToList();

            foreach (var (columnHeader, j) in columnHeaders.WithIndex())
            {
                dataRow[columnHeader] = GeneralExtensions.RegExGenerator(@"\s+").Replace(textData.ElementAt(j).Trim(), " ").Trim();
            }

            dataTable.Rows.Add(dataRow);
        }
        return dataTable;
    }

    /// <summary>
    /// Gets the collection of header cells in the data table grid.
    /// </summary>
    public IEnumerable<NgCell> HeaderCells => GetWebControls<NgCell>(HeadersSelectorBy, this);

    /// <summary>
    /// Sorts the table by the specified column name.
    /// </summary>
    /// <param name="columnName">The name of the column to sort by.</param>
    public void SortByColumn(string columnName)
    {
        var cell = TableHeader.HeaderCell(columnName);
        var initial = cell.ClassAttribute;
        var condition = new Func<IWebDriver, bool>(_ => !GetWebControl<DataTableHeader>(TheadBy, this).HeaderCell(columnName).ClassAttribute.Equals(initial));

        cell.JScriptClick();
        cell.WaitForAnimation();
        SeleniumBaseInstance.WaitFor(condition, ShortTimeoutMs, SuperFastTimeoutMs);
    }

    /// <summary>
    /// Gets the table header element.
    /// </summary>
    public DataTableHeader TableHeader => GetWebControl<DataTableHeader>(TheadBy, this);

    /// <summary>
    /// Gets the table body element.
    /// </summary>
    public DataTableBody TableBody => GetWebControlWhenVisible<DataTableBody>(TableBodyBy, this);

    /// <summary>
    /// Gets the collection of table rows in the data table body.
    /// </summary>
    public IEnumerable<TableRow> TableRows => TableBody.DataTableRows;

    private static By HeadersSelectorBy => By.CssSelector("thead > tr > th");
    private static By RowSelectorBy => By.CssSelector("tbody > tr:not([hidden])");
    private static By TableBodyBy => By.CssSelector("tbody");
    private static By TheadBy => By.CssSelector("thead");
}
