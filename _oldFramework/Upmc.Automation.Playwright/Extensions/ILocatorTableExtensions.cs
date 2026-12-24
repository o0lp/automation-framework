namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Extension methods for Playwright's ILocator interface providing ag-Grid table reading utilities.
/// 
/// Architecture Pattern:
///   Test/PageObject → ILocatorTableExtensions (YOU ARE HERE) → ag-Grid DOM → TableDetails model
/// 
/// Responsibilities:
///   - Reads ag-Grid table structure (headers, rows, cells) from a Playwright ILocator
///   - Maps raw DOM elements to strongly-typed models: TableDetails, TableHeader, TableRow, TableColumn
///   - Handles two ag-Grid layout zones: pinned-left columns and center columns
///   - Waits for any "Loading..." overlays to clear before reading table data
///   - Resolves the correct interactive child element per cell type (button, checkbox, span)
/// 
/// ag-Grid Layout Structure (what the XPath constants target):
///   ┌─────────────────────────────────────────────────────────────┐
///   │  ag-pinned-left-header  │  ag-header-container             │  ← headers
///   ├─────────────────────────┼──────────────────────────────────┤
///   │  ag-pinned-left-cols-   │  ag-center-cols-container        │  ← rows/cells
///   │  container              │                                  │
///   └─────────────────────────┴──────────────────────────────────┘
///   Pinned-left zone: fixed columns (e.g. checkboxes) that stay visible on horizontal scroll
///   Center zone:      scrollable data columns
/// 
/// Coral Table Header:
///   The coral-table-header is a toolbar above the ag-Grid that contains view toggle buttons.
///   Used by GetTableViewButtonByOption() to interact with view/filter options.
/// 
/// Usage in Page Objects:
///   var details = await table.GetAllTableDetails();
///   var firstRow = await table.GetTableFirstRow();
///   var cell = await table.GetNthColumnElementByColIdAsync(0, "name");
/// </summary>
public static class ILocatorTableExtensions
{
    // -------------------------------------------------------------------------
    // XPath Constants
    // All selectors use "xpath=.//" (relative XPath) so they are scoped to the
    // locator they are called on, not the full document. This ensures the helper
    // always reads the intended table and not another grid on the page.
    // -------------------------------------------------------------------------

    // Coral table header toolbar (sits above the ag-Grid, contains view buttons)
    private const string coralTableHeaderXPath = "xpath=.//div[@class = 'coral-table-header']";

    // ag-Grid header zones
    private const string agGridHeaderPinnedLeftXPath = "xpath=.//div[@class = 'ag-pinned-left-header']";   // Fixed (pinned) header columns
    private const string agGridHeaderContainerXPath = "xpath=.//div[@class = 'ag-header-container']";      // Scrollable header columns
    private const string agGridHeaderColumnXPath = "xpath=.//div[@role = 'columnheader']";                 // Individual column header cell

    // ag-Grid row container zones
    private const string agGridRowsPinnedLeftXPath = "xpath=.//div[@class = 'ag-pinned-left-cols-container']"; // Fixed (pinned) row cells
    private const string agGridRowsContainerPath = "xpath=.//div[@class = 'ag-center-cols-container']";        // Scrollable row cells
    private const string agGridRowXPath = "xpath=.//div[@role = 'row']";                                       // Individual row

    // ag-Grid cell
    private const string agGridCellXpath = "xpath=.//div[@role = 'gridcell']"; // Individual data cell within a row

