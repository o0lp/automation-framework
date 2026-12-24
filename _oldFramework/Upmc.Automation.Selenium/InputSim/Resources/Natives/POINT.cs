// ReSharper disable InconsistentNaming

using System.Runtime.InteropServices;

namespace Upmc.Automation.Selenium.InputSim.Resources.Natives;

/// <summary>
/// point struct
/// </summary>
/// <param name="x"></param>
/// <param name="y"></param>
[StructLayout(LayoutKind.Sequential)]
public struct POINT(int x, int y)
{
    /// <summary>
    /// x coordinate
    /// </summary>
    public int X = x;
    /// <summary>
    /// y coordinate
    /// </summary>
    public int Y = y;
}