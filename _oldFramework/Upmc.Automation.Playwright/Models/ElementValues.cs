namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents a model to hold values and details of HTML elements for web automation purposes.
/// </summary>
public class ElementValues
{
    /// <summary>
    /// Gets or sets the inner text of an HTML element.
    /// This includes visible text within the element but not its child elements.
    /// </summary>
    public string InnerTextAsync { get; set; }

    /// <summary>
    /// Gets or sets the text content of an HTML element.
    /// This includes text from the element and its child elements.
    /// </summary>
    public string TextContentAsync { get; set; }

    /// <summary>
    /// Gets or sets a read-only list of all inner texts from the element and its child elements.
    /// </summary>
    public IReadOnlyList<string> AllInnerTextsAsync { get; set; }

    /// <summary>
    /// Gets or sets a read-only list of all text contents from the element and its child elements.
    /// </summary>
    public IReadOnlyList<string> AllTextContentsAsync { get; set; }

    /// <summary>
    /// Gets or sets the value of an input field.
    /// Typically used for retrieving or setting user-entered data.
    /// </summary>
    public string InputValueAsync { get; set; }

    /// <summary>
    /// Gets or sets the locator object used to uniquely identify and interact with the HTML element in automation frameworks.
    /// </summary>
    public ILocator ElementLocator { get; set; }
}