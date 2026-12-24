namespace Upmc.Automation.Selenium.WebControls.Angular.Table;

/// <summary>
/// ng table column web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
/// <param name="headerName"></param>
public class NgColumn(IWebElement element, SeleniumBase autoBase, string headerName) : NgElementBase(element, autoBase)
{
    /// <summary>
    /// index of the column based on the header name
    /// </summary>
    /// <exception cref="NoSuchElementException"></exception>
    public int Index
    {
        get
        {
            var columnHeaders = ColumnHeaders;

            if (columnHeaders.FirstOrDefault(hdr => hdr == HeaderName) is null)
            {
                return -1;
            }

            return columnHeaders.Count == HeaderCount
                ? columnHeaders.IndexOf(HeaderName)
                : columnHeaders.IndexOf(HeaderName) + 1;
        }
    }

    private NgRow HeaderRow => GetWebControls<NgRow>(By.CssSelector("tr"), this).First();
    private IEnumerable<NgCell> HeaderCells => GetWebControls<NgCell>(By.CssSelector("th"), HeaderRow);
    private int HeaderCount => HeaderCells.Count();
    private string HeaderName { get; } = headerName.ToLower();

    private List<string> ColumnHeaders
    {
        get
        {
            var regEx = GeneralExtensions.RegExGenerator(@"\*");
            return [.. HeaderCells
                .Select(e => e.Text.IsNullOrEmpty()
                    ? regEx.Replace(e.InnerText.Replace("\r\n", " "), string.Empty).Trim().ToLower()
                    : regEx.Replace(e.Text.Replace("\r\n", " "), string.Empty).Trim().ToLower())];
        }
    }
}