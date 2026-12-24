#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class SpansTests : SeleniumBaseTest
{
    [TestMethod, Description("Can locate a span element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.Spans, TestTrait.PR)]
    public void CanGetSpanElement()
    {
        Span? span = null;
        var by = new List<By>
        {
            By.CssSelector("span[style='color:blue;font-weight:bold']"),
            By.CssSelector("span[style='color:brown;font-weight:bold']")
        }.PickRandom();
        var expected = by.Criteria.HasValue("blue")
            ? "blue"
            : "brown";

        Sa.ShouldNotThrowException(() => span = TestActions());
        Sa.ShouldNotBeNull(span!);
        Sa.ShouldBeOfType(span!, typeof(Span));
        Sa.ShouldNotBeNullOrEmpty(span!.TextContent);

        var actual = span.TextContent;

        Sa.ShouldBe(actual, expected);
        return;
        Span TestActions() => FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.SpanElements)
                .FindWebElement<Span>(by);
    }

    [TestMethod, Description("Can located span elements")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.Spans, TestTrait.PR)]
    public void CanGetSpanElements()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SpanElements)
            .FindWebElements<Span>(By.CssSelector("p > span"))
            .PickRandom();

        Sa.ShouldBeOfType(actual, typeof(Span));
    }
}