namespace Upmc.Automation.Selenium.InputSim.Resources;

internal interface IInputSim32
{
    /// <summary>
    /// The <see cref="IKeyboard32"/> instance used for simulating keyboard-related inputs.
    /// </summary>
    public static IKeyboard32 Keyboard { get; } = new Keyboard32();
    /// <summary>
    /// The <see cref="IMouse32"/> instance used for simulating mouse-related inputs.
    /// </summary>
    public static IMouse32 Mouse { get; } = new Mouse32();
    /// <summary>
    /// The <see cref="IDebugger"/> instance used for debugging.
    /// </summary>
    public static IDebugger Debugger { get; } = new Debugger();
    /// <summary>
    /// The <see cref="IKeyStateGrabber"/> instance used for debugging.
    /// </summary>
    public static IKeyStateGrabber KeyStateGrabber { get; } = new KeyStateGrabber();
}