    extension(ILocator locator)
    {
        /// <summary>
        /// Reads the full ag-Grid table structure into a strongly-typed <see cref="TableDetails"/> model.
        /// 
        /// Pattern Demonstrated: Primary entry point for table reading
        ///   - Waits for any "Loading..." overlays to disappear before reading (see GetTable)
        ///   - Reads both the pinned-left zone and the center scrollable zone
        ///   - Returns all headers and rows in a single model for easy assertion
        /// 
        /// Performance Tip:
        ///   Pass returnRowCount to limit DOM reads when you only need the first N rows.
        ///   Reading large grids row-by-row is slow — use a limit when full data is not needed.
        ///   Example: await table.GetAllTableDetails(returnRowCount: 5);
        /// 
        /// Example Usage:
        ///   var details = await table.GetAllTableDetails();
        ///   Assert.AreEqual(3, details.TableHeaders.Count);
        ///   Assert.AreEqual("Alice", details.TableRows[0].Columns[0].Value.TextContentAsync);
        /// </summary>
        /// <param name="returnRowCount">
        /// Maximum number of rows to return. Pass 0 (default) to return all rows.
        /// </param>
        /// <returns>
        /// A <see cref="TableDetails"/> containing TableHeaders, PinnedLeftTableHeaders,
        /// TableRows, and PinnedLeftTableRows.
        /// </returns>
        public async Task<TableDetails> GetAllTableDetails(int returnRowCount = 0)
        {
            return await GetTable(locator, returnRowCount);
        }

        /// <summary>
        /// Returns all scrollable (center-zone) column headers from the ag-Grid.
        /// 
        /// Pattern Demonstrated: Targeted header-only read
        ///   Internally calls GetTable with returnRowCount: 1 to minimise DOM reads —
        ///   only one row is needed to resolve the header list.
        /// 
        /// When to Use:
        ///   - Assert that expected columns are present before reading row data
        ///   - Get header text for dynamic column-index lookups
        /// 
        /// Example Usage:
        ///   var headers = await table.GetTableHeaders();
        ///   Assert.IsTrue(headers.Any(h => h.Header.InnerTextAsync == "Name"));
        /// </summary>
        /// <returns>
        /// A list of <see cref="TableHeader"/> objects for each scrollable column header.
        /// </returns>
        public async Task<List<TableHeader>> GetTableHeaders()
        {
            var tableDetails = await GetTable(locator, 1);
            return tableDetails.TableHeaders;
        }

        /// <summary>
        /// Returns all pinned-left column headers from the ag-Grid.
        /// 
        /// Pinned-left columns are fixed and remain visible during horizontal scroll.
        /// They are commonly used for checkboxes or row-identifier columns.
        /// 
        /// When to Use:
        ///   - Verify checkbox or selection columns are present
        ///   - Distinguish pinned columns from scrollable columns in assertions
        /// 
        /// Example Usage:
        ///   var pinnedHeaders = await table.GetPinnedLeftTableHeaders();
        ///   Assert.AreEqual(1, pinnedHeaders.Count); // one checkbox column
        /// </summary>
        /// <returns>
        /// A list of <see cref="TableHeader"/> objects for each pinned-left column header.
        /// </returns>
        public async Task<List<TableHeader>> GetPinnedLeftTableHeaders()
        {
            var tableDetails = await GetTable(locator, 1);
            return tableDetails.PinnedLeftTableHeaders;
        }

        /// <summary>
        /// Returns all scrollable column header labels as a flat list of strings.
        /// 
        /// Pattern Demonstrated: Convenience projection over GetTableHeaders()
        ///   Extracts the InnerText from each TableHeader into a plain string list,
        ///   removing the need to project manually in tests.
        /// 
        /// Example Usage:
        ///   var names = await table.GetTableHeadersList();
        ///   CollectionAssert.Contains(names, "Status");
        /// </summary>
        /// <returns>A list of header label strings in left-to-right column order.</returns>
        public async Task<List<string>> GetTableHeadersList()
        {
            var tableHeaders = await locator.GetTableHeaders();
            return tableHeaders.Select(header => header.Header.InnerTextAsync).ToList();
        }

