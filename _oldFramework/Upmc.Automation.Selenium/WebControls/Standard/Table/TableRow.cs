namespace Upmc.Automation.Selenium.WebControls.Standard.Table;

/// <summary>
/// table row web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class TableRow(
    IWebElement element,
    SeleniumBase autoBase) : ElementBase(element, autoBase)
{
    /// <summary>
    /// cell by column name
    /// </summary>
    /// <param name="columnName"></param>
    /// <param name="ordinalHeaderRowContainingColumnNames"></param>
    /// <returns></returns>
    public TableCell Cell(string columnName, int ordinalHeaderRowContainingColumnNames = 1)
    {
        var index = GetColumnIndex(columnName, ordinalHeaderRowContainingColumnNames);
        return Cell(index);
    }

    /// <summary>
    /// cell by column index
    /// </summary>
    /// <param name="columnIndex"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public TableCell Cell(int columnIndex)
    {
        const string cssSelector = "td:not([style*='display: none;'])";
        var tableCell = GetWebControls<TableCell>(By.CssSelector(cssSelector), this).ElementAtOrDefault(columnIndex);

        return tableCell ?? throw new NoSuchElementException("No cells were found in the table");
    }

    /// <summary>
    /// move to row
    /// </summary>
    /// <returns></returns>
    public TableRow MoveToRow()
    {
        MoveToElement();
        return this;
    }

    /// <summary>
    /// get row text
    /// </summary>
    /// <returns></returns>
    public string[] GetRowText()
    {
        var innerText = WrappedElement.GetDomAttribute("innerText");
        var indexOf = innerText?.IndexOf("\t", StringComparison.OrdinalIgnoreCase);
        var rowText = indexOf.Equals(0)
            ? new Regex(Regex.Escape("\t")).Replace(innerText, "", 1)
            : innerText;
        return rowText.Split(["\t"], StringSplitOptions.None);
    }

    private int GetColumnIndex(string name, int ordinalHeaderRowContainingColumnNames)
    {
        var headerElement = MappedElement.GetWebElement(SeleniumBaseInstance, By.XPath("//ancestor::div/table/thead"));
        var index = new TableColumn(headerElement, SeleniumBaseInstance, ordinalHeaderRowContainingColumnNames, name).Index;
        return index;
    }
}