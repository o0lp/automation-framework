using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.InputSim.Resources;

/// <summary>
/// The contract for <see cref="KeyStateGrabber"/>. Used to get key states.
/// </summary>
public interface IKeyStateGrabber
{
    /// <summary>
    /// Is true if a physical key is down.
    /// </summary>
    public bool IsHardwareKeyDown(VirtualKeyShort key);

    /// <summary>
    /// Is true if a physical key is up.
    /// </summary>
    public bool IsHardwareKeyUp(VirtualKeyShort key);

    /// <summary>
    /// is true if a toggle key is like CAPSLOCK or NUMLOCK is in effect.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public bool IsToggleKeyInEffect(VirtualKeyShort key);

    /// <summary>
    /// Is true if a modifier key is like CTRL or SHIFTLOCK is in effect.
    /// </summary>    /// <summary>
    /// Is true if a virtual key is down.
    /// </summary>
    public bool IsVirtualKeyDown(VirtualKeyShort key);

    /// <summary>
    /// Is true if a virtual key is up.
    /// </summary>
    public bool IsVirtualKeyUp(VirtualKeyShort key);
}