        /// <summary>
        /// Returns only the first row of the ag-Grid.
        /// 
        /// Pattern Demonstrated: Single-row read for quick assertions
        ///   Passes returnRowCount: 1 to GetTable to avoid reading the entire grid.
        ///   Use this when you only need to validate the top-most row.
        /// 
        /// Example Usage:
        ///   var firstRow = await table.GetTableFirstRow();
        ///   Assert.AreEqual("Alice", firstRow.Columns[0].Value.TextContentAsync);
        /// </summary>
        /// <returns>The first <see cref="TableRow"/> in the table's center-zone rows.</returns>
        public async Task<TableRow> GetTableFirstRow()
        {
            var tableDetails = await GetTable(locator, 1);
            return tableDetails.TableRows.First();
        }

        /// <summary>
        /// Returns the cell element locator for the Nth row that contains a column matching the given col-id.
        /// 
        /// Pattern Demonstrated: Col-id based cell lookup
        ///   ag-Grid assigns a "col-id" attribute to each cell corresponding to the column definition.
        ///   This method finds all rows that have a cell with a matching col-id,
        ///   then returns the cell element from the row at the specified index (nth).
        /// 
        /// When to Use:
        ///   - Click action buttons in a specific row by their column ID
        ///   - Read or interact with a specific column across multiple rows
        /// 
        /// Example Usage:
        ///   // Get the "actions" cell in the second matching row (index 1)
        ///   var cell = await table.GetNthColumnElementByColIdAsync(1, "actions");
        ///   await cell.ClickAsync();
        /// </summary>
        /// <param name="nth">Zero-based index into the list of rows that contain the specified col-id.</param>
        /// <param name="colId">The col-id attribute value to match against (partial match supported).</param>
        /// <returns>
        /// The <see cref="ILocator"/> for the matching cell element, or null if not found.
        /// </returns>
        public async Task<ILocator> GetNthColumnElementByColIdAsync(int nth, string colId)
        {
            var tableDetails = await locator.GetAllTableDetails();
            return tableDetails.TableRows
                .Where(x => x.Columns
                    .Any(y => y.ColId.Contains(colId))).ToList()[nth].Columns.FirstOrDefault(z => z.ColId.Contains(colId))
                ?.Element;
        }

        /// <summary>
        /// Returns the cell element locator by matching a column header label and cell value within a specific row index.
        /// 
        /// Pattern Demonstrated: Cross-axis cell lookup (header + value → row → element)
        ///   1. Reads the full table into TableDetails
        ///   2. Filters rows to those containing a column whose header matches <paramref name="header"/>
        ///      AND whose cell text matches <paramref name="value"/>
        ///   3. Returns the matching cell's element from the row at index <paramref name="row"/>
        /// 
        /// When to Use:
        ///   - Find and click an action cell in a specific data row identified by a known value
        ///   - Locate a cell precisely when col-id is not known but header text and cell value are
        /// 
        /// Error Behavior:
        ///   Throws <see cref="TestException"/> with a diagnostic message containing the
        ///   header, row index, value, locator string, and serialized table data when no match is found.
        /// 
        /// Example Usage:
        ///   // Get the "Actions" cell in the row where the "Name" column contains "Alice"
        ///   var cell = await table.GetColumnElementByHeaderAndRowAsync(row: 0, header: "Name", value: "Alice");
        ///   await cell.ClickAsync();
        /// </summary>
        /// <param name="row">Zero-based index of the target row within the filtered match list.</param>
        /// <param name="header">Column header text to match (case-insensitive, partial match supported).</param>
        /// <param name="value">Cell value text to match (case-insensitive, partial match supported).</param>
        /// <returns>The <see cref="ILocator"/> for the matching cell element.</returns>
        /// <exception cref="TestException">Thrown when no row matches the given header and value combination.</exception>
        public async Task<ILocator> GetColumnElementByHeaderAndRowAsync(int row, string header, string value)
        {
            var tableDetails = await locator.GetAllTableDetails();

            var list = (from tableRow in tableDetails.TableRows
                        from column in tableRow.Columns
                        where column.Header.TextContentAsync.Contains(header, StringComparison.InvariantCultureIgnoreCase)
                        where column.Value.TextContentAsync.Contains(value, StringComparison.CurrentCultureIgnoreCase)
                        select tableRow).ToList();
            try
            {
                return list[row].Columns
                    .Where(column =>
                        column.Header.TextContentAsync.Contains(header, StringComparison.InvariantCultureIgnoreCase))
                    .Where(column =>
                        column.Value.TextContentAsync.Contains(value, StringComparison.CurrentCultureIgnoreCase))
                    .Select(column => column.Element).FirstOrDefault();
            } catch (Exception)
            {
                var errorMessage = new StringBuilder();
                errorMessage.AppendLine("Unable to find Element with");
                errorMessage.AppendLine($"Header: {header}");
                errorMessage.AppendLine($"Row number: {row}");
                errorMessage.AppendLine($"Column Value: {value}");
                errorMessage.AppendLine(locator.ToString());
                errorMessage.AppendLine($"Table Details: {list.GetJsonFromModel()}");
                throw new TestException(errorMessage.ToString());
            }
        }

