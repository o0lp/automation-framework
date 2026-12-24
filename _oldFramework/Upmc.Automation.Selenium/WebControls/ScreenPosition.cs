namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// screen position helper
/// </summary>
/// <param name="webDriver"></param>
/// <param name="scrollPositionY"></param>
public class ScreenPosition(IWebDriver webDriver, int? scrollPositionY = null)
{
    /// <summary>
    /// record the current scroll position
    /// </summary>
    public void Restore()
    {
        webDriver
            .GetJavascriptExecutor()
            .ExecuteScript($"window.scrollTo(0, {scrollPositionY ?? 0});");
    }
}