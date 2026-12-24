#nullable enable
using System.Collections.ObjectModel;
using System.Globalization;

namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// web control accessibility methods
/// </summary>
public class WebControlAccessibility : WebControlActions
{
    /// <summary>
    /// web control accessibility constructor
    /// </summary>
    /// <param name="element"></param>
    /// <param name="autoBase"></param>
    public WebControlAccessibility(
        IWebElement element,
        SeleniumBase autoBase) : base(element, autoBase)
    {
        _seleniumBase = autoBase;
        _driver = WebDriver;
    }

    #region Accessibility Tests

    /// <summary>
    /// The aria-label attribute defines a string value that can be used to name an element
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility AriaLabelAccessibilityTest(string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is not null && tagsToIgnore.Any(e => e.HasValue(TagName)))
        {
            return this;
        }

        if (ElementIsVisibleInViewport())
        {
            AriaLabelAccessibility(WrappedElement, assemblyName);
        }

        return this;
    }

    /// <summary>
    /// The aria-label attribute defines a string value that can be used to name an element
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void AriaLabelAccessibilityTest(IWebElement element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(element.TagName)))
        {
            return;
        }

        if (element.ElementIsVisibleInViewport(_driver))
        {
            AriaLabelAccessibility(element, assemblyName);
        }
    }

    /// <summary>
    /// Verifies color contrast between foreground and background content.
    /// <para>
    /// The color contrast between background and foreground content should be at a minimum level to ensure legibility:
    /// <list type="bullet">
    /// <item>Text and its background should have a contrast ratio of at least 4.5:1.</item>
    /// <item>Heading (or just larger) text should have a ratio of at least 3:1. Larger text is defined as at least 18pt, or 14pt bold.</item>
    /// <item>the timeout expires</item>
    /// </list>
    /// </para>
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility ColorContrastAccessibilityTest(string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is not null && tagsToIgnore.Any(e => e.HasValue(TagName)))
        {
            return this;
        }

        if (ElementIsVisibleInViewport())
        {
            ColorContrastAccessibility(WrappedElement, assemblyName);
        }

        return this;
    }

    /// <summary>
    /// Verifies color contrast between foreground and background content.
    /// <para>
    /// The color contrast between background and foreground content should be at a minimum level to ensure legibility:
    /// <list type="bullet">
    /// <item>Text and its background should have a contrast ratio of at least 4.5:1.</item>
    /// <item>Heading (or just larger) text should have a ratio of at least 3:1. Larger text is defined as at least 18pt, or 14pt bold.</item>
    /// <item>the timeout expires</item>
    /// </list>
    /// </para>
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void ColorContrastAccessibilityTest(IWebElement element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is not null && tagsToIgnore.Any(e => e.HasValue(element.TagName)))
        {
            return;
        }

        if (element.ElementIsVisibleInViewport(_driver))
        {
            ColorContrastAccessibility(element, assemblyName);
        }
    }

    /// <summary>
    /// Verifies the heading structure which is used to scan the page and get an understanding of
    /// the main content. This is true for both sighted users and screen reader users.
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility HeaderAccessibilityTest(string assemblyName)
    {
        HeaderAccessibility(WrappedElement, assemblyName);
        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void HeaderAccessibilityTest(
        IWebElement element,
        string assemblyName) => HeaderAccessibility(element, assemblyName);

    /// <summary>
    /// Verifies accessibility of image elements
    /// <para>
    /// Screen readers will ignore decorative images. Screen readers will try to speak the meaning of a meaningful image.
    /// <list type="bullet">
    /// <item>Images must have text alternatives that describe the information or function represented by them.</item>
    /// <item>Every image must be coded as meaningful or decorative.</item>
    /// <item>Ensures that images can be used by people with various disabilities.</item>
    /// </list>
    /// </para>
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <param name="elementsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility ImageAccessibilityTest(string assemblyName, List<string>? elementsToIgnore = null)
    {
        if (elementsToIgnore is not null && elementsToIgnore.Contains(TagName))
        {
            return this;
        }

        if (ElementIsVisibleInViewport())
        {
            ImageAccessibility(WrappedElement, assemblyName);
        }

        return this;
    }

    /// <summary>
    /// Performs an accessibility test on an image element to ensure it meets the required accessibility standards.
    /// </summary>
    /// <param name="element">
    /// The <see cref="IWebElement"/> representing the image element to be tested.
    /// </param>
    /// <param name="assemblyName">
    /// The name of the assembly where the accessibility test results will be logged or referenced.
    /// </param>
    /// <param name="tagsToIgnore">
    /// An optional list of tag names to exclude from the accessibility test.
    /// </param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void ImageAccessibilityTest(IWebElement element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(element.TagName)))
        {
            return;
        }

        if (element.ElementIsVisibleInViewport(_driver))
        {
            ImageAccessibility(element, assemblyName);
        }
    }

    /// <summary>
    /// Performs a label accessibility test on the specified element.
    /// </summary>
    /// <param name="element">
    /// The <see cref="ElementBase"/> instance representing the element to be tested.
    /// </param>
    /// <param name="assemblyName">
    /// The name of the assembly where the test is being executed.
    /// </param>
    /// <param name="tagsToIgnore">
    /// An optional list of tag names to ignore during the test.
    /// </param>
    /// <returns>
    /// Returns the current instance of <see cref="WebControlAccessibility"/> for method chaining.
    /// </returns>
    /// <remarks>
    /// This method checks if the specified element is visible in the viewport and performs a label accessibility test.
    /// If the <paramref name="tagsToIgnore"/> list is null, empty, or contains a tag matching the element's tag name, the test is skipped.
    /// </remarks>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility LabelAccessibilityTest(ElementBase element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(TagName)))
        {
            return this;
        }

        if (ElementIsVisibleInViewport())
        {
            LabelAccessibility(element.WrappedElement, assemblyName);
        }

        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void LabelAccessibilityTest(IWebElement element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(element.TagName)))
        {
            return;
        }

        if (element.ElementIsVisibleInViewport(_driver))
        {
            LabelAccessibility(element, assemblyName);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility LinksTextAccessibilityTest(string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(TagName)))
        {
            return this;
        }

        if (ElementIsVisibleInViewport())
        {
            LinksTextAccessibility(WrappedElement, assemblyName);
        }

        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void LinksTextAccessibilityTest(IWebElement element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(element.TagName)))
        {
            return;
        }

        if (element.ElementIsVisibleInViewport(_driver))
        {
            LinksTextAccessibility(element, assemblyName);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="elements"></param>
    /// <param name="assemblyName"></param>
    /// <param name="elementsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility NavAccessibilityTest(ReadOnlyCollection<IWebElement> elements, string assemblyName, List<string> elementsToIgnore)
    {
        NavAccessibility(elements, assemblyName, elementsToIgnore);
        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility TableAccessibilityTest(string assemblyName)
    {
        TableAccessibility(WrappedElement, assemblyName);
        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void TableAccessibilityTest(
        IWebElement element,
        string assemblyName) => TableAccessibility(element, assemblyName);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <param name="seleniumBase"></param>
    /// <param name="contentArea"></param>
    /// <param name="firstElement"></param>
    /// <param name="sa"></param>
    /// <param name="elementsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility TabOrderTest(
        SoftAssertions sa,
        SeleniumBase seleniumBase,
        ElementBase contentArea,
        ElementBase firstElement,
        string assemblyName,
        List<string> elementsToIgnore)
    {
        TabOrderAccessibility(sa, seleniumBase, contentArea.WrappedElement, firstElement.WrappedElement, assemblyName, elementsToIgnore);
        return this;
    }

    /// <summary>
    /// TabOrderTest
    /// </summary>
    /// <param name="sa"></param>
    /// <param name="seleniumBase"></param>
    /// <param name="contentArea"></param>
    /// <param name="firstElement"></param>
    /// <param name="assemblyName"></param>
    /// <param name="elementsToIgnore"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void TabOrderTest(
        SoftAssertions sa,
        SeleniumBase seleniumBase,
        IWebElement contentArea,
        IWebElement firstElement,
        string assemblyName,
        List<string> elementsToIgnore)
    {
        TabOrderAccessibility(sa, seleniumBase, contentArea, firstElement, assemblyName, elementsToIgnore);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    /// <returns>A self-reference to <see cref="WebControlAccessibility"/></returns>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public WebControlAccessibility TitleAccessibilityTest(string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(TagName)))
        {
            return this;
        }

        if (ElementIsVisibleInViewport())
        {
            TitleAccessibility(WrappedElement, assemblyName);
        }

        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="element"></param>
    /// <param name="assemblyName"></param>
    /// <param name="tagsToIgnore"></param>
    [Obsolete("Deprecated. Use axe-core based accessibility checks (RunAxeCheck) instead. Planned removal: 2026-10-16.")]
    public static void TitleAccessibilityTest(IWebElement element, string assemblyName, List<string>? tagsToIgnore = null)
    {
        if (tagsToIgnore is null || tagsToIgnore.IsEmpty() || tagsToIgnore.Any(e => e.HasValue(element.TagName)))
        {
            return;
        }

        if (element.ElementIsVisibleInViewport(_driver))
        {
            TitleAccessibility(element, assemblyName);
        }
    }

    private static SeleniumBase _seleniumBase = null!;
    private static EventFiringWebDriver _driver = null!;

    private static double Antecedent(List<double> rgb, List<double> parentRgb)
    {
        const double dv0 = 0.05;
        var l2 = 0.2126 * rgb[0] + 0.7152 * rgb[1] + 0.0722 * rgb[2];
        var l1 = 0.2126 * parentRgb[0] + 0.7152 * parentRgb[1] + 0.0722 * parentRgb[2];

        return l1 > l2 ? (l1 + dv0) / (l2 + dv0) : (l2 + dv0) / (l1 + dv0);
    }

    private static void AriaLabelAccessibility(IWebElement element, string assemblyName)
    {
        var elementId = EnumerateElementAttributes(element);
        var label = GetAriaLabelAttribute(element)!;

        if (label.IsNullOrEmpty() || label.Equals(" "))
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The aria-label for element \"{elementId}\" does not have an accessible label. For further details please refer to WCAG requirement <a href='https://www.w3.org/TR/WCAG20-TECHS/ARIA6.html#:~:text=The%20aria%2Dlabel%20attribute%20provides,will%20know%20what%20it%20is'>ARIA6</a>.", false);
        } else
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} The aria-label for element \"{elementId}\" has label {label}.", false);
        }
    }

    private static void ColorContrastAccessibility(IWebElement element, string assemblyName)
    {
        var parent = new string[3];
        var colorList = ColorListAccessibility(element, assemblyName, ContrastElements, "color");

        if (colorList.IsEmpty())
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The element '{EnumerateElementAttributes(element)}' does not have color set.", true, true, assemblyName);
        } else
        {
            var rgb = Rgb(colorList);
            var parentDiv = GetParent(element);
            var backgroundColor = ParentBackGroundColor(element, parentDiv);

            if (backgroundColor.IsNullOrEmpty())
            {
                _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The element '{EnumerateElementAttributes(element)}' does not have background color set.", true, true, assemblyName);
            } else
            {
                parent = ColorListAccessibility(element, assemblyName, ContrastElements, "background-color");
            }

            var parentRbg = Rgb(parent);
            LuminanceAccessibility(rgb, parentRbg, assemblyName, element);
        }
    }

    private static string[] ColorListAccessibility(IWebElement element, string assemblyName, IEnumerable<string> elements, string tagName)
    {
        var color = elements.Any(e => e.Contains(element.TagName, StringComparison.InvariantCultureIgnoreCase))
            ? ElementColor(element.GetCssValue(tagName))
            : "";

        if (!color.IsNullOrEmpty())
        {
            return color.Split(',');
        }

        _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"The element '{EnumerateElementAttributes(element)}' does not have color set. For further information, please refer to WCAG Requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/contrast-minimum.html'>SC 1.4.3</a>", false, false, assemblyName);
        return null!;
    }

    private static double Consequent(List<double> rgb)
    {
        var l1 = 0.2126 * rgb[0] + 0.7152 * rgb[1] + 0.0722 * rgb[2];
        return (l1 + 0.05) / (l1 + 0.05);
    }

    private static List<string> ContrastElements =>
    [
        "button",
        "a",
        "label",
        "div",
        "h1",
        "h2",
        "h3",
        "h4",
        "h5",
        "h6",
        "p"
    ];

    private static string ElementColor(string color)
    {
        color = color.Contains('#') ? Convert.ToInt32(color, 16).ToString() : color;
        return color;
    }

    private static string EnumerateElementAttributes(IWebElement element)
    {
        var sb = new StringBuilder().Append($"<{element.TagName}");

        HtmlAttributes
            .ForEach(value =>
            {
                var attribute = element.GetDomAttribute(value)!;
                var isNullOrEmpty = attribute.IsNullOrEmpty() || attribute.Equals(" ");

                switch (true)
                {
                    case { } when value.Equals(HtmlAttributes.Last()):
                        sb.Append(isNullOrEmpty ? $"></{value}>" : $" {value}=\"{attribute}\"></{value}>");
                        break;
                    case { } when value.Equals("textContent"):
                        sb.Append(isNullOrEmpty ? "" : $">{attribute}</{value}");
                        break;
                    default:
                        sb.Append(isNullOrEmpty ? "" : $" {value}=\"{attribute}\"");
                        break;
                }
            });

        var elementId = sb.Length > 200 ? sb.ToString()[..200] : sb.ToString();
        return elementId;
    }

    private static string? GetAriaLabelAttribute(IWebElement element)
    {
        var attributes = new[]
        {
            "aria-label",
            "aria-labelledby"
        };
        return attributes.FirstOrDefault(a => !element.GetDomAttribute(a).IsNullOrEmpty());
    }

    private static IWebElement GetParent(IWebElement element)
    {
        var parent = element.FindElement(By.XPath("parent::*"));

        while (parent.GetCssValue("background-color").Contains("0, 0, 0"))
        {
            parent = parent.GetElement(By.XPath("parent::*"));
            if (!parent.TagName.Equals("body"))
            {
                continue;
            }

            parent = null;
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, "Searching for parent div, reached body so no parent with backround-color.", false);
            break;
        }
        return parent!;
    }

    private static string GetParentTagName(IWebElement element, string expected)
    {
        var by = By.XPath("parent::*");
        var parent = element.GetElement(by);
        var tagName = parent.TagName;

        while (tagName != expected)
        {
            tagName = parent.GetElement(by).TagName;
            if (tagName == "body")
            {
                break;
            }
        }
        return tagName;
    }

    private static void HeaderAccessibility(IWebElement element, string assemblyName)
    {
        var tags = new[] { "h1", "h2", "h3", "h4", "h5", "h6" };
        var tagName = element.TagName;

        if (!element.ElementIsVisibleInViewport(_driver))
        {
            return;
        }

        tags
            .ForEach(tag =>
            {
                var elements = tags.Any(t => t.Equals(tagName))
                    ? element.GetElements(By.TagName(tag))
                    : null;

                if (elements is null || elements.IsEmpty())
                {
                    return;
                }

                var headings = new ReadOnlyCollection<IWebElement>(elements);

                VerifyElements(headings, tag, assemblyName);
            });
    }

    private static List<string> HtmlAttributes =>
    [
        "aria-label",
        "aria-labelledby",
        "autocomplete",
        "class",
        "contenteditable",
        "for",
        "href",
        "id",
        "label",
        "name",
        "placeholder",
        "required",
        "role",
        "src",
        "alt",
        "width",
        "height",
        "required",
        "style",
        "textContent",
        "title",
        "type"
    ];

    private static void ImageAccessibility(IWebElement element, string assemblyName)
    {
        var altText = element.TagName is "img" && element.ElementIsVisibleInViewport(_driver) ? element.GetDomAttribute("alt") : string.Empty;
        var elementId = EnumerateElementAttributes(element);

        if (altText.IsNullOrEmpty() || altText!.Equals(" "))
        {
            _seleniumBase.WriteEvent(LogEventType.Warning, $"{assemblyName} The image altText = {altText}. depending on the image's function this may need to be addressed. For further details please refer to <a href='https://www.w3.org/WAI/tutorials/images/'>WCAG Images</a>.", false);
        } else
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} The image altText = {altText}. Element: '{elementId}'", false);
        }
    }

    private static void LabelAccessibility(IWebElement element, string assemblyName)
    {
        var label = element.TagName == "input" || element.TagName == "button" && element.ElementIsVisibleInViewport(_driver) ?
            element.GetDomAttribute("label") : "";

        var elementId = EnumerateElementAttributes(element);

        if (label.IsNullOrEmpty() || label!.Equals(" "))
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The Label for Element: '{elementId}' = {label}. For further information please refer to WCAG requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/labels-or-instructions.html'>SC 3.3.2</a>", false);
        } else
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} The Label for Element: '{elementId}' = {label}.", false);
        }
    }

    private static void LinksTextAccessibility(IWebElement element, string assemblyName)
    {
        var linksText = element.TagName == "li" && element.ElementIsVisibleInViewport(_driver) ? element.GetDomAttribute("title") : "";
        var elementId = EnumerateElementAttributes(element);

        if (linksText.IsNullOrEmpty() || linksText!.Equals(" "))
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The links text for Element: '{elementId}' = {linksText}. For further details please refer to WCAG requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/link-purpose-in-context.html'>2.4.4</a>", false);
        } else
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} The links text for Element: '{elementId}' = {linksText}.", false);
        }
    }

    private static void LuminanceAccessibility(List<double> rgb, List<double> parentRgb, string assemblyName, IWebElement element)
    {
        var antecedent = Antecedent(rgb, parentRgb);
        var consequent = Consequent(parentRgb);
        var antecedentString = antecedent.ToString(CultureInfo.InvariantCulture).Length is 1
            ? $"{antecedent.ToString(CultureInfo.InvariantCulture)}.0"
            : antecedent.ToString(CultureInfo.InvariantCulture).Length < 1
                ? "0.0"
                : antecedent.ToString(CultureInfo.InvariantCulture)[..3];

        if (antecedent >= 4.5)
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} Luminance Test: Element: '{element.TagName}', Contrast Ratio: '{antecedentString}:{consequent}'", false);
        } else
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} Luminance Test: Element: '{element.TagName}', Contrast Ratio: '{antecedentString}:{consequent}'. For further information, please refer to WCAG Requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/contrast-minimum.html'>SC 1.4.3</a>", false);
        }
    }

    private static void NavAccessibility(ReadOnlyCollection<IWebElement> elements, string assemblyName, IReadOnlyCollection<string>? tagsToIgnore = null)
    {
        var elementTags = new List<string> { "ul" };

        foreach (var element in elements)
        {
            var roleAttr = "";

            _ = !tagsToIgnore!.Any(t => t.HasValue(element.TagName)) && elementTags.Contains(element.TagName) && element.ElementIsVisibleInViewport(_driver)
                ? element.FindElements(By.TagName("a"))
                : null;

            try
            {
                roleAttr = element.GetDomAttribute("role");
            } catch (Exception)
            {
                //ignored
            }

            var elementId = EnumerateElementAttributes(element);

            if (roleAttr.IsNullOrEmpty() || roleAttr!.Equals(" "))
            {
                _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The role attribute for Element: '{elementId}' =  {roleAttr}. For further information, please refer to WCAG requirement <a href='https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Roles'>WAI-ARIA Roles</a>", false);
            } else
            {
                _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} The role attribute for Element: '{elementId}' =  {roleAttr}.", false);
            }
        }
    }

    private static string ParentBackGroundColor(
        IWebElement element,
        IWebElement? parentDiv) => !element.GetCssValue("background-color").Contains("0, 0, 0")
        ? element.GetCssValue("background-color")
        : parentDiv is not null
            ? ElementColor(parentDiv.GetCssValue("background-color"))
            : string.Empty;

    private static List<double> Rgb(string[] colors) =>
    [
        RgbDouble(colors[0].Trim('r', 'g', 'b', 'a', '(')),
        RgbDouble(colors[1]),
        RgbDouble(colors[2].Trim(')'))
    ];

    private static double RgbDouble(string rgb)
    {
        var r = Convert.ToDouble(rgb);
        //var r = rgb.ToDouble();
        var r2 = r / 255.0;
        var r1 = ((r2 + 0.055) / 1.055);

        return r2 <= 0.04045 ? r2 / 12.92 : Math.Pow(r1, 2.4);
    }

    private static void TableAccessibility(IWebElement element, string assemblyName)
    {
        var attributes = new[] { "caption", "scope" };
        var elementTags = new[] { "th", "tr", "td" };

        if (elementTags.FirstOrDefault(et => et.HasValue(element.TagName)) is null)
        {
            return;
        }

        elementTags
            .ForEach(tag =>
            {
                var items = element.GetElements(By.TagName(tag));

                switch (tag)
                {
                    case "h":
                        foreach (var heading in items)
                        {
                            foreach (var attribute in attributes)
                            {
                                var actual = heading.GetDomAttribute(attribute);
                                var testStep = $"{assemblyName} The heading {heading} should contain the \"{attribute}\" attribute.";

                                if (actual.IsNullOrEmpty() || actual!.Equals(" "))
                                {
                                    _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{testStep} For more information, please refer to WCAG requirement <a href='https://www.w3.org/TR/WCAG20-TECHS/H51.html'>H51</a>", false);
                                } else
                                {
                                    _seleniumBase.WriteEvent(LogEventType.Assertion, testStep, false);
                                }
                            }
                        }
                        break;
                    default:
                        var elements = new ReadOnlyCollection<IWebElement>(items);

                        VerifyElements(elements, tag, assemblyName);
                        break;
                }
            });
    }

    private static void TabOrderAccessibility(
        SoftAssertions sa,
        SeleniumBase seleniumBase,
        ISearchContext contentArea,
        IWebElement firstElement,
        string assemblyName,
        List<string> tagsToIgnore)
    {
        try
        {
            var elements = contentArea.FindElements(By.CssSelector("*")).ToList();

            if (firstElement.ElementIsVisibleInViewport(_driver))
            {
                firstElement.Click();
            } else
            {
                firstElement.ScrollIntoView(_driver);
            }

            foreach (var (element, i) in elements.WithIndex())
            {
                if (!tagsToIgnore.Contains(element.TagName) && element.ElementIsVisibleInViewport(_driver))
                {
                    var children = true;
                    var currentElement = element.GetDomAttribute("aria-hidden") != "true" ? elements[i] : null;

                    if (element.TagName is "li")
                    {
                        var ignoredExceptions = new[] { typeof(NoSuchElementException), typeof(StaleElementReferenceException), typeof(WebDriverTimeoutException) };
                        var condition = new Func<IWebDriver, bool>(_ => element.GetElements(By.XPath("*")).Any());

                        children = seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, ApplicationTimeouts.Fast, ApplicationTimeouts.SuperExtended);
                    }

                    switch (element.TagName)
                    {
                        case ("li"):
                            if (!children)
                            {
                                TabOrder(currentElement!, assemblyName, sa, tagsToIgnore);
                            }

                            break;
                        default:
                            TabOrder(currentElement!, assemblyName, sa, tagsToIgnore);
                            break;
                    }
                }
            }
        } catch (StaleElementReferenceException)
        {
            //ignored
        }
    }

    private static void TabOrder(IWebElement element, string assemblyName, SoftAssertions sa, List<string> tagsToIgnore)
    {
        if (element.GetDomAttribute("tabIndex").ToInt() >= 0 && !tagsToIgnore.Contains(element.TagName))
        {
            var currentX = element.Location.X;
            var currentY = element.Location.Y;

            new Actions(_driver)
                .SendKeys(Keys.Tab)
                .Build()
                .Perform();
            element = _driver.SwitchTo().ActiveElement();

            var newX = element.Location.X;
            var newY = element.Location.Y;

            VerifyXyEqualOrGreater(currentY, newY, currentX, newX, assemblyName, element, sa);
        } else
        {
            var errMessage = new StringBuilder()
                .Append($"{assemblyName} Tab Order Test: The element '{element.TagName}' has a negative tab index.")
                .Append(" For Details, please refer to WCAG Requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/focus-order.html'>SC 2.4.3 </a>")
                .ToString();
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, errMessage);
        }
    }

    private static void TitleAccessibility(IWebElement element, string assemblyName)
    {
        var title = element.TagName == "iFrame" || element.TagName == "a" && element.ElementIsVisibleInViewport(_driver) ?
            element.GetDomAttribute("title") : "";

        var elementId = EnumerateElementAttributes(element);

        if (title.IsNullOrEmpty() || title!.Equals(" "))
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} The title for Element: '{elementId}' = {title}. Please refer to WCAG requirement <a href='https://www.w3.org/WAI/WCAG22/Techniques/html/H65>H65</a>", false);
        } else
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} The title for Element: '{elementId}' = {title}.", false);
        }
    }

    private static void VerifyElements(ReadOnlyCollection<IWebElement> elements, string expected, string assemblyName)
    {

        elements
            .ForEach(element =>
            {
                var actual = GetParentTagName(element, expected);
                var textStep = $"{assemblyName} Element Test: The actual element '{actual}' should be '{expected}'.";

                if (actual is "body")
                {
                    return;
                }

                if (actual.Equals(expected))
                {
                    _seleniumBase.WriteEvent(LogEventType.Assertion, textStep, false);
                } else
                {
                    _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{textStep}. For further details, please refer to WCAG requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/headings-and-labels.html'>SC 2.4.6</a>", false);
                }
            });
    }

    private static void VerifyXyEqualOrGreater(int currentY, int newY, int currentX, int newX, string assemblyName, IWebElement element, SoftAssertions sa)
    {
        var elementId = EnumerateElementAttributes(element);

        if (currentY.Equals(newY))
        {
            sa.ShouldBeGreaterThanOrEqualTo(newX, currentX, $"{assemblyName} Tab Order Test: The new X coordinate '{elementId}, {newX}' is greater than or equal to the old one '{currentX}'", false);
        } else if (newX > currentX)
        {
            _seleniumBase.WriteEvent(LogEventType.Assertion, $"{assemblyName} Tab Order Test: The new X coordinate '{elementId}, {newX}' is greater than than the old one '{currentX}'.", false);
        } else if (currentY <= 0 || newY <= 0)
        {
            _seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{assemblyName} Tab Order Test: The new Y coordinate '{elementId}, {currentY}' is less than or equal to 0 meaning it is not on the screen. For Details, please refer to WCAG Requirement <a href='https://www.w3.org/WAI/WCAG21/Understanding/focus-order.html'>SC 2.4.3</a>", false);
        } else
        {
            sa.ShouldBeGreaterThan(newY, currentY, $"{assemblyName} Tab Order Test: The new Y coordinate '{elementId}, {newY}' is greater than the old one '{currentY}'", false);
        }
    }

    #endregion
}