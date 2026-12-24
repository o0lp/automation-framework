#nullable enable

namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// Exercises the browser's actual Tab or Shift+Tab traversal and compares
/// the observed focus targets with an application-defined expected sequence.
/// </summary>
/// <remarks>
/// <para>
/// Tab-order accessibility cannot be completely determined by automation
/// alone. Automation can observe objective browser behavior, such as where
/// focus moves after Tab or Shift+Tab, whether focus becomes stuck, whether
/// an unexpected element receives focus, or whether an application-defined
/// dialog focus cycle behaves as expected. It cannot, without application
/// context, determine whether that sequence preserves the meaning and
/// operability of the user workflow.
/// </para>
/// <para>
/// WCAG 2.4.3 Focus Order requires sequential focus navigation to preserve
/// meaning and operability. There is not necessarily one universal valid
/// sequence. Application state, dynamically revealed controls, dialogs,
/// menus, and other interactions can legitimately change the sequence that
/// is meaningful to the user. A generic algorithm therefore should not infer
/// correctness from DOM order, screen position, X/Y coordinates, or the
/// presence of tabindex alone.
/// </para>
/// <para>
/// This class deliberately separates those responsibilities: the consuming
/// application defines the expected focus sequence through
/// <see cref="FocusTarget"/> instances, and this tester verifies that the
/// browser actually follows that declared sequence. In other words, the
/// library automates focus traversal while the consuming application defines
/// focus correctness.
/// </para>
/// <para>
/// A successful result means that the observed keyboard traversal matched
/// the application's declared expectation. It does not independently prove
/// that the declared expectation satisfies WCAG 2.4.3. The application team
/// or accessibility reviewer remains responsible for defining an expected
/// sequence that preserves meaning and operability for the workflow being
/// tested.
/// </para>
/// <para>
/// Automated accessibility tools such as axe-core should be used for
/// programmatically detectable rules, while tests based on this class are
/// appropriate for application-specific keyboard behavior. Manual
/// accessibility review may still be necessary where determining whether a
/// focus sequence is meaningful requires human judgment.
/// </para>
/// </remarks>
public sealed class TabOrderTester
{
    private readonly EventFiringWebDriver _driver;
    private readonly TabOrderOptions _options;

    /// <summary>
    /// Creates a tester that validates browser keyboard focus traversal.
    /// </summary>
    /// <param name="driver">WebDriver used to read and move browser focus.</param>
    /// <param name="options">Optional traversal and diagnostics options.</param>
    public TabOrderTester(EventFiringWebDriver driver, TabOrderOptions? options = null)
    {
        _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        _options = options ?? new TabOrderOptions();

        _options.Validate(nameof(options));
    }

    /// <summary>
    /// Tests the configured direction using the supplied application-defined sequence.
    /// </summary>
    public TabOrderResult Test(IReadOnlyCollection<FocusTarget> focusTargets)
    {
        ArgumentNullException.ThrowIfNull(focusTargets);

        var includedTargets = focusTargets
            .Where(target => target.IsIncluded(_driver))
            .ToList();

        if (includedTargets.Count < 2)
        {
            throw new ArgumentException(
                "At least two included focus targets are required.",
                nameof(focusTargets));
        }

        if (_options.Direction == FocusNavigationDirection.Reverse)
        {
            includedTargets.Reverse();
        }

        var result = new TabOrderResult();
        var firstTarget = includedTargets[0];
        var firstElement = FindUsableElement(firstTarget);

        if (_options.InitializeFocus)
        {
            InitializeFocus(firstElement);
        }

        var activeElement = _driver.SwitchTo().ActiveElement();
        var initialDescription = Describe(activeElement);

        if (!IsSameElement(firstElement, activeElement))
        {
            result.Add(new FocusTransition(
                Step: 1,
                ExpectedTarget: firstTarget.Name,
                PreviousElement: "<initial-focus>",
                ActualElement: initialDescription,
                Passed: false,
                FailureReason:
                    $"Expected initial focus on '{firstTarget.Name}' using locator " +
                    $"'{firstTarget.Locator}', but focus was on '{initialDescription}'."));

            return result;
        }

        if (!ValidateTarget(firstTarget, activeElement, out var initialValidationError))
        {
            result.Add(new FocusTransition(
                Step: 1,
                ExpectedTarget: firstTarget.Name,
                PreviousElement: "<initial-focus>",
                ActualElement: initialDescription,
                Passed: false,
                FailureReason: initialValidationError));

            return result;
        }

        result.Add(new FocusTransition(
            Step: 1,
            ExpectedTarget: firstTarget.Name,
            PreviousElement: "<initial-focus>",
            ActualElement: initialDescription,
            Passed: true));

        for (var index = 1; index < includedTargets.Count; index++)
        {
            var previousElement = _driver.SwitchTo().ActiveElement();
            var transition = NavigateToExpectedTarget(
                step: index + 1,
                previousElement,
                includedTargets[index]);

            result.Add(transition);

            if (!transition.Passed)
            {
                break;
            }
        }

        return result;
    }