        /// <summary>
        /// Returns a locator for the view toggle button matching the given option name in the coral table header.
        /// 
        /// Pattern Demonstrated: Coral toolbar interaction
        ///   The coral-table-header is the toolbar rendered above the ag-Grid.
        ///   It contains view toggle options (e.g. "Active", "Archived", "All").
        ///   This method locates the matching ARIA option element for programmatic clicking.
        /// 
        /// exactMatch Behavior:
        ///   true  → button text must equal name exactly (default, safer for unique labels)
        ///   false → button text only needs to contain name (useful for partial/dynamic labels)
        /// 
        /// Example Usage:
        ///   await table.GetTableViewButtonByOption("Active").ClickAsync();
        ///   await table.GetTableViewButtonByOption("Arch", exactMatch: false).ClickAsync();
        /// </summary>
        /// <param name="name">The option label to match in the coral table header toolbar.</param>
        /// <param name="exactMatch">If true, uses exact text match; if false, uses partial match. Defaults to true.</param>
        /// <returns>The <see cref="ILocator"/> for the first matching toolbar option element.</returns>
        public ILocator GetTableViewButtonByOption(string name, bool exactMatch = true)
        {
            return locator.Locator(coralTableHeaderXPath).GetByRole(AriaRole.Option, new() { Name = name, Exact = exactMatch })
                .First;
        }

        /// <summary>
        /// Returns the header element locator for the column matching the given label text.
        /// 
        /// Pattern Demonstrated: Header element lookup by label
        ///   Reads all headers via GetTableHeaders() then finds the first whose
        ///   InnerText exactly matches the provided name.
        ///   Returns null if no column with that label exists (safe for optional-column checks).
        /// 
        /// When to Use:
        ///   - Click a column header to trigger sorting
        ///   - Assert a header element is visible or enabled
        ///   - Retrieve the header element for further interactions (e.g. right-click for column menu)
        /// 
        /// Example Usage:
        ///   var header = await table.GetTableHeaderElementByText("Status");
        ///   await header.ClickAsync(); // sort by Status column
        /// </summary>
        /// <param name="name">The exact header label text to search for.</param>
        /// <returns>
        /// The <see cref="ILocator"/> for the matching column header element,
        /// or null if no column with that label exists.
        /// </returns>
        public async Task<ILocator> GetTableHeaderElementByText(string name)
        {
            var tableHeaders = await locator.GetTableHeaders();
            return tableHeaders.FirstOrDefault(x => x.Header.InnerTextAsync.Equals(name))?.Element;
        }
    }

