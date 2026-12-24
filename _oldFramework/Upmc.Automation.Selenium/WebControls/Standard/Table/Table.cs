using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;

namespace Upmc.Automation.Selenium.WebControls.Standard.Table;

/// <summary>
/// table web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class Table(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase), ICanBeDisabled, ICanHideWhenEmpty
{
    /// <summary>
    /// Returns a collection of string representing the text of the table headers
    /// </summary>
    public List<string> ColumnHeaders => [.. HeaderCells
        .Where(s => !string.IsNullOrWhiteSpace(s.CellValue))
        .Select(val => GeneralExtensions.RegExGenerator(@"^\s+|\*|\s+$").Replace(val.CellValue, string.Empty).Replace("  ", " ").Trim())];

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is currently not displayed
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// finds a <see cref="TableRow"/> by searching the inner text of the table for the specified <paramref name="value"/>
    /// </summary>
    /// <param name="value"></param>
    /// <param name="failIfNotFound"></param>
    /// <returns></returns>
    /// <exception cref="WebDriverException"></exception>
    public TableRow FindRowByValue(string value, bool failIfNotFound = false)
    {
        var searchValue = GeneralExtensions.RegExGenerator("[ ]{2,}").Replace(value, " ");
        var list = InnerText.EnumerateGridRowText();
        var msg = $"The search value '{value}' was not found in the innerText of the grid!";

        return true switch
        {
            { } when list.Any(l => l.HasValue(searchValue)) => TableRows.First(x => x.InnerText.Contains(searchValue)),
            { } when failIfNotFound => throw new WebDriverException(msg),
            _ => null
        };
    }

    /// <summary>
    /// Returns a <see cref="ReadOnlyCollectionBase"/> collection  of <see cref="TableCell"/>
    /// </summary>
    public ReadOnlyCollection<TableCell> GetHeaders => new(HeaderCells);

    /// <summary>
    /// gets the table data as a <see cref="DataTable"/>
    /// </summary>
    /// <returns></returns>
    public DataTable GetTableData()
    {
        var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
        var columnHeaders = ColumnHeaders;

        // ReSharper disable once AccessToDisposedClosure
        columnHeaders.ForEach(h => dataTable.Columns.Add(h));
        foreach (var tr in TableRows)
        {
            var dataRow = dataTable.NewRow();
            var innerText = tr.InnerText;
            var textData = (innerText.Contains(@"\n") || innerText.Contains(@"\r\n")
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
    /// Returns a random <see cref="IWebElement"/> representing a row from the table
    /// </summary>
    /// <returns><see cref="IWebElement"/></returns>
    public IWebElement GetRandomRow()
    {
        var rows = WrappedElement.GetWebElements(SeleniumBaseInstance, By.CssSelector("tr"));
        var randRow = Randomization.GetRandomInt(0, WrappedElement.GetWebElements(SeleniumBaseInstance, By.CssSelector("tr")).Count - 1);

        return rows[randRow];
    }

    /// <summary>
    /// Returns a random <see cref="TableRow"/> from the table
    /// </summary>
    /// <returns><see cref="TableRow"/></returns>
    public TableRow GetRandomTableRow() => TableRows.PickRandom();

    /// <summary>
    /// Returns a <see cref="TableRow"/> element based on <paramref name="columnName"/> and the <paramref name="valueToFind"/>
    /// </summary>
    /// <param name="columnName"></param>
    /// <param name="valueToFind"></param>
    /// <param name="tbodyIndex"></param>
    /// <param name="reverseSearch"></param>
    /// <returns><see cref="TableRow"/></returns>
    public TableRow GetRow(string columnName, string valueToFind, int tbodyIndex = 0, bool reverseSearch = false)
    {
        var searchCriteria = new OrderedDictionary { { columnName, valueToFind } };
        return GetRow(searchCriteria, tbodyIndex, reverseSearch);
    }

    /// <summary>
    /// Returns a <see cref="TableRow"/> element based on <paramref name="searchColsByValue"/>
    /// </summary>
    /// <param name="searchColsByValue"></param>
    /// <param name="tbodyIndex"></param>
    /// <param name="reverseSearch"></param>
    /// <returns><see cref="TableRow"/></returns>
    public TableRow GetRow(OrderedDictionary searchColsByValue, int tbodyIndex, bool reverseSearch = false)
    {
        var foundRow = FindRow(searchColsByValue, tbodyIndex, reverseSearch);
        return Row(tbodyIndex, foundRow);
    }

    /// <summary>
    /// Gets a collection of all rows in the table
    /// </summary>
    /// <returns>An <see cref="IEnumerable"/> collection of <see cref="TableRow"/></returns>
    public ReadOnlyCollection<TableRow> GetRows() => new(TableRows);

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is not yet, or
    /// is no longer, relevant.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Browsers should not display elements that have the hidden attribute.
    /// The hidden attribute can also be used to keep a user from seeing an element
    /// until some other condition has been met (like selecting a checkbox, etc.) after
    /// which, a JavaScript could be used to remove the attribute, making the element visible.
    /// </para>
    /// </remarks>
    public bool Hidden { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="rowIndex"></param>
    public void MoveToRowByIndex(int rowIndex)
    {
        var lastElementText = string.Empty;
        var rowCount = 0;
        var scrollBy = By.CssSelector("tr:last-child td:first-child");

        while (rowCount <= rowIndex)
        {
            var elements = WrappedElement.GetWebElements(SeleniumBaseInstance, scrollBy).ToList();

            if (elements.IsEmpty())
            {
                break;
            }

            elements.Last().ScrollIntoView(WebDriver);
            rowCount = elements.Count - 1;

            var currentText = elements.Last().Text;

            if (lastElementText.HasValue(currentText))
            {
                break;
            }

            lastElementText = currentText;
        }
    }

    /// <summary>
    /// table row count
    /// </summary>
    public int TableRowCount => Hidden ? 0 : TableRows.Count;

    /// <summary>
    /// tbody collection
    /// </summary>
    public IEnumerable<Tbody> TbodyCollection
    {
        get
        {
            ScrollToEnd();
            var by = By.CssSelector(BodySelector);
            return GetWebControls<Tbody>(by, this);
        }
    }

    /// <summary>
    /// tbody element by index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public Tbody TbodyElement(int index)
    {
        SeleniumBaseInstance.WaitFor(() => BodyCount > 0, ShortTimeoutMs, SuperFastTimeoutMs, "The specified root element does not contain any child body elements");
        return true switch
        {
            { } when index < TbodyCollection.ToList().Count => TbodyCollection.ElementAt(index),
            _ => throw new NoSuchElementException("The index exceeds the upper boundary of the collection of body elements in the table")
        };
    }

    private const string BodySelector = "tbody";
    private int BodyCount => Hidden ? 0 : TbodyCollection.Count();
    private List<TableCell> HeaderCells => [.. GetWebControls<TableCell>(HeadersSelectorBy, this)];
    private static By HeadersSelectorBy => By.CssSelector("th");
    private List<TableRow> TableRows => [.. By.CssSelector("tbody > tr").DoesElementExist(SeleniumBaseInstance)
        ? GetWebControls<TableRow>(By.CssSelector("tbody > tr"), this)
        : GetWebControls<TableRow>(By.TagName("tr"), this)];
    private TableRow Row(int tbodyIndex, int ordinal = 1) => TbodyElement(tbodyIndex).Row(ordinal);

    private int FindRow(OrderedDictionary searchColsByValue, int tbodyIndex = 0, bool reverseSearch = false, bool failOnNoRowFound = true)
    {
        const int foundRow = -1;

        switch (true)
        {
            case { } when !Hidden:
                return TbodyElement(tbodyIndex).FindRow(searchColsByValue, reverseSearch, failOnNoRowFound);
            case { } when !failOnNoRowFound:
                return foundRow;
            default:
                var sb = new StringBuilder();

                foreach (DictionaryEntry col in searchColsByValue)
                {
                    sb.AppendFormat("'{0}' attribute with '{1}' value", col.Key, col.Value);
                }

                throw new NoSuchElementException($"No row was found matching search criteria: {sb}");
        }
    }

    private void ScrollToEnd()
    {
        var cntElements = 0;
        var findsBy = By.CssSelector("tr:nth-child(1) td");
        var list = new List<object>();
        var listCount = -1;
        var scrollBy = By.CssSelector("tr:last-child td");

        while (cntElements != listCount)
        {
            //activate vertical scroll in case table uses lazy load or rows extend beyond bottom edge of visible container
            WrappedElement.GetWebElements(SeleniumBaseInstance, scrollBy);
            var rows = GetWebControls<TableRow>(findsBy, this).ToList();

            if (rows.IsEmpty())
            {
                break;
            }

            cntElements = rows.Count;
            listCount = list.Count;

            foreach (var (_, index) in rows.WithIndex())
            {
                if (list.Contains(index))
                {
                    continue;
                }

                list.Add(index);
            }

            rows.Last().ScrollIntoView();
        }
    }
}