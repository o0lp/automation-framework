#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Domain.Axe;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class TabOrderTests : SeleniumBaseTest
{
    private static readonly By FirstName = By.Id("fname");
    private static readonly By LastName = By.Id("lname");
    private static readonly By Email = By.Id("email");

    [TestMethod, Description("Browser Tab traversal matches the declared contact form focus sequence.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void TabOrderMatchesDeclaredFocusSequence()
    {
        OpenContactForm();

        var result = new TabOrderTester(WebDriver).Test(ContactFormFocusTargets());

        Sa.ShouldBeTrue(result.Passed, $"the declared contact form focus sequence should match browser traversal. {result.FailureMessage}");
        Sa.ShouldBe(result.Transitions.Count, 3, "one transition should be recorded for each declared focus target");
    }

    [TestMethod, Description("Shift+Tab traversal walks the declared contact form focus sequence in reverse.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void TabOrderReverseDirectionMatchesDeclaredFocusSequence()
    {
        OpenContactForm();

        var options = new TabOrderOptions { Direction = FocusNavigationDirection.Reverse };
        var result = new TabOrderTester(WebDriver, options).Test(ContactFormFocusTargets());

        Sa.ShouldBeTrue(result.Passed, $"reverse traversal should match the declared sequence in reverse. {result.FailureMessage}");
        Sa.ShouldBe(result.Transitions[0].ExpectedTarget, "Email", "reverse traversal should start at the last declared focus target");
    }

    [TestMethod, Description("An incorrect declared tab order is reported as a failed transition.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void TabOrderIncorrectDeclaredSequenceReportsFailure()
    {
        OpenContactForm();

        var result = new TabOrderTester(WebDriver).Test(
        [
            new FocusTarget { Name = "First Name", Locator = FirstName },
            new FocusTarget { Name = "Email", Locator = Email },
            new FocusTarget { Name = "Last Name", Locator = LastName }
        ]);

        Sa.ShouldBeFalse(result.Passed, "the declared sequence does not match the browser focus order");
        Sa.ShouldContain(result.FailureMessage!, "Email", "the failure message should identify the expected target that never received focus");
    }

    [TestMethod, Description("Undeclared focus targets are tolerated when MaximumUnexpectedElements allows them.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void TabOrderToleratesConfiguredNumberOfUnexpectedElements()
    {
        OpenContactForm();

        var skippedTargets = new List<FocusTarget>
        {
            new() { Name = "First Name", Locator = FirstName },
            new() { Name = "Email", Locator = Email }
        };

        var strictResult = new TabOrderTester(WebDriver).Test(skippedTargets);

        strictResult.Passed.Should().BeFalse(
            "the default MaximumUnexpectedElements of zero should fail on the undeclared Last Name control");

        OpenContactForm();

        var tolerantOptions = new TabOrderOptions { MaximumUnexpectedElements = 1 };
        var tolerantResult = new TabOrderTester(WebDriver, tolerantOptions).Test(skippedTargets);

        Sa.ShouldBeTrue(tolerantResult.Passed, $"one undeclared focus target should be tolerated. {tolerantResult.FailureMessage}");
    }

    [TestMethod, Description("Focus wrap testing reports the observed transition between two declared targets.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility, TestTrait.Elements, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void TestFocusWrapReportsObservedTransition()
    {
        OpenContactForm();

        var transition = new TabOrderTester(WebDriver).TestFocusWrap(
            new FocusTarget { Name = "First Name", Locator = FirstName },
            new FocusTarget { Name = "Last Name", Locator = LastName });

        Sa.ShouldBeTrue(transition.Passed, $"Tab should move focus from First Name to Last Name. {transition.FailureReason}");
        Sa.ShouldBe(transition.ExpectedTarget, "Last Name", "the reported expected target should match the requested wrap destination");
    }

    private void OpenContactForm() =>
        FrameworkTestsView.OpenAvailablePage(AvailablePageLinks.ContactForm);

    private static List<FocusTarget> ContactFormFocusTargets() =>
    [
        new() { Name = "First Name", Locator = FirstName },
        new() { Name = "Last Name", Locator = LastName },
        new() { Name = "Email", Locator = Email }
    ];
}
