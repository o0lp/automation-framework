// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Selenium.InputSim.Resources.Natives;

#pragma warning disable CS0649
/// <summary>
/// The <see cref="KEYBDINPUT"/> of an <see cref="INPUT"/> instance.
/// </summary>
public struct KEYBDINPUT
{
    /// <summary>
    /// The <see cref="VirtualKeyShort"/> for this <see cref="KEYBDINPUT"/>. Defines what virtual key should be used for simulated inputs of this <see cref="KEYBDINPUT"/>.
    /// </summary>
    public VirtualKeyShort VirtualKey;
    /// <summary>
    /// A <see cref="ushort"/> that holds a ScanCodeShort. Defines what physical key should be used for simulated inputs of this <see cref="KEYBDINPUT"/>.
    /// </summary>
    // ReSharper disable once BuiltInTypeReferenceStyle
    public UInt16 ScanCodeShort;

    /// <summary>
    /// The <see>
    ///     <cref>InputSimulatorPro.Resources.Natives.KeyboardFlags</cref>
    /// </see>
    /// for this <see cref="KEYBDINPUT"/>. Defines what input action should be simulated.
    /// </summary>
    public KeyboardFlags32 Flags;
    /// <summary>
    /// A <see cref="int"/> that holds the time when the input should be processed. If set to 0, the OS will provide its own time.
    /// </summary>
    public int Time;
    /// <summary>
    /// A <see cref="UIntPtr"/> that holds extra info about the simulated input.
    /// </summary>
    public UIntPtr ExtraInfo;
}
#pragma warning restore