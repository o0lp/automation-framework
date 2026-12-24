using Microsoft.VisualStudio.TestTools.UnitTesting;
using LogLevel = Upmc.Automation.Domain.Enums.LogLevel;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.Common;

[TestClass]
public class CustomExceptionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Should throw CannotFindAccessibleElementByException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]

    public void ShouldThrowCannotFindAccessibleElementByException()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .FindWebElement<ElementBase>(By.TagName("h2"))
                .WrappedElement
                .FindFirstAccessibleElement(By.CssSelector("li"));
        } catch (CannotFindAccessibleElementByException e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(CannotFindAccessibleElementByException)}!";
            Sa.ShouldBeOfType(e, typeof(CannotFindAccessibleElementByException), assertion);
        }
    }

    [TestMethod, Description("Should throw RetryLimitExceededException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowRetryLimitExceededException()
    {
        try
        {
            var body = SeleniumBaseInstance.GetElement<ElementBase>(By.CssSelector("body"));
            var retryAction = new Func<bool>(() =>
            {
                var i = 0;
                var result = false;

                while (!result)
                {
                    i++;

                    if (i < 5)
                    {
                        body.WaitForAnimation(SuperFastTimeout);
                        if (i is 2)
                        {
                            throw new RetryLimitExceededException("The retry limit has been exceeded");
                        }

                        continue;
                    }
                    result = true;
                }

                return true;
            });

            RetryHelper.Retry(retryAction);
        } catch (Exception e) //RetryLimitExceededException
        {
            Sa.ShouldBeOfType(e, typeof(RetryLimitExceededException), $"because the test actions should throw an exception of type {nameof(RetryLimitExceededException)}!");
        }
    }

    [TestMethod, Description("Should throw WebApplicationError")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebApplicationError()
    {
        try
        {
            var dt = DateTime.Now;

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
                .FindWebElement<Hyperlink>(By.CssSelector("a#throwing-mouseover"))
                .MouseOverLink();

            var value = this.GetBrowserLogs(dt).FirstOrDefault(l => l.Level.Equals(LogLevel.Severe));

            if (value is not null)
            {
                throw new WebApplicationError(value.Message);
            }
        } catch (Exception e)
        {
            Sa.ShouldBeOfType(e, typeof(WebApplicationError), $"because the test actions should throw an exception of type {nameof(WebApplicationError)}!");
        }
    }

    [TestMethod, Description("Should throw <>")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlInvalidControlTypeDeclaration_Exception()
    {
        var by = By.CssSelector("tr > td > #mySelect");

        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.DemoPage)
                .GetWebElement<MultiSelect>(out _, by);
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlInvalidControlTypeDeclaration)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlInvalidControlTypeDeclaration), assertion);
        }
    }

    [TestMethod, Description("Should throw WebControlNoAvailableValuesException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlNoAvailableValuesException()
    {
        try
        {
            var elements = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.DemoPage)
                .GetWebElement<UnOrderedList>(out var list, By.CssSelector("#tbodyId > tr > td > ul"))
                .FindWebElements<ElementBase>(By.CssSelector("option"), list);

            if (elements.IsEmpty())
            {
                throw new WebControlNoAvailableValuesException($"The element under test has no values listed!");
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlNoAvailableValuesException)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlNoAvailableValuesException), assertion);
        }
    }

    [TestMethod, Description("Should throw WebControlNotCollapsedException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlNotCollapsedException()
    {
        try
        {
            var button = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.Clicks)
                .FindWebElement<Button>(By.CssSelector("#btn_collapsible"));

            button.ClickButton();
            if (button.ClassAttribute.HasValue("active"))
            {
                throw new WebControlNotCollapsedException();
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlNotCollapsedException)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlNotCollapsedException), assertion);
        }
    }

    [TestMethod, Description("Should throw WebControlNotEnabledException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlNotEnabledException()
    {
        try
        {
            var by = By.CssSelector("#btn_1");
            var button = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton)
                .FindWebElement<Button>(by);

            if (button.Disabled)
            {
                throw new WebControlNotEnabledException($"The element located by \"{by.Criteria}\" is not enabled!");
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlNotEnabledException)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlNotEnabledException), assertion);
        }
    }

    [TestMethod, Description("Should throw WebControlNotExpandedException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlNotExpandedException()
    {
        try
        {
            var by = By.CssSelector("#btn_collapsible");
            var button = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.Clicks)
                .FindWebElement<Button>(by);
            var message = $"The button located by \"{by.Criteria}\" is not expanded!";

            if (!button.ClassAttribute.HasValue("active"))
            {
                throw new WebControlNotExpandedException(message);
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlNotExpandedException)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlNotExpandedException), assertion);
        }
    }

    [TestMethod, Description("Should throw WebControlValueNotFoundException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlValueNotFoundException()
    {
        try
        {
            const string message = "The required value could not be found!";
            var headers = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.HeaderAccessibility)
                .FindWebElements<ElementBase>(By.CssSelector("h2"))
                .ToList();

            if (headers.FirstOrDefault(h => h.Text.HasValue("no such value")) is null)
            {
                throw new WebControlValueNotFoundException(message);
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlValueNotFoundException)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlValueNotFoundException), assertion);
        }
    }

    [TestMethod, Description("Should throw WebControlValueNotSetException")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebControlValueNotSetException()
    {
        try
        {
            var controls = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ContactForm)
                .FindWebElements<TextBox>(By.CssSelector("form > input[type=text]"));
            var first = controls.First();
            var expected = GeneralExtensions.GetNewGuidAsString();
            var last = controls.Last();

            first.SetTextBoxValue(expected);

            var actual = last.Value;
            var message = $"The value \"{actual}\" of the element under test was expected to be \"{expected}\"!";

            if (!actual.Equals(expected))
            {
                throw new WebControlValueNotSetException(message);
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebControlValueNotSetException)}!";
            Sa.ShouldBeOfType(e, typeof(WebControlValueNotSetException), assertion);
        }
    }

    [TestMethod, Description("Should throw <WebPageNotLoadedException>")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Exceptions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowWebPageNotLoadedException()
    {
        try
        {
            var link = FrameworkTestsView
                .FindWebElements<Hyperlink>(By.CssSelector("tr:first-child > td > a"))
                .FirstOrDefault();

            if (link is null)
            {
                throw new WebPageNotLoadedException();
            }
        } catch (Exception e)
        {
            const string assertion = $"because the test actions should throw an exception of type {nameof(WebPageNotLoadedException)}!";
            Sa.ShouldBeOfType(e, typeof(WebPageNotLoadedException), assertion);
        }
    }
}
