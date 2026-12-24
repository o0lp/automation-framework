using System.ComponentModel;

namespace Upmc.Automation.Selenium.Tests.TestEnumerations;

/// <summary>
/// Specifies the expected results and their descriptions for UI automation tests.
/// </summary>
public enum ExpectedResults
{
    /// <summary>Expected result for the actual XHTML page.</summary>
    [Description("Actual XHTML Page")] ActualXhtmlPage,
    /// <summary>Expected result for an inline element.</summary>
    [Description("An inline element")] AnInlineElement,
    /// <summary>Expected result for the Available Pages Index page.</summary>
    [Description("Available Pages Index")] AvailablePagesIndex,
    /// <summary>Expected result for the Available Pages Table page.</summary>
    [Description("Available Pages Table")] AvailablePagesTable,
    /// <summary>Expected result for the Basic Mouse Interface Test.</summary>
    [Description("BasicMouseInterfaceTest")] BasicMouseInterfaceTest,
    /// <summary>Expected result for a changed value.</summary>
    [Description("Changed")] Changed,
    /// <summary>Expected result for a click action.</summary>
    [Description("click")] Click,
    /// <summary>Expected result for a clicked action.</summary>
    [Description("Clicked")] Clicked,
    /// <summary>Expected result for a successful click.</summary>
    [Description("Clicked Successfully!")] ClickedSuccessfully,
    /// <summary>Expected result for multiple clicks.</summary>
    [Description("clicks")] Clicks,
    /// <summary>Expected result for a context click.</summary>
    [Description("ContextClicked")] ContextClicked,
    /// <summary>Expected result for a context dash click.</summary>
    [Description("context-clicked")] ContextDashClicked,
    /// <summary>Expected result for a double click.</summary>
    [Description("DoubleClicked")] DoubleClicked,
    /// <summary>Expected result for a dropped action.</summary>
    [Description("Dropped!")] Dropped,
    /// <summary>Expected result for Hello WebDriver page.</summary>
    [Description("Hello WebDriver")] HelloWebDriver,
    /// <summary>Expected result for a true value.</summary>
    [Description("true")] IsTrue,
    /// <summary>Expected result for Item 1.</summary>
    [Description("Item 1")] Item1,
    /// <summary>Expected result for the Login Form page.</summary>
    [Description("Login Form")] LoginForm,
    /// <summary>Expected result for a mouse double click event.</summary>
    [Description("double-clicked")] MouseDoubleClickEvent,
    /// <summary>Expected result for a mouse down event.</summary>
    [Description("mousedown")] MouseDownEvent,
    /// <summary>Expected result for a mouse dropped event.</summary>
    [Description("dropped")] MouseDroppedEvent,
    /// <summary>Expected result for a mouse move event.</summary>
    [Description("mousemove")] MouseMoveEvent,
    /// <summary>Expected result for a mouse hovered event.</summary>
    [Description("hovered")] MouseHoveredEvent,
    /// <summary>Expected result for a mouse over event.</summary>
    [Description("mouseover")] MouseOverEvent,
    /// <summary>Expected result for a mouse up event.</summary>
    [Description("mouseup")] MouseUpEvent,
    /// <summary>Expected result for an out of bounds exception.</summary>
    [Description("Moving to element outside of the view port throws an exception with spec-compliant driver")] OutOfBoundsException,
    /// <summary>Expected result for nothing happened.</summary>
    [Description("Nothing happened")] NothingHappened,
    /// <summary>Expected result for no info.</summary>
    [Description("no info")] NoInfo,
    /// <summary>Expected result for a successful submission.</summary>
    [Description("Submitted Successfully!")] SubmittedSuccessfully,
    /// <summary>Expected result for Target Page 1.</summary>
    [Description("Target Page 1")] TargetPage1,
    /// <summary>Expected result for Target Page 2.</summary>
    [Description("Target Page 2")] TargetPage2,
    /// <summary>Expected result for Target Page 3.</summary>
    [Description("Target Page 3")] TargetPage3,
    /// <summary>Expected result for the Test Mouse page.</summary>
    [Description("test mouse")] TestMouse,
    /// <summary>Expected result for the We Arrive Here page.</summary>
    [Description("We Arrive Here")] WeArriveHere,
    /// <summary>Expected result for the XHTML Test Page.</summary>
    [Description("XHTML Test Page")] XhtmlTestPage,
    /// <summary>Expected result for a successful login.</summary>
    [Description("You have successfully logged in.")] YouHaveSuccessfullyLoggedIn,
}