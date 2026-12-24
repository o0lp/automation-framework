// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming

using System.Runtime.InteropServices;

namespace Upmc.Automation.Selenium.InputSim.Resources.Natives;

/// <summary>
/// The <see cref="INPUT"/> structure used for simulating inputs.
/// </summary>
public struct INPUT
{
    /// <summary>
    /// The <see cref="InputType"/> for this <see cref="INPUT"/> instance. Defines what the input can simulate.
    /// </summary>
    public InputType Type;
    /// <summary>
    /// The <see cref="InputGroup"/> for this <see cref="INPUT"/> instance. Defines the <see cref="MOUSEINPUT"/>, <see cref="KEYBDINPUT"/> and the <see cref="HARDWAREINPUT"/>.
    /// </summary>
    public InputGroup Group;
    /// <summary>
    /// The size of the <see cref="INPUT"/> struct. Used in the <see cref="NativeMethods.SendInput"/> method.
    /// </summary>
    public static int Size => Marshal.SizeOf(typeof(INPUT));
}