    /// <summary>
    /// Core table-reading method. Waits for loading to complete, then reads headers and rows
    /// from both the pinned-left and center-scrollable zones of the ag-Grid.
    /// 
    /// Loading Wait Strategy:
    ///   ag-Grid renders a "Loading..." text overlay while data is being fetched.
    ///   Each visible "Loading..." element is waited on individually until hidden.
    ///   Exceptions are silently ignored — if there is no loading overlay, the wait is skipped.
    /// 
    /// Two-Zone Read Pattern:
    ///   ag-Grid splits columns into two DOM containers:
    ///     - Pinned-left: fixed columns (checkboxes, row IDs) using agGridHeaderPinnedLeftXPath / agGridRowsPinnedLeftXPath
    ///     - Center:      scrollable data columns using agGridHeaderContainerXPath / agGridRowsContainerPath
    ///   Both are read separately then stored in TableDetails for callers to access independently.
    /// 
    ///   Note: Row headers passed to GetTableRowsByHeaders use the CENTER (container) headers,
    ///   not the pinned headers, because data column indices align with center headers.
    /// </summary>
    /// <param name="element">The ILocator scoped to the ag-Grid root element.</param>
    /// <param name="returnRowCount">Maximum rows to return; 0 means all rows.</param>
    /// <returns>A fully populated <see cref="TableDetails"/> model.</returns>
    private static async Task<TableDetails> GetTable(ILocator element, int returnRowCount)
    {
        try
        {
            var count = await element.GetByText("Loading...").CountAsync();
            for (var i = 0; i < count; ++i)
            {
                await element.GetByText("Loading...").Nth(i).WaitForAsync(new LocatorWaitForOptions
                { State = WaitForSelectorState.Hidden });
            }
        } catch (Exception)
        {
            // ignored — no loading overlay present, safe to proceed
        }

        var tableDetails = new TableDetails();

        // Read pinned-left headers (e.g. checkbox column headers)
        var tableHeadersPinnedLeft = await GetTableHeaders(element, agGridHeaderPinnedLeftXPath);

        // Read scrollable center headers (the main data column headers)
        var tableHeadersContainer = await GetTableHeaders(element, agGridHeaderContainerXPath);

        // Read pinned-left rows, mapped against center headers for consistent column indexing
        var tableRowsPinnedLeft = await GetTableRowsByHeaders(element, agGridRowsPinnedLeftXPath, returnRowCount, tableHeadersContainer);

        // Read scrollable center rows
        var tableRowsContainer = await GetTableRowsByHeaders(element, agGridRowsContainerPath, returnRowCount, tableHeadersContainer);

        tableDetails.TableHeaders = tableHeadersContainer;
        tableDetails.PinnedLeftTableHeaders = tableHeadersPinnedLeft;
        tableDetails.TableRows = tableRowsContainer;
        tableDetails.PinnedLeftTableRows = tableRowsPinnedLeft;
        return tableDetails;
    }

    /// <summary>
    /// Reads column headers from one ag-Grid header zone (pinned-left or center)
    /// and maps each header DOM element into a <see cref="TableHeader"/> model.
    /// 
    /// How It Works:
    ///   1. Locates all [role=columnheader] divs within the specified headerXPath container
    ///   2. For each header, calls GetAllValues(isHeader: true) to read the header text/values
    ///   3. Stores both the ILocator (for clicking/interacting) and the header values in TableHeader
    /// 
    /// The same method is reused for both the pinned-left and center zones by passing
    /// the appropriate headerXPath constant (agGridHeaderPinnedLeftXPath or agGridHeaderContainerXPath).
    /// </summary>
    /// <param name="element">The ILocator scoped to the ag-Grid root element.</param>
    /// <param name="headerXPath">XPath selector for the header zone to read from.</param>
    /// <returns>A list of <see cref="TableHeader"/> models, one per column header found.</returns>
    private static async Task<List<TableHeader>> GetTableHeaders(ILocator element, string headerXPath)
    {
        var tableHeaders = new List<TableHeader>();
        var headersPinnedLeft = element.Locator(headerXPath).Locator(agGridHeaderColumnXPath);
        var headerPinnedLeftCount = await headersPinnedLeft.CountAsync();
        for (var i = 0; i < headerPinnedLeftCount; i++)
        {
            var headerPinnedLeft = await headersPinnedLeft.Nth(i).GetAllValues(true);
            var tableHeader = new TableHeader
            {
                Element = headersPinnedLeft.Nth(i),
                Header = headerPinnedLeft
            };
            tableHeaders.Add(tableHeader);
        }
        return tableHeaders;
    }

