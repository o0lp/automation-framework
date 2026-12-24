#nullable enable
using System.Collections.ObjectModel;

namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// web control actions
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class WebControlActions(IWebElement element, SeleniumBase autoBase) : WebControlBase(element, autoBase)
{
    #region WebControlActions

    /// <summary>
    /// Clicks the mouse on the specified element.
    /// </summary>
    /// <remarks>
    /// If the element is visible in the browser window then element is clicked using
    /// the actions class, otherwise it is clicked via Javascript</remarks>
    /// <param name="action"></param>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ActionClick(
        Action? action = null,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        WaitUntilClickAble(timeout, pollInterval);

        if (ElementIsVisibleInViewport())
        {
            var xOffset = Size.Width / 2;
            var yOffset = Size.Height / 2;

            WrappedActions
                .MoveToElement(WrappedElement, xOffset, yOffset)
                .Click(WrappedElement)
                .Build()
                .Perform();
        } else
        {
            JScriptClick();
        }

        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Wrapper for the Actions class which provides a mechanism for building
    /// advanced interactions with the browser.
    /// </summary>
    public Actions ActionsWrapper => WrappedActions;

    /// <summary>
    /// Moves the mouse to the middle of the mapped element then
    /// uses Javascript to execute a Click action to simulate a mouse click on the mapped element
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    public WebControlActions AnalogClick(bool doPageTransitionAction)
    {
        if (doPageTransitionAction)
        {
            SeleniumBaseInstance.DoPageTransition(Operation);
        } else
        {
            Operation();
        }

        return this;
        void Operation()
        {
            ScrollIntoView();

            var xOffset = Size.Width / 2;
            var yOffset = Size.Height / 2;

            WrappedActions
                .MoveToElement(WrappedElement, xOffset, yOffset)
                .Build()
                .Perform();
            JScriptClick();
        }
    }

    /// <summary>
    /// Clears the contents of the mapped element.
    /// </summary>
    /// <remarks>
    /// If this element is a text entry element, the <see cref="M:OpenQA.Selenium.IWebElement.Clear" />
    /// method will clear the value. It has no effect on other elements. Text entry elements
    /// are defined as elements with INPUT or TEXTAREA tags.
    /// </remarks>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions Clear()
    {
        MappedElement.Clear();
        return this;
    }

    /// <summary>
    /// Uses Javascript to the content of the mapped element
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClearValue()
    {
        var value = DomAttribute("value");

        if (value.IsNullOrEmpty())
        {
            return this;
        }

        ExecuteJavascriptOnElement("arguments[0].value = '';");
        return this;
    }

    /// <summary>
    /// Click this element. If the click causes a new page to load, the <see cref="M:OpenQA.Selenium.IWebElement.Click" />
    /// method will attempt to block until the page has loaded.
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public void Click(Action? action = null)
    {
        WrappedElement.Click();
        action?.Invoke();
    }

    /// <summary>
    /// Click this element.
    /// </summary>
    /// <param name="pause"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickAndHold(ApplicationTimeouts pause)
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .ClickAndHold()
            .Pause(TimeSpan.FromMilliseconds(pause.TimeoutToInt()))
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Click this element. If the click causes a new page to load, the<see cref = "M:OpenQA.Selenium.IWebElement.Click" />
    /// method will attempt to block until the page has loaded.
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickAndRelease(Action? action = null)
    {
        WrappedActions
            .Click(WrappedElement)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Click this element.
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    /// <param name="maxTimeoutMs"></param>
    /// <param name="pollIntervalMs"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickAndWaitForAnimation(
        bool doPageTransitionAction = false,
        ApplicationTimeouts maxTimeoutMs = ApplicationTimeouts.MediumShort,
        ApplicationTimeouts pollIntervalMs = ApplicationTimeouts.Fast)
    {
        var location = Location;

        WaitUntilClickAble(maxTimeoutMs, pollIntervalMs);
        AnalogClick(doPageTransitionAction);
        location.WaitForAnimation();
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified offset of the last known mouse coordinates
    /// then clicks this element.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickByOffsetFromWrappedElement(int x, int y)
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .MoveByOffset(x, y)
            .Click()
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickInTheMiddle(Action? action = null)
    {
        var x = Size.Width / 2;
        var y = Size.Height / 2;

        WrappedActions
            .MoveToElement(WrappedElement, x, y)
            .Click()
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Uses the Actions class to first move to an element, then calls JavaScript to
    /// click on the element
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickOnCell(Action? action = null)
    {
        MoveToElement();
        ExecuteJScriptClick();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Uses AnalogClick action to click on element
    /// Note: if the element is outside the 'viewport', the
    /// call to MoveToElement in the Actions workflow will fail
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickOnElement(bool doPageTransitionAction = false)
    {
        AnalogClick(doPageTransitionAction);
        return this;
    }

    /// <summary>
    /// Submits this element to the web server.
    /// </summary>
    /// <remarks>If the current element is a form, or an element within a form,
    /// then this will be submitted to the web server. If this causes the current
    /// page to change, then this method will block until the new page is loaded.</remarks>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ClickOnSubmitElement(Action? action = null)
    {
        MappedElement.Submit();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Right-clicks the mouse on the specified element.
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    /// <exception cref="StaleElementReferenceException"></exception>
    /// <exception cref="NoSuchElementException"></exception>
    /// <exception cref="Exception"></exception>
    public WebControlActions ContextClick(Action? action = null)
    {
        try
        {
            WrappedActions
                .ContextClick(WrappedElement)
                .Build()
                .Perform();
            action?.Invoke();
        } catch (StaleElementReferenceException e)
        {
            throw new StaleElementReferenceException(e.Message);
        } catch (NoSuchElementException e)
        {
            throw new NoSuchElementException(e.Message);
        } catch (Exception e)
        {
            throw new Exception(e.Message);
        }

        return this;
    }

    /// <summary>
    /// Sends a Control + Enter key combination to the current element
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ControlEnter(Action? action = null)
    {
        ActionsWrapper
            .KeyDown(Keys.Control)
            .SendKeys(Keys.Enter)
            .KeyUp(Keys.Control)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Sends a Ctrl + a ctrl +c to copy the contents of the selected control to the Windows clipboard
    /// </summary>
    /// <param name="action"></param>
    /// <param name="selectAll"></param>
    /// <param name="setCursorHome"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions CopyToClipBoard(
        Action? action = null,
        bool selectAll = true,
        bool setCursorHome = true)
    {
        if (selectAll)
        {
            SelectAll(moveToHome: setCursorHome);
        }

        WrappedActions
            .MoveToElement(WrappedElement)
            .KeyDown(_controlModifier)
            .SendKeys("c")
            .KeyUp(_controlModifier)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Simulates sending a Shift+End Delete key combination to the specified control
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions DeleteAllTextFromStart()
    {
        WrappedActions
            .Click(WrappedElement)
            .SendKeys(Keys.Home)
            .KeyDown(_shiftModifier)
            .SendKeys(Keys.End)
            .KeyUp(_shiftModifier)
            .SendKeys(Keys.Delete)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Double-clicks the mouse on the specified element.
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions DoubleClick(Action? action = null)
    {
        WrappedActions
            .DoubleClick(WrappedElement)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Simulates a double click of the mouse on the specified element. This method is used
    /// when the element does not respond to the preferred <see cref="DoubleClick"/> method
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions DoubleClickOnElement(Action? action = null)
    {
        var wrappedElement = WrappedElement;
        var xOffset = Size.Width / 2;
        var yOffset = Size.Height / 2;

        WrappedActions
            .MoveToElement(wrappedElement, xOffset, yOffset)
            .Click()
            .Click()
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Performs a drag-and-drop operation on one element to a specified offset.
    /// </summary>
    /// <param name="xOffset"></param>
    /// <param name="yOffset"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions DragByOffset(int xOffset, int yOffset = 0, Action? action = null)
    {
        WrappedActions
            .DragAndDropToOffset(WrappedElement, xOffset, yOffset)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Performs a drag-and-drop operation of one element to another located by <paramref name="byDropTarget"/>
    /// </summary>
    /// <param name="byDropTarget"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions DragTo(By byDropTarget, Action? action = null)
    {
        var lastElement = SeleniumBaseInstance.FindVisibleElement(byDropTarget);

        WrappedActions
            .DragAndDrop(WrappedElement, lastElement)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Performs a drag-and-drop operation of one element onto the <paramref name="target"/> element
    /// </summary>
    /// <param name="target"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions DragTo(WebControlBase target, Action? action = null)
    {
        Operation();
        action?.Invoke();
        return this;
        void Operation()
        {
            WrappedActions
                .DragAndDrop(WrappedElement, target.WrappedElement)
                .Build()
                .Perform();
        }
    }

    /// <summary>
    /// Uses the Actions class to first move to an element, then calls JavaScript to
    /// click on the element
    /// Note: if the element is outside the 'viewport', the
    /// call to MoveToElement in the Actions workflow will fail
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ExecuteJScriptClick(Action? action = null)
    {
        if (!ElementIsVisibleInViewport())
        {
            MoveToElementByOffset();
        }

        JScriptClick();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Use Javascript to trigger the onclick event of the current element
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions FireOnClickEvent()
    {
        var script = DomAttribute("onclick");
        ExecuteJavascriptOnElement(script);
        return this;
    }

    /// <summary>
    /// Use JavaScript to place focus on the current element
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions FocusOnControl()
    {
        ExecuteJavascriptOnElement("arguments[0].focus();");
        return this;
    }

    /// <summary>
    /// Find child elements by tag name
    /// </summary>
    /// <param name="tag"></param>
    /// <returns><see cref="ReadOnlyCollection{T}"/> collection of <see cref="IWebElement"/></returns>
    public ReadOnlyCollection<IWebElement> GetChildByTag(string tag) => WrappedElement.FindElements(By.TagName(tag));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="highlight"></param>
    /// <param name="timeoutMs"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions HighlightOrUnHighlightElement(bool highlight = true, ApplicationTimeouts? timeoutMs = null)
    {
        var jScript = highlight switch
        {
            true => "arguments[0].setAttribute('style', 'background: yellow; border: 2px solid red;');",
            _ => "arguments[0].setAttribute('style', 'border: 0px;');"
        };

        ExecuteJavascriptOnElement(jScript);

        if (timeoutMs == null)
        {
            return this;
        }

        WaitForAnimation(timeoutMs);
        return this;
    }

    /// <summary>
    /// Using the Actions class, moves the mouse to the specified element.
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions MouseOver()
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Using the Actions class, move the mouse to the specified element then performs a pause .
    /// </summary>
    /// <param name="pause"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions MouseOverAndPause(ApplicationTimeouts pause, Action? action = null)
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .Pause(TimeSpan.FromMilliseconds(pause.TimeoutToInt()))
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified element.
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="T:WebControlBase"/></returns>
    public WebControlActions MoveToAndClick(Action? action = null)
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .Click()
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Moves the mouse to the middle of the element, then clicks the mouse at the
    /// last known mouse coordinates.
    /// </summary>
    /// <param name="xOffset"></param>
    /// <param name="yOffset"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="T:WebControlBase"/></returns>
    public WebControlActions MoveToAndClickByOffset(
        int? xOffset = null,
        int? yOffset = null,
        Action? action = null)
    {
        ClickAction();
        action?.Invoke();
        return this;
        void ClickAction()
        {
            xOffset ??= Size.Width / 3;
            yOffset ??= Size.Height / 3;
            WrappedActions
                .MoveToElement(WrappedElement, xOffset!.Value, yOffset!.Value)
                .Click()
                .Build()
                .Perform();
        }
    }

    /// <summary>
    /// Moves the mouse to the specified element.
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="T:WebControlBase"/></returns>
    public WebControlActions MoveToElement(Action? action = null)
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified offset of the top-left corner of the specified element.
    /// </summary>
    /// <param name="offsetX"></param>
    /// <param name="offsetY"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="T:WebControlActions"/></returns>
    public WebControlActions MoveToElement(
        int offsetX,
        int offsetY,
        Action? action = null)
    {
        WrappedActions
            .MoveToElement(WrappedElement, offsetX, offsetY)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified offset of the last known mouse coordinates.
    /// </summary>
    /// <param name="xOffset"></param>
    /// <param name="yOffset"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="T:WebControlActions"/></returns>
    public WebControlActions MoveToElementByOffset(
        int? xOffset = null,
        int? yOffset = null,
        Action? action = null)
    {
        var x = xOffset ?? Size.Width / 2;
        var y = yOffset ?? Size.Height / 2;

        WrappedActions
            .MoveToElement(WrappedElement)
            .MoveByOffset(x, y)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified offset of the last known mouse coordinates.
    /// </summary>
    /// <param name="offsetX">The horizontal offset to which to move the mouse.</param>
    /// <param name="offsetY">The vertical offset to which to move the mouse.</param>
    /// <param name="shiftX"></param>
    /// <param name="shiftY"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="T:WebControlActions"/></returns>
    public WebControlActions MoveToElementByOffsetOfOffset(
        int offsetX,
        int offsetY,
        int shiftX,
        int shiftY,
        Action? action = null)
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .MoveByOffset(offsetX, offsetY)
            .MoveByOffset(shiftX, shiftY)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Moves the cursor to the end of the length of an element such as a textbox by using
    /// the Actions class to send the End key to the
    /// current element
    /// </summary>
    /// <returns>A self-reference to <see cref="T:WebControlActions"/></returns>
    public WebControlActions MoveToEnd()
    {
        ActionsWrapper
            .SendKeys(WrappedElement, Keys.End)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Move the mouse from the upper left corner of the current viewport by the provided offset
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public void MoveToLocation(int x, int y)
    {
        WrappedActions
            .MoveToLocation(x, y)
            .Build()
            .Perform();
    }

    /// <summary>
    /// native click using javascript
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    protected void NativeClick(bool doPageTransitionAction = false)
    {
        if (doPageTransitionAction)
        {
            SeleniumBaseInstance.DoPageTransition(Operation);
        } else
        {
            Operation();
        }

        return;
        void Operation() => ExecuteJScriptClick();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns>A self-reference to <see cref="T:WebControlActions"/></returns>
    public WebControlActions PageDown()
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .KeyDown(Keys.Control)
            .SendKeys(Keys.End)
            .KeyUp(Keys.Control)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Returns cursor to the beginning/top of the current page. Alternately, when the cursor is positioned in a
    /// content-editable control (ex textarea), this will return the cursor to the beginning of the first line
    /// in the control
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions PageHome()
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .KeyDown(Keys.Control)
            .SendKeys(Keys.Home)
            .KeyUp(Keys.Control)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Use the Actions class to send a Ctrl + V key combination to paste a value from
    /// the clip board to the specified control
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public WebControlActions PasteValueFromClipboard()
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .Click()
            .KeyDown(_controlModifier)
            .SendKeys("v")
            .KeyUp(_controlModifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Clicks and holds the mouse button down on the specified element.
    /// </summary>
    /// <param name="theKey"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions PressKey(string theKey)
    {
        WrappedActions
            .ClickAndHold(WrappedElement)
            .KeyDown(theKey)
            .Perform();
        return this;
    }

    /// <summary>
    /// Clicks on the left arrow key
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions PressLeftArrowKey()
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .SendKeys(Keys.Left)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Clicks on the right arrow key
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions PressRightArrowKey()
    {
        WrappedActions
            .MoveToElement(WrappedElement)
            .SendKeys(Keys.Right)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Sends a modifier key up message to the browser.
    /// </summary>
    /// <param name="theKey"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ReleaseKey(string theKey)
    {
        WrappedActions
            .ClickAndHold(WrappedElement)
            .KeyUp(theKey)
            .Perform();
        return this;
    }

    /// <summary>
    /// Scrolls element into the visible area of the browser window
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ScrollIntoView(
        bool waitUntilVisibleInViewport = false,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        if (ElementIsVisibleInViewport())
        {
            return this;
        }

        ExecuteJavascriptOnElement("arguments[0].scrollIntoView({ behavior: \"smooth\", block: \"end\" });");
        WaitForAnimation(SuperFastTimeoutMs);
        if (waitUntilVisibleInViewport)
        {
            SeleniumBaseInstance.WaitFor(_ => ElementIsVisibleInViewport(), timeout, pollInterval);
        }

        MoveToElement();
        return this;
    }

    /// <summary>
    /// Use Javascript to slide a horizontal scrollbar/slider to the left-most position
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ScrollLeft()
    {
        ExecuteJavascriptOnElement("arguments[0].scrollLeft = arguments[0].left");
        return this;
    }

    /// <summary>
    /// Use Javascript to slide a horizontal scrollbar/slider to the right-most position
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ScrollRight()
    {
        ExecuteJavascriptOnElement("arguments[0].scrollLeft = arguments[0].offsetWidth");
        return this;
    }

    /// <summary>
    /// Scrolls element to the right edge of the visible browser window
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ScrollToEdgeOfPage(
        bool waitUntilVisibleInViewport = true,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        ExecuteJavascriptOnElement("arguments[0].scrollLeft = arguments[0].offsetWidth");
        if (!waitUntilVisibleInViewport)
        {
            return this;
        }

        SeleniumBaseInstance.WaitFor(_ => ElementIsVisibleInViewport(), timeout, pollInterval);
        return this;
    }

    /// <summary>
    /// Scrolls to the end of visible browser window
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ScrollToEndOfPage(
        bool waitUntilVisibleInViewport = true,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        ExecuteJavascriptOnElement("window.scrollTo(0,document.body.scrollHeight);");
        if (!waitUntilVisibleInViewport)
        {
            return this;
        }

        SeleniumBaseInstance.WaitFor(_ => ElementIsVisibleInViewport(), timeout, pollInterval);
        return this;
    }

    /// <summary>
    /// Scrolls the document to the top left of the visible browser window
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ScrollToTopOfPage(
        bool waitUntilVisibleInViewport = true,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        ExecuteJavascriptOnElement("window.scrollTo(0, 0);");
        if (!waitUntilVisibleInViewport)
        {
            return this;
        }

        SeleniumBaseInstance.WaitFor(_ => ElementIsVisibleInViewport(), timeout, pollInterval);
        return this;
    }

    /// <summary>
    /// Uses the Actions class to select all content by simulating the input of a Ctrl+a keyboard combination
    /// </summary>
    /// <param name="action"></param>
    /// <param name="moveToHome"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions SelectAll(Action? action = null, bool moveToHome = true)
    {
        var actions = WrappedActions
            .MoveToElement(WrappedElement)
            .Click();

        if (moveToHome)
        {
            actions.SendKeys(Keys.Home);
        }

        actions
            .KeyDown(_controlModifier)
            .SendKeys("a")
            .KeyUp(_controlModifier)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Uses the Actions class to send the ESC key to the current element
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions SendEscapeKeyToWindow()
    {
        WrappedActions
            .SendKeys(Keys.Escape)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Uses Javascript to set the value, then waits for the new value to be visible
    /// </summary>
    /// <param name="value"></param>
    /// <param name="triggerOnBlurEvent"></param>
    /// <param name="sendEnterKey"></param>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    protected WebControlActions SetValueAction(
        string value,
        bool triggerOnBlurEvent = true,
        bool sendEnterKey = true,
        Action? action = null)
    {
        SetValueByScript(value, triggerOnBlurEvent);
        if (sendEnterKey)
        {
            SendKeys(Keys.Enter);
        }

        WaitForNewValue(value);
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Uses the Actions class to send a Shift+left mouse click to the current element
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ShiftClick()
    {
        ActionsWrapper
            .MoveToElement(WrappedElement)
            .KeyDown(_shiftModifier)
            .Click()
            .KeyUp(_shiftModifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Uses the Actions class to send a Shift+left mouse click to a hyperlink which in turn
    /// opens the linked page in a new window, then switches to the new window
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions ShiftClickToOpenNewWindow()
    {
        var current = WebDriver.CurrentWindowHandle;

        ActionsWrapper
            .MoveToElement(WrappedElement)
            .KeyDown(_shiftModifier)
            .Click()
            .KeyUp(_shiftModifier)
            .Build()
            .Perform();
        var handles = WebDriver.WindowHandles.Except([current]).ToList();

        if (!handles.IsNotEmpty())
        {
            WebDriver.SwitchTo().Window(handles.Last());
        }

        return this;
    }

    /// <summary>
    /// As Selenium cannot perform scrolling actions directly, javascript be used to call the element interface's
    /// scrollIntoView() method is called to scroll the element's ancestor containers so that the element on
    /// which scrollIntoView() is called is visible to the user.
    /// </summary>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions SmoothlyScrollIntoView()
    {
        ExecuteJavascriptOnElement("arguments[0].scrollIntoView(true);");
        return this;
    }

    /// <summary>
    /// Uses javascript to simulate a left mouse click on the current element
    /// </summary>
    /// <param name="action"></param>
    /// <returns>A self-reference to <see cref="WebControlActions"/></returns>
    public WebControlActions TriggerMouseClickEvent(Action? action = null)
    {
        const string script = "var evt = document.createEvent('MouseEvents'); " +
                              "evt.initMouseEvent('click', true, true, window, 0, 0, 0, 0, 0, false, false, false, false, 0, null); " +
                              "arguments[0].dispatchEvent(evt);";
        ExecuteJavascriptOnElement(script);
        action?.Invoke();
        return this;
    }

    private Actions WrappedActions => new(WebDriver.WrappedDriver);

    private readonly string _controlModifier = Keys.Control;
    private readonly string _shiftModifier = Keys.Shift;

    #endregion
}
