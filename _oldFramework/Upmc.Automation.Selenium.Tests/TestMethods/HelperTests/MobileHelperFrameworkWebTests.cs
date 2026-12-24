using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class MobileHelperTests : SeleniumBaseTest
{
    [TestMethod, Description("Can compare images to determine if any differences exists")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.MobileHelper, TestTrait.Selenium, TestTrait.PR)]
    public void ImageBitByBitComparison()
    {
        const string original = @"\assets\html\images\banner.gif";
        const string resized = @"\assets\html\images\banner_resized.jpg";
        var actual = false;
        var firstFile = Directory.GetCurrentDirectory().CombineWith(original, string.Empty);
        var firstImage = Image.FromFile(firstFile);
        var nextFile = Directory.GetCurrentDirectory().CombineWith(resized, string.Empty);
        var nextImage = Image.FromFile(nextFile);

        Sa.ShouldNotThrowException(TestActions);
        this.WriteEvent(LogEventType.Information, $"Result: {actual}");
        return;
        void TestActions() => actual = new MobileHelper().ImageBitByBitComparison(firstImage, nextImage);
    }

    [TestMethod, Description("Can use RandomEx to get a random true/false value")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.MobileHelper, TestTrait.Selenium, TestTrait.PR)]
    public void ScrollScreen()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<SingleSelectList>(By.Id("sel_1"));

        select.ExposeListItems();
        Sa.ShouldNotThrowException(() => new MobileHelper().ScrollScreen("up", WebDriver));
    }
}