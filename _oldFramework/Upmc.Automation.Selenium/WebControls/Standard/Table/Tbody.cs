using System.Collections;
using System.Collections.Specialized;

namespace Upmc.Automation.Selenium.WebControls.Standard.Table;

/// <summary>
/// class Tbody
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class Tbody(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase), ICanHideWhenEmpty
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ordinal"></param>
    /// <returns><see cref="TableRow"/></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public TableRow ChildRow(int ordinal)
    {
        var tableRows = GetWebControls<TableRow>(TableRowBy, this).ToList();
        return tableRows.IsEmpty()
            ? throw new NoSuchElementException()
            : tableRows[--ordinal];
    }

    /// <summary>
    /// Finds the row matching the search criteria.
    /// </summary>
    /// <param name="searchColumnsByValue"></param>
    /// <param name="reverseSearch"></param>
    /// <param name="failOnNoRowFound"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public int FindRow(OrderedDictionary searchColumnsByValue, bool reverseSearch = false, bool failOnNoRowFound = true)
    {
        const int foundRow = -1;
        var rowCount = RowCount;
        var row = reverseSearch ? rowCount : 1;

        while (row >= 1 && row <= rowCount)
        {
            var matches = 0;

            foreach (DictionaryEntry colByValue in searchColumnsByValue)
            {
                if (DoesCellValueMatch(row, colByValue))
                {
                    if (++matches == searchColumnsByValue.Keys.Count)
                    {
                        return row;
                    }

                    continue;
                }
                break;
            }

            row = reverseSearch ? row - 1 : row + 1;
        }

        if (!failOnNoRowFound)
        {
            return foundRow;
        }

        var sb = new StringBuilder();

        foreach (DictionaryEntry col in searchColumnsByValue)
        {
            sb.AppendLine($"'{col.Key}' attribute with '{col.Value}' value");
        }

        throw new NoSuchElementException($"No row was found matching search criteria: {sb}");
    }

    /// <summary>
    /// boolean Hidden property
    /// </summary>
    public bool Hidden { get; set; }

    /// <summary>
    /// gets the row matching the search criteria.
    /// </summary>
    /// <param name="columnName"></param>
    /// <param name="valueToFind"></param>
    /// <param name="reverseSearch"></param>
    /// <returns></returns>
    public TableRow GetRow(string columnName, string valueToFind, bool reverseSearch = false)
    {
        var searchCriteria = new OrderedDictionary { { columnName, valueToFind } };
        return GetRow(searchCriteria, reverseSearch);
    }

    /// <summary>
    /// gets the row at the specified ordinal position.
    /// </summary>
    /// <param name="ordinal"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public TableRow Row(int ordinal = 1)
    {
        var tableRows = GetWebControls<TableRow>(TableRowBy, this).ToList();
        return tableRows.IsEmpty()
            ? throw new NoSuchElementException()
            : tableRows[--ordinal];
    }

    /// <summary>
    /// row count
    /// </summary>
    public int RowCount => GetWebControls<TableRow>(TableRowBy, this).ToList().Count;

    private static string RowSelector => "tr:not([hidden])";
    private static By TableRowBy => By.CssSelector(RowSelector);

    /// <summary>
    /// does cell value match
    /// </summary>
    /// <param name="row"></param>
    /// <param name="colByValue"></param>
    /// <returns></returns>
    private bool DoesCellValueMatch(int row, DictionaryEntry colByValue)
    {
        var cellValue = Row(row).Cell(colByValue.Key.ToString()).TableCellValue;
        var columnValue = colByValue.Key.Equals("FIO")
            ? GeneralExtensions.RegExGenerator("[ ]{2,}").Replace(colByValue.Value!.ToString()!, " ")
            : colByValue.Value!.ToString();

        if (cellValue.DoesNotHaveValue("(") && columnValue!.DoesNotHaveValue("("))
        {
            return cellValue.Equals(columnValue);
        }

        cellValue = cellValue.HasValue("(")
            ? cellValue[..(cellValue.IndexOf('(', StringComparison.Ordinal) - 1)]
            : cellValue;
        columnValue = columnValue!.HasValue("(")
            ? columnValue![..(columnValue.IndexOf('(', StringComparison.Ordinal) - 1)]
            : columnValue;
        return cellValue.Equals(columnValue);
    }

    private TableRow GetRow(OrderedDictionary searchColumnsByValue, bool reverseSearch = false)
    {
        var foundRow = FindRow(searchColumnsByValue, reverseSearch);
        return Row(foundRow);
    }
}