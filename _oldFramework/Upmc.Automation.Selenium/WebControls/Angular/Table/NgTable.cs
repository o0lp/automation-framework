#nullable enable
namespace Upmc.Automation.Selenium.WebControls.Angular.Table;

/// <summary>
/// ng table web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class NgTable(IWebElement element, SeleniumBase autoBase) : NgElementBase(element, autoBase), ICanHideWhenEmpty
{
    /// <summary>
    /// column elements by name
    /// </summary>
    /// <param name="columnName"></param>
    /// <param name="maxRows"></param>
    /// <returns></returns>
    public IEnumerable<NgColumn> ColumnElements(string columnName, int? maxRows = null)
    {
        var index = ColumnIndex(columnName);
        var max = maxRows ?? RowCount;

        return [.. TableRows.Take(max).Select(row => new NgColumn(row.Cell(index).MappedElement, SeleniumBaseInstance, columnName))];
    }

    /// <summary>
    /// column headers
    /// </summary>
    public List<string> ColumnHeaders => HeaderCells
        .Where(s => !string.IsNullOrWhiteSpace(s.CellValue))
        .Select(val => GeneralExtensions.RegExGenerator(@"^\s+|\*|\s+$").Replace(val.CellValue, string.Empty).Replace("  ", " ").Trim())
        .ToList();

    /// <summary>
    /// find by value
    /// </summary>
    /// <param name="value"></param>
    /// <param name="failIfNotFound"></param>
    /// <returns></returns>
    /// <exception cref="WebDriverException"></exception>
    public NgRow? FindByValue(string value, bool failIfNotFound = false)
    {
        var searchValue = GeneralExtensions.RegExGenerator("[ ]{2,}").Replace(value, " ");
        var any = TableBody
            .InnerText
            .EnumerateGridRowText()
            .Any(x => x.HasValue(searchValue, StringComparison.CurrentCultureIgnoreCase));

        return true switch
        {
            { } when !any && failIfNotFound => throw new WebDriverException($"No row in the grid was found to contain the search value '{value}'!"),
            { } when !any => null,
            _ => TableRows.First(x => x.InnerText.HasValue(searchValue, StringComparison.CurrentCultureIgnoreCase))
        };
    }

    /// <summary>
    /// find row by value
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="WebDriverException"></exception>
    public NgRow FindRowByValue(string value)
    {
        var searchValue = GeneralExtensions.RegExGenerator("[ ]{2,}").Replace(value, " ");
        var list = InnerText.EnumerateGridRowText();
        var msg = $"The search value '{value}' was not found in the innerText of the grid!";

        if (!list.Any(x => x.HasValue(searchValue)))
        {
            throw new WebDriverException(msg);
        }

        return TableRows.First(x => x.InnerText.Contains(searchValue));
    }

    /// <summary>
    /// find row by value in column
    /// </summary>
    /// <param name="column"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public NgRow FindRowByValue(string column, string value)
    {
        var index = ColumnHeaders.FindIndex(x => x.HasValue(column));
        var ngRow = TableRows.FirstOrDefault(r => r.InnerText.EnumerateGridRowText().ToList().ElementAt(index).HasValue(value));

        return ngRow ?? throw new NoSuchElementException($"No row was found in the grid matching the {value} value in the {column} column!");
    }

    /// <summary>
    /// get table row by index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public NgRow GetTableRowByIndex(int index) => TableRows.ElementAt(index);

    /// <summary>
    /// hidden property
    /// </summary>
    public bool Hidden { get; set; }

    /// <summary>
    /// search for row by text
    /// </summary>
    /// <param name="textValue"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public NgRow SearchForRowByText(string textValue)
    {
        var list = InnerText.EnumerateGridRowText();
        var msg = $"The search value '{textValue}' was not found in the innerText of the grid!";

        return true switch
        {
            { } when !list.Any(x => x.HasValue(textValue)) => throw new NoSuchElementException(msg),
            _ => TableRows.First(x => x.InnerText.Contains(textValue))
        };
    }

    /// <summary>
    /// search for row by text content
    /// </summary>
    /// <param name="searchValue"></param>
    /// <returns></returns>
    public NgRow SearchForRowByTextContent(string searchValue) => TableRows.ToList().First(tr => tr.TextContent.HasValue(searchValue));

    /// <summary>
    /// table row count
    /// </summary>
    public int TableRowCount => RowCount;

    /// <summary>
    /// headers selector by
    /// </summary>
    private static By HeadersSelectorBy => By.CssSelector(HeaderSelector);
    /// <summary>
    /// row selector by
    /// </summary>
    private static By RowSelectorBy => By.CssSelector("tbody > tr:not([hidden])");
    /// <summary>
    /// table body element
    /// </summary>
    private ElementBase TableBody => GetWebControl<ElementBase>(By.CssSelector("tbody"), this);
    /// <summary>
    /// header elements
    /// </summary>
    private IEnumerable<NgCell> Headers => GetWebControls<NgCell>(HeadersSelectorBy, this);
    /// <summary>
    /// header cells
    /// </summary>
    private IEnumerable<NgCell> HeaderCells => GetWebControls<NgCell>(HeadersSelectorBy, this);
    /// <summary>
    /// table rows
    /// </summary>
    private IEnumerable<NgRow> TableRows => GetWebControls<NgRow>(RowSelectorBy, this, false);

    private const string HeaderSelector = "thead > tr > th";

    private int ColumnIndex(string columnName)
    {
        var columnHeaders = ColumnHeaders;

        if (columnHeaders.All(hdr => hdr != columnName))
        {
            throw new NoSuchElementException($"The table column '{columnName}' is not valid for the current table context!");
        }

        var index = columnHeaders.Count.Equals(HeaderCount)
            ? columnHeaders.IndexOf(columnName)
            : columnHeaders.IndexOf(columnName) + 1;

        return index < 0
            ? throw new NoSuchElementException($"The table column '{columnName}' was not located in the current table")
            : index;
    }

    private int HeaderCount => Headers.Count();
    private int RowCount => Hidden ? 0 : TableRows.Count();
}