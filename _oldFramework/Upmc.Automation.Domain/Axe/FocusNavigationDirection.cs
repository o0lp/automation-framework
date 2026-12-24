namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Direction used when exercising sequential keyboard focus navigation.
/// </summary>
public enum FocusNavigationDirection
{
    /// <summary>
    /// Moves focus forward with Tab.
    /// </summary>
    Forward,

    /// <summary>
    /// Moves focus backward with Shift+Tab.
    /// </summary>
    Reverse
}
