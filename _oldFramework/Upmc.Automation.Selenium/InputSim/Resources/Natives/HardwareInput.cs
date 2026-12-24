namespace Upmc.Automation.Selenium.InputSim.Resources.Natives;

// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
/// <summary>
/// hardware input structure
/// </summary>
public struct HARDWAREINPUT
{
    /// <summary>
    /// Message specified from the input hardware
    /// </summary>
    public int Message;
    /// <summary>
    /// Defines the low-order word for the <see cref="Message"/>.
    /// </summary>
    public short LParam;
    /// <summary>
    /// Defines the high-order word for the <see cref="Message"/>.
    /// </summary>
    public short HParam;
}