    /// <summary>
    /// Reads rows from one ag-Grid row zone (pinned-left or center) and maps each cell
    /// into a <see cref="TableColumn"/> model, resolving the correct interactive child element
    /// based on the cell's col-id.
    /// 
    /// Row Count Control:
    ///   - returnRowCount = 0: reads all rows found in the container
    ///   - returnRowCount > 0: reads up to that many rows (capped at actual row count)
    ///   This allows callers to limit DOM reads for performance-sensitive scenarios.
    /// 
    /// Cell Type Resolution (col-id based):
    ///   ag-Grid cells are generic containers. The actual interactive element varies by column type.
    ///   The col-id attribute on each cell is used to infer the correct child element:
    ///     - Contains "btn"      → button (action/delete/edit button columns)
    ///     - Contains "checkbox" → input  (selection checkbox columns)
    ///     - All others          → span   (text display columns)
    ///   This resolved element is stored as ColumnIdElement for direct interaction in tests.
    /// 
    /// Header Alignment:
    ///   tableHeaders[j] maps each cell index to its column header by position.
    ///   Both zones use the center-zone headers for consistent column labeling.
    /// </summary>
    /// <param name="element">The ILocator scoped to the ag-Grid root element.</param>
    /// <param name="rowsXPath">XPath selector for the row container zone to read from.</param>
    /// <param name="returnRowCount">Maximum number of rows to read; 0 means all rows.</param>
    /// <param name="tableHeaders">The center-zone header list used to label each column by index.</param>
    /// <returns>A list of <see cref="TableRow"/> models, each containing its <see cref="TableColumn"/> list.</returns>
    private static async Task<List<TableRow>> GetTableRowsByHeaders(ILocator element, string rowsXPath, int returnRowCount, List<TableHeader> tableHeaders)
    {
        var tableRows = new List<TableRow>();
        var rowsPinnedLeft = element.Locator(rowsXPath).Locator(agGridRowXPath);
        var rowCountPinnedLeft = await rowsPinnedLeft.CountAsync();

        // Determine effective row count: use actual count, or cap at requested limit
        int rowCountOverride;
        if (returnRowCount == 0)
        {
            rowCountOverride = rowCountPinnedLeft;
        } else
        {
            rowCountOverride = returnRowCount > rowCountPinnedLeft ? rowCountPinnedLeft : returnRowCount;
        }

        for (var i = 0; i < rowCountOverride; ++i)
        {
            var columns = rowsPinnedLeft.Nth(i).Locator(agGridCellXpath);
            var columnCount = await columns.CountAsync();
            var row = new TableRow();
            var tableColumns = new List<TableColumn>();
            for (var j = 0; j < columnCount; j++)
            {
                var column = columns.Nth(j);
                var value = await column.GetAllValues();
                var colId = await column.GetAttributeAsync("col-id");

                // Resolve the interactive child element based on col-id naming convention
                ILocator columnIdElement;
                if (colId!.ToLower().Contains("btn"))
                {
                    columnIdElement = column.Locator("xpath=.//button").First;
                } else if (colId!.ToLower().Contains("checkbox"))
                {
                    columnIdElement = column.Locator("xpath=.//input").First;
                } else
                {
                    // Default to span for all text/display columns (covers "text" col-id and unknown types)
                    columnIdElement = column.Locator("xpath=.//span").First;
                }

                var tableColumn = new TableColumn
                {
                    Element = columns.Nth(j),
                    Header = tableHeaders[j].Header,
                    Value = value,
                    ColId = colId,
                    ColumnIdElement = columnIdElement
                };
                tableColumns.Add(tableColumn);
            }

            row.Row = i;
            row.Columns.AddRange(tableColumns);
            tableRows.Add(row);
        }
        return tableRows;
    }
}
