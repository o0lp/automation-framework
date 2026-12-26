#if (PLAYWRIGHT)
using Microsoft.Playwright;
#else
using OpenQA.Selenium.Chrome;
#endif
#if (NUNIT)
using NUnit.Framework;
#elif (MSTEST)
using Microsoft.VisualStudio.TestTools.UnitTesting;
#endif
using Softly.Extensions;
#if (XUNIT)
using Xunit;
#endif

namespace Company.Tests;

#if (MSTEST)
[TestClass]
#endif
#if (XUNIT)
public sealed class OrderPageTests(ITestOutputHelper output) : SiteTests(output)
#else
public sealed class OrderPageTests : SiteTests
#endif
{
#if (NUNIT)
    [Test]
#elif (MSTEST)
    [TestMethod]
#else
    [Fact]
#endif
#if (PLAYWRIGHT)
    public async Task ShowsTheOrder()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var order = new OrderPage(await browser.NewPageAsync());

        await order.OpenAsync(BaseUrl, 42);

        (await order.Title.InnerTextAsync()).IsEqualTo("Order 42");
        (await order.Status.InnerTextAsync()).IsEqualTo("Shipped");
    }
#else
    public void ShowsTheOrder()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        using var driver = new ChromeDriver(options);
        var order = new OrderPage(driver);

        order.Open(BaseUrl, 42);

        order.Title.Text.IsEqualTo("Order 42");
        order.Status.Text.IsEqualTo("Shipped");
    }
#endif
}
