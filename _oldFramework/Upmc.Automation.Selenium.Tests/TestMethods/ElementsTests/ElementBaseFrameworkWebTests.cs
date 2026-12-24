using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class ElementBaseTests : SeleniumBaseTest
{
    [TestMethod, Description("Can instantiate a WebControl of the type ElementBase")]
    [TestCategory<TestTrait>(TestTrait.ElementBase, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebElements)]
    public void CanInstantiateWebControlOfTypeElementBase()
    {
        ElementBase actual = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable);
        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeAssignableTo<ElementBase>(actual);
        return;
        void TestActions() => actual = FrameworkTestsView.FindWebElement<ElementBase>(By.CssSelector("table > tbody"));
    }
};