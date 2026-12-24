namespace Upmc.Automation.Selenium.WebControls.Standard.Table;

/// <summary>
/// table column web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
/// <param name="ordinalHeaderRowContainingColumnNames"></param>
/// <param name="columnName"></param>
public class TableColumn(IWebElement element, SeleniumBase autoBase, int ordinalHeaderRowContainingColumnNames, string columnName) : ElementBase(element, autoBase)
{
    /// <summary>
    /// index of the table column
    /// </summary>
    public int Index
    {
        get
        {
            var selector = $"tr:nth-of-type({ordinalHeaderRowContainingColumnNames}) th:not([style*='display: none;'])";
            var columnElements = GetWebControls<TableColumn>(By.CssSelector(selector), this)
                .ToList()
                .Select(element => element.ColumnName);

            return columnElements.ToList().IndexOf(ColumnName);
        }
    }

    private string ColumnName { get; } = columnName;
}