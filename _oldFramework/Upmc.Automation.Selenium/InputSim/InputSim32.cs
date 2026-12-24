using Upmc.Automation.Selenium.InputSim.Resources;
using Debugger = Upmc.Automation.Selenium.InputSim.Resources.Debugger;

namespace Upmc.Automation.Selenium.InputSim;

/// <summary>
/// The class that holds references to features 
/// </summary>
public class InputSim32 : IInputSim32
{
    /// <summary>
    /// The <see cref="IDebugger"/> instance used for simulating keyboard-related inputs.
    /// </summary>
    public static IDebugger Debugger { get; } = new Debugger();

    /// <summary>
    /// The <see cref="IKeyboard32"/> instance used for simulating keyboard-related inputs.
    /// </summary>
    public static IKeyboard32 Keyboard { get; } = new Keyboard32();

    /// <summary>
    /// The <see cref="IKeyStateGrabber"/> instance used for debugging.
    /// </summary>
    public static IKeyStateGrabber KeyStateGrabber { get; } = new KeyStateGrabber();

    /// <summary>
    /// The <see cref="IMouse32"/> instance used for simulating keyboard-related inputs.
    /// </summary>
    public static IMouse32 Mouse { get; } = new Mouse32();
}
