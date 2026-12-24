using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
public sealed class FrameActionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Should be able to click on an element in a frame that is out of view")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Frames, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickElementInFrameThatIsOutOfView()
    {
        try
        {
            var element = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithFrameOutOfView)
                .SwitchToFrame("frame")
                .FindWebElements<Checkbox>(By.Name("checkbox"))
                .First();

            element.Select();
            Sa.ShouldBeTrue(element.Selected, "the element is expected to be selected");
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }
}