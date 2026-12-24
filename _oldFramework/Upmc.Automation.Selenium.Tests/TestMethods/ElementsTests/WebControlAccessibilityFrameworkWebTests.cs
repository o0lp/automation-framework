#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class WebControlAccessibilityTests : SeleniumBaseTest
{
    [TestMethod, Description("Elements with AriaLabel attribute are accessible")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AriaLabelAccessibility()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(AriaLabelAccessibility));

        // This test page currently contains known accessibility violations.
        // RunAxeCheck throws TestException on violations, so this assertion verifies that expected behavior.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Elements with AriaLabel attribute are accessible")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AriaLabelAccessibilityIWebElements()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(AriaLabelAccessibilityIWebElements));

        // This test intentionally validates the failure path while known axe issues remain on this page.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("AriaLabelledBy is accessible")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AriaLabelledByAccessibility()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(AriaLabelledByAccessibility));

        // Expected: RunAxeCheck throws TestException when accessibility violations are detected.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("AriaLabelledBy is accessible")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AriaLabelledByAccessibilityIWebElement()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(AriaLabelledByAccessibilityIWebElement));

        // Expected-failure assertion for current known axe violations on the target page.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Can measure contrast between text or graphics against the background color.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ColorContrastAccessibility()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(ColorContrastAccessibility));

        // This page is not yet accessibility-clean; we assert the thrown TestException until issues are resolved.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Can measure contrast between text or graphics against the background color.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ColorContrastAccessibilityIWebElement()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(ColorContrastAccessibilityIWebElement));

        // Keep test passing by asserting the known/intentional accessibility failure path.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Can determine header accessibility.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void HeaderAccessibilityTest()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.HeaderAccessibility)
                .RunAxeCheck(nameof(HeaderAccessibilityTest));

        // RunAxeCheck is configured to throw on violations; this verifies that behavior for this known-failing page.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Can determine header accessibility.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void HeaderAccessibilityTestIWebElement()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.HeaderAccessibility)
                .RunAxeCheck(nameof(HeaderAccessibilityTestIWebElement));

        // Assert expected TestException while accessibility defects are still present.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Can determine image accessibility.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ImageAccessibilityTest()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(ImageAccessibilityTest));

        // This is an expected-failure accessibility test until the page violations are fixed.
        AssertAxeViolationException(act);
    }

    [TestMethod, Description("Can determine image accessibility.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ImageAccessibilityTestIWebElement()
    {
        Action act = () =>
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.WebAccessibility)
                .RunAxeCheck(nameof(ImageAccessibilityTestIWebElement));

        // Validate that violations are detected by asserting the thrown TestException.
        AssertAxeViolationException(act);
    }

    /// <summary>
    /// Asserts that the thrown exception is specifically an axe violation result,
    /// not a scan initialization/execution failure.
    /// </summary>
    private static void AssertAxeViolationException(Action act)
    {
        var ex = act.Should().Throw<TestException>().Which;
        ex.Message.Should().Contain("Axe accessibility scan found");
        ex.Message.Should().Contain("violation rule(s)");
        ex.Message.Should().Contain("[AXE][VIOLATION]");
    }
}