#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class WebControlBaseTests : SeleniumBaseTest
{
    [TestMethod, Description("Can use Coordinates property of WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Blocked()
    {
        var by = By.CssSelector("div > p.ex1");
        var paragraph = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CssDisplayProperty)
            .FindWebElement<ElementBase>(By.CssSelector("div > p.ex1"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions() => Sa.ShouldBeTrue(paragraph.Blocked, $"because the element located by \"{by.Criteria}\" should be blocked");
    }

    [TestMethod, Description("Can use CellValue property from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void CellValue()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<TableCell>(out var tableCell, By.CssSelector("table > tbody > tr:first-child > td:first-child"))
            .GetWebElements<TableCell>(out var tableCells, By.CssSelector("table > tbody > tr:first-child > td"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = tableCell.CellValue;
            var expected = tableCells.First().Text;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can use ChildElement method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ChildElement()
    {
        var by = By.CssSelector("td:first-child");
        var tableCell = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<TableRow>(out var firstRow, By.CssSelector("table > tbody > tr:first-child"))
            .FindWebElement<TableCell>(By.CssSelector("table > tbody > tr:first-child > td:first-child"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = firstRow.ChildElement<TableCell>(by).Text;
            var expected = tableCell.Text;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can use ChildElementExists method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ChildElementExists()
    {
        var by = By.CssSelector("td:first-child");
        var firstRow = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<TableRow>(By.CssSelector("table > tbody > tr:first-child"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            Sa.ShouldBeTrue(firstRow.ChildElementExists(by), $"because the child element located by \"{by.Criteria}\" should exist!");
        }
    }

    [TestMethod, Description("Can use ClassAttribute property from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ClassAttribute()
    {
        const string expected = "container";
        var table = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TableWithFixedHeader)
            .FindWebElement<TableRow>(By.CssSelector("#table_1"));
        var parent = table.GetParentElement<Divider>();

        FluentActions.Invoking(() => Sa.ShouldBe(parent.ClassAttribute, expected))
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Can use Coordinates property of WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Coordinates()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var header, By.TagName("h2"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = header.Coordinates.LocationInViewport;
            var expected = header.WrappedElement.Location;
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can call the CssValue method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void CssValue()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<ElementBase>(By.Name("color_input"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = element.CssValue("font-size");
            var expected = element.WrappedElement.GetCssValue("font-size");

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can call the Displayed property from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Displayed()
    {
        var by = By.Name("email_input");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<ElementBase>(by);
        var testStep = $"because the Displayed property for the element located by \"{by.Criteria}\" should be true";

        FluentActions.Invoking(TestAction)
            .Should()
            .NotThrow();
        return;
        void TestAction() => Sa.ShouldBeTrue(element.Displayed, testStep);
    }

    [TestMethod, Description("Can call the DomAttribute method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void DomAttribute()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<Checkbox>(By.Name("checkbox_input"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = element.DomAttribute("checked");
            Sa.ShouldBeTrue(actual.StringToBoolean(), $"because the actual value \"{actual}\" for the \"checked\" dom attribute should be true");
        }
    }

    [TestMethod, Description("Can call the DomProperty method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void DomProperty()
    {
        var body = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<ElementBase>(By.TagName("body"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = body.DomProperty("innerHTML");
            var expected = body.InnerHtml;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can call the ElementIsInteractive method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsInteractive()
    {
        var by = By.CssSelector("form > button");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickHtml5SubmitButtons)
            .FindWebElements<Hyperlink>(by)
            .PickRandom();

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            SeleniumBaseInstance.WaitFor(ExpectedConditions.ControlIsClickAble(element));
            Sa.ShouldBeTrue(element.ElementIsInteractive(), $"because the element located by \"{by.Criteria}\" was expected to be clickable");
        }
    }

    [TestMethod, Description("Can call the ElementIsVisibleInViewport method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleInViewportWebControlBase()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .GetWebElement<ElementBase>(out var body, By.TagName("body"))
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .Last();

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            body.MoveToEnd();
            SeleniumBaseInstance.WaitFor(_ => hyperlink.ElementIsVisibleInViewport());
            Sa.ShouldBeVisibleInViewport(hyperlink);
        }
    }

    [TestMethod, Description("Can call the Enabled property from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Enabled()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<ElementBase>(By.Name("button_input"));

        FluentActions
            .Invoking(() => Sa.ShouldBeTrue(element.Enabled))
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Can call the ExecuteJavascriptOnElement method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavascriptOnElement()
    {
        const string getBackgroundColor = "return document.body.style.backgroundColor;";
        var body = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<ElementBase>(By.TagName("body"));
        var expected = (string)body.ExecuteJavascriptOnElement(getBackgroundColor);

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var backgroundColor = new List<string> { "DodgerBlue", "MediumSeaGreen", "Orange", "Tomato", "Violet" }.PickRandom();
            var setBackgroundColor = $"document.body.style.backgroundColor = '{backgroundColor}';";

            body.ExecuteJavascriptOnElement(setBackgroundColor);

            var actual = (string)body.ExecuteJavascriptOnElement(getBackgroundColor);

            Sa.ShouldNotBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can call the ExecuteJavascriptOnElement<T> method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavascriptOnElementGeneric()
    {
        const string getBackgroundColor = "return document.body.style.backgroundColor;";
        var body = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<ElementBase>(By.TagName("body"));
        var expected = body.ExecuteJavascriptOnElement<string>(getBackgroundColor);

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var backgroundColor = new List<string> { "DodgerBlue", "MediumSeaGreen", "Orange", "Tomato", "Violet" }.PickRandom();
            var setBackgroundColor = $"document.body.style.backgroundColor = '{backgroundColor}';";

            body.ExecuteJavascriptOnElement(setBackgroundColor);

            var actual = body.ExecuteJavascriptOnElement<string>(getBackgroundColor);

            Sa.ShouldNotBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can call the ExecuteJavaScriptOnShadowHost method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavaScriptOnShadowHost()
    {
        const string expected = nameof(IWebElement);
        const string jScript = "return arguments[0].shadowRoot;";
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<Checkbox>(By.CssSelector("custom-checkbox-element"));

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var shadowRoot = checkbox.ExecuteJavaScriptOnShadowHost(jScript);
            var baseType = shadowRoot?.GetType();
            var actual = typeof(ShadowRoot).IsAssignableFrom(baseType);

            Sa.ShouldBeTrue(actual, $"the element with baseType {baseType} type expected implement the \"{expected}\" interface");
        }
    }

    [TestMethod, Description("Can call the GetBoundingClientRect method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetBoundingClientRect()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var header, By.TagName("h2"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var properties = new[] { "x", "y" };
            var rect = header.GetBoundingClientRect();

            properties
                .ForEach(p =>
                {
                    var number = double.Parse(rect[p].ToString()!);
                    var actual = (int)Math.Round(number);

                    Sa.ShouldBe(actual, p.Equals("x") ? header.Location.X : header.Location.Y);
                });
        }
    }

    [TestMethod, Description("Can call the GetChildWebControl method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetChildWebControl()
    {
        var by = By.CssSelector("input[type='checkbox']");
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CheckboxWithLabels)
            .FindWebElements<Divider>(By.CssSelector("fieldset > div"))
            .First();

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = divider.GetChildWebControl<Checkbox>(by).Selected;
            Sa.ShouldBeFalse(actual, $"the checkbox located by \"{by}\" was not expected to be selected");
        }
    }

    [TestMethod, Description("Can call the GetChildWebControls method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetChildWebControls()
    {
        var by = By.CssSelector("input[type='checkbox']");
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CheckboxWithLabels)
            .FindWebElements<Divider>(By.CssSelector("fieldset > div"))
            .First();

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = divider.GetChildWebControls<Checkbox>(by).First().Selected;
            Sa.ShouldBeFalse(actual, $"the checkbox located by \"{by}\" was not expected to be selected");
        }
    }

    [TestMethod, Description("Can call the GetChildWebControl method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetChildWebControlWhenEnabled()
    {
        var by = By.CssSelector("input[type='checkbox']");
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CheckboxWithLabels)
            .FindWebElements<Divider>(By.CssSelector("fieldset > div"))
            .First();

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = divider.GetChildWebControl<Checkbox>(by, waitUntilEnabled: true).Selected;
            Sa.ShouldBeFalse(actual, $"the checkbox located by \"{by}\" was not expected to be selected");
        }
    }

    [TestMethod, Description("Can call the GetChildWebControls method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetChildWebControlsWhenEnabled()
    {
        var by = By.CssSelector("input[type='checkbox']");
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CheckboxWithLabels)
            .FindWebElements<Divider>(By.CssSelector("fieldset > div"))
            .First();

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = divider.GetChildWebControls<Checkbox>(by, waitUntilEnabled: true).First().Selected;
            Sa.ShouldBeFalse(actual, $"the checkbox located by \"{by}\" was not expected to be selected");
        }
    }

    [TestMethod, Description("Can call the GetParentElement method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetParentElement()
    {
        var tbody = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, By.TagName("table"))
            .FindWebElement<Tbody>(By.TagName("tbody"));

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = tbody.GetParentElement<Table>().LocationInDom;
            var expected = table.LocationInDom;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get background-image property value from ::before pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetPropertyValueFromBeforePseudoElement()
    {
        const string expected = "smiley.gif";
        const string locator = "h2";
        const string property = "background-image";
        const string pseudoElement = "before";
        var body = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements)
            .FindWebElement<ElementBase>(By.TagName("body"));

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = body.GetPropertyValueFromPseudoElement(locator, pseudoElement, property);

            Sa.ShouldContain(actual, expected);
        }
    }

    [TestMethod, Description("Can call the GetWebControl method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebControl()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<NgCell>(out var ngCell, By.CssSelector("table > tbody > tr:last-child > td:first-child"))
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("a"), ngCell)
            .GetWebElement<NgTable>(out var table, By.TagName("table"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var linkText = hyperlink.LinkText;
            var actual = table.FindByValue(linkText)?.InnerText;
            var expected = ngCell.GetParentElement<NgRow>().InnerText;

            Sa.ShouldNotBeNull(actual!);
            Sa.ShouldBe(actual!, expected);
        }
    }

    [TestMethod, Description("Can call the GetWebControls method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebControls()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TableWithFixedHeader)
            .GetWebElement<NgHeader>(out var ngHeader, By.CssSelector("table > thead"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = ngHeader.NgHeaderValues;
            var expected = ngHeader
                .WrappedElement
                .FindElements(By.CssSelector("th"))
                .Select(hdr => hdr.Text)
                .ToList();

            Sa.ShouldNotBeSameAs(actual, expected);
        }
    }

    [TestMethod, Description("Can call the GetWebControlWhenVisible method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebControlWhenVisible()
    {
        var dataTableGrid = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ChallengingDom)
            .FindWebElement<DataTableGrid>(By.CssSelector("div.large-10.columns > table"));
        var expected = dataTableGrid
            .GetDataTableGridData()
            .ToListOfObjects<ChallengingDomTableUiModel>()
            .PickRandom()
            .ColLorem;
        var actual = FrameworkTestsView
            .FindWebElements<TableRow>(By.XPath($"//tr/td[contains(.,'{expected}')]"))
            .FirstOrDefault();

        Sa.ShouldNotBeNull(actual!, $"because the table was expected to contain a row with the text \"{expected}\"");
    }

    [TestMethod, Description("Can call the HasCssValue method from WebControlBase")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void HasCssValue()
    {
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedList)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .FindWebElements<ListItem>(By.TagName("li"), unOrderedList)
            .PickRandom();
        var value = listItem.Text;

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = listItem.ClickOnListItem().HasCssClassValue("selected");
            Sa.ShouldBeTrue(actual!, $"because the list item with value \"{value}\" should be selected!");
        }
    }

    [TestMethod, Description("Can get the attribute value used to specify a unique id for the current element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Id()
    {
        const string expected = "content";
        var by = By.Id(expected);
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ChallengingDom)
            .FindWebElement<Divider>(by);

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = divider.Id;
            Sa.ShouldBe(actual, expected, $"because the id of the element located by \"{by.Criteria}\" should be \"{expected}\"!");
        }
    }

    [TestMethod, Description("Can get the HTML content of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void InnerHtml()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var element, By.CssSelector("div[style='text-align:center']"))
            .GetWebElement<ElementBase>(out var header, By.TagName("h2"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = element.InnerHtml;
            var expected = header.Text;
            Sa.ShouldContainEquivalentOf(actual, expected, $"because the innerHtml of the element should contain the equivalent of \"{expected}\"!");
        }
    }

    [TestMethod, Description("Can get the the inner text of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void InnerText()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var element, By.CssSelector("div[style='text-align:center']"))
            .GetWebElement<ElementBase>(out var header, By.TagName("h2"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = element.InnerText;
            var expected = header.Text;
            Sa.ShouldContainEquivalentOf(actual, expected, $"because the innerHtml of the element should contain the equivalent of \"{expected}\"!");
        }
    }

    [TestMethod, Description("Can simulate a mouse click on an element by firing the element's click event")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void JScriptClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("table > tbody > tr:first-child > td:first-child > a"));
        FluentActions
            .Invoking(() => SeleniumBaseInstance.DoPageTransition(TestActions))
            .Should()
            .NotThrow();
        return;
        void TestActions() => hyperlink.JScriptClick();
    }

    [TestMethod, Description("Can get the location coordinates of this element relative to the upper-left corner of the page")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Location()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, By.TagName("table"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = table.Location;
            var expected = table.LocationInDom;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get element's position within the HTML DOM")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void LocationInDom()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, By.TagName("table"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = table.LocationInDom;
            var expected = table.Location;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get the element's position within the viewport")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void LocationInViewport()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, By.TagName("table"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = table.LocationInViewport;
            var expected = table.Location;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get the location of an element on the screen, scrolling it into view if not currently on the screen.")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void LocationOnScreenOnceScrolledIntoView()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll3)
            .GetWebElement<Button>(out var button, By.Id("button2"));
        FluentActions
            .Invoking(ScrollingActions)
            .Should()
            .NotThrow();
        return;
        void ScrollingActions()
        {
            var actual = button.LocationOnScreenOnceScrolledIntoView;
            var expected = button.Location;
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can evaluate MappedElement properties and values")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void MappedElement()
    {
        var table = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElements<TableRow>(By.CssSelector("div[style='text-align:center'] > table > tbody > tr"))
            .First();

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = table.MappedElement.GetDomProperty("textContent");
            var expected = table.TextContent;

            Sa.ShouldBe(actual!, expected);
        }
    }

    [TestMethod, Description("Can evaluate ParentElement properties and values")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ParentElement()
    {
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, By.CssSelector("div[style='text-align:center'] > table"))
            .FindWebElement<Tbody>(By.TagName("tbody"), table)
            .ParentElement;

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = parent.GetDomProperty("textContent");
            var expected = table.TextContent;
            Sa.ShouldBe(actual!, expected);
        }
    }

    [TestMethod, Description("Can resets the input state of the action executor")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ResetState()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<TextBox>(out var clickable, By.CssSelector("#clickable"));
        FluentActions.Invoking(ClickAndHoldActions)
            .Should()
            .NotThrow();
        return;
        void ClickAndHoldActions()
        {
            const string expected = "a";

            clickable.ClickAndHold(MediumQuickTimeout);
            clickable.PressKey(Keys.Shift);
            clickable.SendKeys(expected);
            clickable.ResetState();
            clickable.SendKeys(expected);

            var actual = clickable.Value;

            Sa.ShouldBe(actual[..1], expected.ToUpper());
            Sa.ShouldBe(actual.Substring(1, 1), expected);
        }
    }

    [TestMethod, Description("Can retry the specified action for the specified number of retry attempts")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void RetryWebControlBase()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            textbox.SetTextBoxValue(expected);

            var actual = textbox.TextBoxValue;
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can get a boolean value indicating whether the current element is selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Selected()
    {
        var by = By.CssSelector("input[type='checkbox']");
        var label = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CheckboxWithLabels)
            .FindWebElements<ElementBase>(By.TagName("label"))
            .PickRandom();

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var checkbox = label.GetParentElement<Divider>().GetChildWebControl<Checkbox>(by);
            var actual = checkbox.Select().Selected;

            Sa.ShouldBeTrue(actual, "the checkbox was expected to be selected");
        }
    }

    [TestMethod, Description("Can get a reference to a select element for manipulating selections of options in an HTML select element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void SelectElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .GetWebElement<SingleSelectList>(out var element, By.CssSelector("select[name=select-default]"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            element.ExposeListItems();

            var selectElement = new SelectElement(element.WrappedElement);
            var actual = selectElement.Options.Select(opt => opt.Text).ToList();
            var expected = element.GetListItems();

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can send the specified sequence of keyboard keystrokes to the browser")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void SendKeyboardShortcut()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.KeyboardShortcut)
            .GetWebElement<ElementBase>(out var body, By.TagName("body"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var color = Color.LightBlue;

            body.SendKeyboardShortcut("1");
            FrameworkTestsView
                .VerifyElementColorToBe(Sa, body, color);
        }
    }

    [TestMethod, Description("Can send the specified sequence of keyboard keystrokes to the browser")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void SendKeys()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextBox>(out var textBox, By.Name("email_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            const string email = "admin@localhost.dev";

            textBox.Clear();
            textBox.SendKeys(email);
            Sa.ShouldBeEquivalentTo(textBox.Value, email);
        }
    }

    [TestMethod, Description("Can send  the specified string value to the browser one character at a time")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void SendKeysToElementOneAtATime()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextBox>(out var textBox, By.Name("email_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = GeneralExtensions.GetNewGuidAsString();
            var actual = textBox.SendKeysToElementOneAtATime(expected, true).Value;

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can use Javascript to set the value of an element by script")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void SetValueByScript()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextInput>(out var textInput, By.Name("text_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = GeneralExtensions.GetNewGuidAsString();
            var actual = textInput.EnterValueByScript(expected).Value;

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can use Javascript to set the value of an element by script")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldExitWithoutSettingControl()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextInput>(out var textInput, By.Name("text_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = textInput.Value;
            var actual = textInput.ClickAndEnterNewValue(string.Empty).Value;
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get an object containing the height and width of this element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Size()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var header, By.TagName("h2"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = header.Size;
            var expected = header.WrappedElement.Size;
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get an object containing the height and width of this element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Style()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .GetWebElement<Table>(out var table, By.CssSelector("#myTable"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = table.Style;
            var expected = table.WrappedElement.GetDomAttribute("style");
            Sa.ShouldBeEquivalentTo(actual, expected!);
        }
    }

    [TestMethod, Description("Can get the tag name for the specified element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void TagName()
    {
        const string expected = "h2";
        var by = By.TagName(expected);
        var header = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<ElementBase>(by);

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = header.TagName;
            Sa.ShouldBe(actual, expected, $"because the tagName of the element located by \"{by.Criteria}\" should be {expected}");
        }
    }

    [TestMethod, Description("Can get the text of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Text()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var header, By.TagName("h2"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = header.Text;
            var expected = (string)header.ExecuteJavascriptOnElement("return arguments[0].textContent;");
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can get the the text content of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void TextContent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var header, By.TagName("h2"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = header.TextContent;
            var expected = (string)header.ExecuteJavascriptOnElement("return arguments[0].textContent;");
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can fire the blur event of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void TriggerBlurEvent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextInput>(out var textInput, By.Name("text_input"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = GeneralExtensions.GetNewGuidAsString();
            var actual = textInput.EnterValueByScript(expected).TextInputValue;
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can get the value of the value attribute of an element with a text field")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void Value()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextInput>(out var textInput, By.Name("text_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = GeneralExtensions.GetNewGuidAsString();
            var actual = textInput.EnterValueByScript(expected).Value;
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get the value of the value attribute of an element with a text field")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void ValuesAttribute()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextInput>(out var textInput, By.Name("text_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var value = Randomization.GenerateRandomEmailAddress();
            var expected = textInput.ValueAttribute;
            var actual = textInput.EnterValue(value).ValueAttribute;
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can programmatically delay execution for the specified time interval")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForAnimationWebControlBase()
    {
        const ApplicationTimeouts expected = ApplicationTimeouts.UltraFast;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<TextInput>(out var textInput, By.Name("text_input"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var sw = Stopwatch.StartNew();
            textInput.EnterValue(GeneralExtensions.GetNewGuidAsString()).WaitForAnimation(expected);
            sw.Stop();

            var actual = (int)sw.ElapsedMilliseconds;
            Sa.ShouldBeGreaterThanOrEqualTo(actual, expected.TimeoutToInt());
        }
    }

    [TestMethod, Description("Can programmatically wait until a required condition is met")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForNewValue()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .GetWebElement<TextArea>(out var textarea, By.CssSelector("#story"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = GeneralExtensions.GetNewGuidAsString();
            var sw = Stopwatch.StartNew();
            var actual = textarea.SetTextAreaValueByScript(expected).Value;

            sw.Stop();
            Sa.ShouldBeGreaterThan(sw.ElapsedMilliseconds, 15);
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can programmatically wait until an element is visible and enabled (clickable)")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilClickAble()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton)
            .GetWebElement<TextBox>(out var fName, By.CssSelector("#fname"))
            .GetWebElement<TextBox>(out var lName, By.CssSelector("#lname"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var fullName = new RandomNames().GetRandomFullName().Split(" ");

            fName.SendKeys(fullName.First());
            lName.SendKeys(fullName.Last());
            FrameworkTestsView
                .FindWebElement<Button>(By.CssSelector("#form_1 > button"))
                .ActionClick();
        }
    }

    [TestMethod, Description("Can programmatically wait until an element is disabled")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilDisabled()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisablesElements)
            .GetWebElement<Divider>(out var divider, By.CssSelector("div.clickable"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            divider.ClickDivider();
            divider.WaitUntilDisabled(SuperShortTimeout, UltraFastTimeout);
        }
    }

    [TestMethod, Description("Can programmatically wait until an element is displayed")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilDisplayed()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton)
            .GetWebElement<TextBox>(out var fName, By.CssSelector("#fname"))
            .GetWebElement<TextBox>(out var lName, By.CssSelector("#lname"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var fullName = new RandomNames().GetRandomFullName().Split(" ");

            fName.SendKeys(fullName.First());
            lName.SendKeys(fullName.Last());
            FrameworkTestsView
                .FindWebElement<Button>(By.CssSelector("#form_1 > button"))
                .WaitUntilDisplayed(SuperShortTimeout, UltraFastTimeout);
        }
    }

    [TestMethod, Description("Can evaluate ParentElement properties and values")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlBase, TestTrait.Selenium, TestTrait.PR)]
    public void WrappedElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var header, By.TagName("h2"));
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = header.WrappedElement.Location;
            var expected = header.Location;
            Sa.ShouldBe(actual, expected);
        }
    }
}