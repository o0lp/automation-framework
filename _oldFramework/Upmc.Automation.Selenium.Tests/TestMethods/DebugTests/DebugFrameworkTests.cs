#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.DebugTests;

[TestClass]
public sealed class DebugFrameworkTests : SeleniumBaseTest
{
    [TestMethod, Description("Get child element from parent IWebElement")]
    [TestCategory<TestTrait>(TestTrait.Debug)]
    public void Debug_GetChildElementFromParentIWebElement()
    {
        var by = By.CssSelector("ul > li:first-child");
        var url = $"{FrameworkTestingSettings.SELENIUM_DEV_URL}/selenium/web";

        SeleniumBaseInstance
            .NavigateToUrl(url);
        by.WaitForVisibilityOfAllElements(SeleniumBaseInstance);
        WebDriver
            .FindElements(by)
            .First()
            .CreateWebControl<ElementBase>(SeleniumBaseInstance)
            .GetChildWebControl<Hyperlink>(By.TagName("a"))
            .Click();
    }

    [TestMethod, Description("Debug: Test continue on error pipeline logic")]
    [TestCategory<TestTrait>(TestTrait.Adhoc, TestTrait.Debug)]
    public void Debug_Open_Available_Page()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable);
    }

    [TestMethod, TestCategory(TestTrait.Debug)]
    [DataRow("https://memberstg.upmchp.com/", "bernbern", "Webteam21!")]
    public void Debug_Web_Browser_Does_Not_Prompt_To_Save_Password(string url, string username, string password)
    {
        var logoutBy = By.CssSelector("member-site-profile-panel > div > div.panel-footer > ods-button");
        var profileBy = By.CssSelector("nav > a[aria-label='Visit your profile, Healthplan Member.']");
        var textInputsBy = By.CssSelector("input[aria-required='true']:not([disabled])");
        var continueButtonBy = By.CssSelector("#continue");
        var waitFor = new Func<IWebDriver, bool>(_ => profileBy.ElementIsVisible(SeleniumBaseInstance));

        FrameworkTestsView
            .NavigateToUrl(url, continueButtonBy, MediumTimeout, FastTimeout)
            .GetWebElement<Button>(out var continueButton, continueButtonBy)
            .FindWebElements<TextInput>(textInputsBy)
            .ForEach(input =>
            {
                var ariaLabel = input.DomAttribute("aria-label");
                var value = ariaLabel switch
                {
                    "Username" => username,
                    _ => password
                };

                input.SendKeys(value);
            });

        Sa.ShouldNotThrowException(() => continueButton.ClickButton(doPageTransitionAction: true));
        FrameworkTestsView
            .WaitForThisCondition(waitFor, MediumLongTimeout, QuickTimeout)
            .FindWebElement<Hyperlink>(profileBy)
            .ClickOnLink(true);
        FrameworkTestsView
            .FindWebElement<Button>(logoutBy)
            .ClickButton(true);
    }
}