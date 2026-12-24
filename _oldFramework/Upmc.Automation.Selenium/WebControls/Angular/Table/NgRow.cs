namespace Upmc.Automation.Selenium.WebControls.Angular.Table;

/// <summary>
/// ng row web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class NgRow(IWebElement element, SeleniumBase autoBase) : NgElementBase(element, autoBase)
{
    /// <summary>
    /// ng cell at column index
    /// </summary>
    /// <param name="columnIndex"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public NgCell Cell(int columnIndex)
    {
        if (!NgCells.Any())
        {
            throw new Exception("No table data was found in the current row");
        }

        return NgCells.ElementAt(columnIndex);
    }

    /// <summary>
    /// ng cell at column name
    /// </summary>
    /// <param name="columnName"></param>
    /// <returns></returns>
    public NgCell Cell(string columnName)
    {
        var index = ColumnIndex(columnName);
        return Cell(index);
    }

    /// <summary>
    /// gets the row text as a list of strings
    /// </summary>
    /// <returns></returns>
    public List<string> GetRowText() => [.. InnerText.Split(["\t"], StringSplitOptions.None)];

    /// <summary>
    /// row checkbox is selected
    /// </summary>
    /// <param name="matCheckboxBy"></param>
    /// <param name="classAttribute"></param>
    /// <param name="columnIndex"></param>
    /// <returns></returns>
    public bool RowCheckboxIsSelected(
        By matCheckboxBy,
        string classAttribute,
        int columnIndex = 0)
    {
        var checkbox = Cell(columnIndex).GetChildWebControl<Checkbox>(matCheckboxBy);

        checkbox.ScrollIntoView();
        return checkbox.ClassAttribute.HasValue(classAttribute);
    }

    private const string CellSelector = "td:not([style*='display: none;'])";
    private static By CellSelectorBy => By.CssSelector(CellSelector);
    private IEnumerable<NgCell> NgCells => GetWebControls<NgCell>(CellSelectorBy, this);
    private NgHeader HeaderElement => GetWebControl<NgHeader>(By.TagName("thead"));

    private int ColumnIndex(string name)
    {
        var ngColumn = new NgColumn(HeaderElement.WrappedElement, SeleniumBaseInstance, name);
        return ngColumn.Index;
    }
}