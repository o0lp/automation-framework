#nullable enable
namespace Upmc.Automation.Selenium.WebControls.Standard.Table;

/// <summary>
/// table cell web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class TableCell(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : ElementBase(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// click on the cell
    /// </summary>
    public TableCell ClickCell()
    {
        ClickOnCell();
        return this;
    }

    /// <summary>
    /// table cell value
    /// </summary>
    public string TableCellValue => Text;
}