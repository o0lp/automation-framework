namespace Upmc.Automation.Selenium.InputSim.Resources.Natives;

/// <summary>
/// indicates the type of input event in an <see cref="INPUT"/> structure.
/// </summary>
public enum InputType : uint
{
    /// <summary>
    /// Defines that an <see cref="INPUT"/> instance holds a mouse-related input.
    /// </summary>
    Mouse = 0,

    /// <summary>
    /// Defines that an <see cref="INPUT"/> instance holds a keyboard-related input.
    /// </summary>
    Keyboard = 1,

    /// <summary>
    /// Defines that an <see cref="INPUT"/> instance holds a hardware-related input (an external device, besides from a mouse or keyboard).
    /// </summary>
    Hardware = 2
}