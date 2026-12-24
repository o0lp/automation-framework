namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Provides extension methods for extracting and interacting with small table elements using Playwright locators.
/// </summary>
public static class ILocatorSmallTableExtensions
{
    /// <summary>
    /// The XPath used to locate table rows.
    /// </summary>
    private const string TableRowXpath = "xpath=.//tbody//tr";

    /// <summary>
    /// The XPath used to locate table cells.
    /// </summary>
    private const string TableCellXpath = "xpath=.//td";

    /// <summary>
    /// The XPath used to locate table headers.
    /// </summary>
    private const string TableHeaderXpath = "xpath=.//thead//th";

    extension(ILocator locator)
    {
        /// <summary>
        /// Gets all small table details by row count. Leave <paramref name="returnRowCount"/> as 0 to get all rows.
        /// </summary>
        /// <param name="returnRowCount">The number of rows to return. If 0, returns all rows.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a <see cref="SmallTableDetails"/> object with table headers and rows.
        /// </returns>
        public async Task<SmallTableDetails> GetAllSmallTableDetails(int returnRowCount = 10)
        {
            return await GetSmallTable(locator, returnRowCount);
        }

        /// <summary>
        /// Gets the small table headers.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a list of <see cref="TableHeader"/> objects.
        /// </returns>
        public async Task<List<TableHeader>> GetSmallTableHeaders()
        {
            var tableDetails = await GetSmallTable(locator, 1);
            return tableDetails.TableHeaders;
        }

        /// <summary>
        /// Gets the first row of the small table.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the first <see cref="TableRow"/> object.
        /// </returns>
        public async Task<TableRow> GetSmallTableFirstRow()
        {
            var tableDetails = await GetSmallTable(locator, 1);
            return tableDetails.TableRows.First();
        }
    }

    /// <summary>
    /// Extracts small table details including headers and rows from the specified locator.
    /// </summary>
    /// <param name="element">The Playwright locator representing the table element.</param>
    /// <param name="returnRowCount">The number of rows to return. If 0, returns all rows.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains a <see cref="SmallTableDetails"/> object.
    /// </returns>
    private static async Task<SmallTableDetails> GetSmallTable(ILocator element, int returnRowCount)
    {
        var smallTableDetails = new SmallTableDetails();
        var smallTableHeaders = new List<TableHeader>();
        var smallTableRows = new List<TableRow>();

        var headers = element.Locator(TableHeaderXpath);
        var headerCount = await headers.CountAsync();

        for (var i = 0; i < headerCount; i++)
        {
            var header = await headers.Nth(i).GetAllValues(true);
            var tableHeader = new TableHeader
            {
                Element = headers.Nth(i),
                Header = header
            };
            smallTableHeaders.Add(tableHeader);
        }

        var rows = element.Locator(TableRowXpath);
        var rowCount = await rows.CountAsync();

        var rowCountOverride = returnRowCount == 0 ? rowCount : Math.Min(returnRowCount, rowCount);

        for (var i = 0; i < rowCountOverride; ++i)
        {
            var columns = rows.Nth(i).Locator(TableCellXpath);
            var columnCount = await columns.CountAsync();
            var row = new TableRow();
            var smallColumns = new List<TableColumn>();

            for (var j = 0; j < columnCount; j++)
            {
                var column = await columns.Nth(j).GetAllValues();
                var tableColumn = new TableColumn
                {
                    Element = columns.Nth(j),
                    Header = smallTableHeaders[j].Header,
                    Value = column
                };
                smallColumns.Add(tableColumn);
            }

            row.Row = i;
            row.Columns.AddRange(smallColumns);
            smallTableRows.Add(row);
        }

        smallTableDetails.TableHeaders = smallTableHeaders;
        smallTableDetails.TableRows = smallTableRows;
        return smallTableDetails;
    }
}