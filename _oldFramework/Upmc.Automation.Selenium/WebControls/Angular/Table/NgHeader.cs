namespace Upmc.Automation.Selenium.WebControls.Angular.Table;

/// <summary>
/// ng table header
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class NgHeader(
    IWebElement element,
    SeleniumBase autoBase) : NgElementBase(element, autoBase)
{
    /// <summary>
    /// ng header cells
    /// </summary>
    /// <returns></returns>
    public IEnumerable<NgCell> NgHeaderCells() => HeaderCells;

    /// <summary>
    /// ng header values
    /// </summary>
    public List<string> NgHeaderValues => ColumnHeaders;

    private NgRow HeaderRow => GetWebControls<NgRow>(By.CssSelector("tr"), this).First();
    private IEnumerable<NgCell> HeaderCells => GetWebControls<NgCell>(By.CssSelector("th"), HeaderRow);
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