#if (PLAYWRIGHT)
using Microsoft.Playwright;
#else
using OpenQA.Selenium;
using Waitr.Selenium;
#endif

namespace Company.Tests;

/// <summary>A page object. It keeps the locators of one page in one place, so a change to the page is a change to one file.</summary>
#if (PLAYWRIGHT)
public sealed class OrderPage(IPage page)
{
    public ILocator Title => page.GetByTestId("order-title");

    public ILocator Status => page.GetByTestId("order-status");

    public Task OpenAsync(string baseUrl, int id) => page.GotoAsync($"{baseUrl}/orders/{id}");
}
#else
public sealed class OrderPage(IWebDriver driver)
{
    public IWebElement Title => Find("order-title");

    public IWebElement Status => Find("order-status");

    public void Open(string baseUrl, int id) => driver.Navigate().GoToUrl($"{baseUrl}/orders/{id}");

    private IWebElement Find(string testId)
    {
        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(100));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        return wait.Until(d => d.FindElement(By.CssSelector($"[data-testid='{testId}']")));
    }
}
#endif
