namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Represents an object that can be hidden when empty.
/// </summary>
public interface ICanHideWhenEmpty
{
    /// <summary>
    /// Gets or sets a value indicating whether the object is hidden.
    /// </summary>
    bool Hidden { get; set; }
}