    /// <summary>
    /// Verifies one focus-cycle boundary, such as wrapping from the final control in a modal dialog
    /// to its first control, or from the first control to the final control with Shift+Tab.
    /// </summary>
    public FocusTransition TestFocusWrap(FocusTarget fromTarget, FocusTarget expectedTarget)
    {
        ArgumentNullException.ThrowIfNull(fromTarget);
        ArgumentNullException.ThrowIfNull(expectedTarget);

        var fromElement = FindUsableElement(fromTarget);

        if (_options.InitializeFocus)
        {
            InitializeFocus(fromElement);
        }

        var startingElement = _driver.SwitchTo().ActiveElement();
        var previousDescription = Describe(startingElement);

        if (!IsSameElement(fromElement, startingElement))
        {
            return new FocusTransition(
                Step: 1,
                ExpectedTarget: expectedTarget.Name,
                PreviousElement: previousDescription,
                ActualElement: previousDescription,
                Passed: false,
                FailureReason:
                    $"Expected focus to start on '{fromTarget.Name}' using locator " +
                    $"'{fromTarget.Locator}', but focus was on '{previousDescription}'.");
        }

        Navigate();
        _options.AfterNavigation?.Invoke(_driver);

        IWebElement actualElement;

        try
        {
            actualElement = WaitForFocusChange(fromElement);
        } catch (WebDriverTimeoutException exception)
        {
            return new FocusTransition(
                Step: 1,
                ExpectedTarget: expectedTarget.Name,
                PreviousElement: previousDescription,
                ActualElement: previousDescription,
                Passed: false,
                FailureReason: exception.Message);
        }

        var expectedElement = FindUsableElement(expectedTarget);
        var actualDescription = Describe(actualElement);

        if (!IsSameElement(expectedElement, actualElement))
        {
            return new FocusTransition(
                Step: 1,
                ExpectedTarget: expectedTarget.Name,
                PreviousElement: previousDescription,
                ActualElement: actualDescription,
                Passed: false,
                FailureReason:
                    $"Expected focus to wrap to '{expectedTarget.Name}' using locator " +
                    $"'{expectedTarget.Locator}', but focus moved to '{actualDescription}'.");
        }

        if (!ValidateTarget(expectedTarget, actualElement, out var validationError))
        {
            return new FocusTransition(
                Step: 1,
                ExpectedTarget: expectedTarget.Name,
                PreviousElement: previousDescription,
                ActualElement: actualDescription,
                Passed: false,
                FailureReason: validationError);
        }

        return new FocusTransition(
            Step: 1,
            ExpectedTarget: expectedTarget.Name,
            PreviousElement: previousDescription,
            ActualElement: actualDescription,
            Passed: true);
    }

