namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// checkbox web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public sealed class Checkbox(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="checkByScript"></param>
    /// <returns></returns>
    public Checkbox Check(bool checkByScript = false)
    {
        if (checkByScript)
        {
            JsCheckUncheck(true);
        } else
        {
            CheckUncheck(true);
        }

        return this;
    }

    /// <summary>
    /// Query the 'Selected' property value indicating whether the element is selected (checked).
    /// </summary>
    public bool Checked => MappedElement.Selected;

    /// <summary>
    ///  Gets a value indicating whether the element is selected.
    /// </summary>
    /// <returns><see cref="bool"/></returns>
    public bool CheckboxIsSelected()
    {
        ScrollIntoView();
        return MappedElement.Selected;
    }

    /// <summary>
    /// Moves the mouse to the specified Checkbox element.
    /// </summary>
    /// <returns><see cref="Checkbox"/></returns>
    public Checkbox MoveToCheckbox()
    {
        MoveToElement();
        return this;
    }

    /// <summary>
    /// Selects or unselects the specified Checkbox based on the value of the
    /// <paramref name="check"/> paraemter. if the <paramref name="checkByScript"/> parameter
    /// is true, then the action is accomplished via Javascript
    /// </summary>
    /// <param name="check"></param>
    /// <param name="checkByScript"></param>
    /// <returns><see cref="Checkbox"/></returns>
    public Checkbox Select(bool check = true, bool checkByScript = false)
    {
        if (check)
        {
            Check(checkByScript);
        } else
        {
            Uncheck(checkByScript);
        }

        return this;
    }

    /// <summary>
    /// Unselects the specified Checkbox. if the <paramref name="checkByScript"/> parameter
    /// is true, then the action is accomplished via Javascript
    /// </summary>
    /// <param name="checkByScript"></param>
    /// <returns></returns>
    public Checkbox Uncheck(bool checkByScript = false)
    {
        if (checkByScript)
        {
            JsCheckUncheck(false);
        } else
        {
            CheckUncheck(false);
        }

        return this;
    }

    private void CheckUncheck(bool check)
    {
        if (Checked != check)
        {
            MoveToAndClickByOffset();
        }
    }

    private void JsCheckUncheck(bool check)
    {
        if (Checked != check)
        {
            JScriptClick();
        }
    }
}