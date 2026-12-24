namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Represents an object that can be disabled.
/// </summary>
public interface ICanBeDisabled
{
    /// <summary>
    /// Gets or sets a value indicating whether the object is disabled.
    /// </summary>
    bool Disabled { get; set; }
}