    private FocusTransition NavigateToExpectedTarget(
        int step,
        IWebElement previousElement,
        FocusTarget expectedTarget)
    {
        var previousDescription = Describe(previousElement);
        var unexpectedElements = new List<string>();
        var unexpectedCount = 0;
        while (true)
        {
            Navigate();
            _options.AfterNavigation?.Invoke(_driver);

            IWebElement actualElement;

            try
            {
                actualElement = WaitForFocusChange(previousElement);
            } catch (WebDriverTimeoutException exception)
            {
                return new FocusTransition(
                    Step: step,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: Describe(_driver.SwitchTo().ActiveElement()),
                    Passed: false,
                    FailureReason: exception.Message,
                    UnexpectedElements: unexpectedElements);
            }

            var actualDescription = Describe(actualElement);
            var expectedElement = FindUsableElement(expectedTarget);

            if (IsSameElement(expectedElement, actualElement))
            {
                if (!ValidateTarget(expectedTarget, actualElement, out var validationError))
                {
                    return new FocusTransition(
                        Step: step,
                        ExpectedTarget: expectedTarget.Name,
                        PreviousElement: previousDescription,
                        ActualElement: actualDescription,
                        Passed: false,
                        FailureReason: validationError,
                        UnexpectedElements: unexpectedElements);
                }

                return new FocusTransition(
                    Step: step,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: actualDescription,
                    Passed: true,
                    UnexpectedElements: unexpectedElements);
            }

            unexpectedElements.Add(actualDescription);
            unexpectedCount++;

            if (unexpectedCount > _options.MaximumUnexpectedElements)
            {
                return new FocusTransition(
                    Step: step,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: actualDescription,
                    Passed: false,
                    FailureReason:
                        $"Expected focus on '{expectedTarget.Name}' using locator " +
                        $"'{expectedTarget.Locator}', but encountered " +
                        $"'{string.Join(" -> ", unexpectedElements)}'.",
                    UnexpectedElements: unexpectedElements);
            }

            previousElement = actualElement;
            previousDescription = actualDescription;
        }
    }

    private IWebElement FindUsableElement(FocusTarget target)
    {
        var wait = CreateWait(_options.ElementTimeout);

        try
        {
            return wait.Until(driver =>
            {
                var element = driver.FindElement(target.Locator);
                return element is { Displayed: true, Enabled: true } ? element : null;
            });
        } catch (WebDriverTimeoutException exception)
        {
            throw new WebDriverTimeoutException(
                $"Focus target '{target.Name}' using locator '{target.Locator}' " +
                "did not become visible and enabled.",
                exception);
        }
    }

    private IWebElement WaitForFocusChange(IWebElement previousElement)
    {
        var wait = CreateWait(_options.FocusTimeout);

        try
        {
            return wait.Until(driver =>
            {
                var activeElement = driver.SwitchTo().ActiveElement();
                return !IsSameElement(previousElement, activeElement) ? activeElement : null;
            });
        } catch (WebDriverTimeoutException exception)
        {
            throw new WebDriverTimeoutException(
                $"Focus did not move from '{Describe(previousElement)}' after " +
                $"{_options.Direction} keyboard navigation.",
                exception);
        }
    }

    private void InitializeFocus(IWebElement element)
    {
        if (_options.FocusInitializer is not null)
        {
            _options.FocusInitializer(_driver, element);
        } else
        {
            if (_driver is not IJavaScriptExecutor javaScript)
            {
                throw new NotSupportedException(
                    "The WebDriver must support JavaScript execution, or " +
                    "TabOrderOptions.FocusInitializer must be provided.");
            }

            javaScript.ExecuteScript(
                "arguments[0].focus({ preventScroll: true });",
                element);
        }

        var activeElement = _driver.SwitchTo().ActiveElement();

        if (!IsSameElement(element, activeElement))
        {
            throw new InvalidOperationException(
                $"Unable to establish focus on '{Describe(element)}'. " +
                $"The active element is '{Describe(activeElement)}'.");
        }
    }

    private void Navigate()
    {
        if (_options.Navigate is not null)
        {
            _options.Navigate(_driver, _options.Direction);
            return;
        }

        var actions = new Actions(_driver);

        if (_options.Direction == FocusNavigationDirection.Forward)
        {
            actions.SendKeys(Keys.Tab).Perform();
            return;
        }

        actions
            .KeyDown(Keys.Shift)
            .SendKeys(Keys.Tab)
            .KeyUp(Keys.Shift)
            .Perform();
    }

    private bool ValidateTarget(
        FocusTarget target,
        IWebElement actualElement,
        out string? error)
    {
        if (target.Validate is null || target.Validate(_driver, actualElement))
        {
            error = null;
            return true;
        }

        error = target.ValidationFailureMessage ??
                $"Application validation failed for focus target '{target.Name}'.";

        return false;
    }

    private WebDriverWait CreateWait(TimeSpan timeout)
    {
        var wait = new WebDriverWait(_driver, timeout)
        {
            PollingInterval = _options.PollingInterval
        };

        wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException));

        return wait;
    }

    private bool IsSameElement(IWebElement expected, IWebElement actual) =>
        _options.ElementsAreEqual(expected, actual);

    private string Describe(IWebElement element) =>
        _options.DescribeElement(element);
}
