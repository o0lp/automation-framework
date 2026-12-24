using System.Drawing;

namespace Upmc.Automation.Selenium.InputSim;

/// <summary>
/// gui thread info structure
/// </summary>
public struct GuiThreadInfo
{
    /// <summary>
    /// cbSize
    /// </summary>
    public int CbSize;
    /// <summary>
    /// flags
    /// </summary>
    public int Flags;
    /// <summary>
    /// hwndActive
    /// </summary>
    public nint HwndActive;
    /// <summary>
    /// hwndFocus
    /// </summary>
    public nint HwndFocus;
    /// <summary>
    /// hwndCapture
    /// </summary>
    public nint HwndCapture;
    /// <summary>
    /// hwndMenuOwner
    /// </summary>
    public nint HwndMenuOwner;
    /// <summary>
    /// hwndMoveSize
    /// </summary>
    public nint HwndMoveSize;
    /// <summary>
    /// hwndCaret
    /// </summary>
    public nint HwndCaret;
    /// <summary>
    /// rcCaret
    /// </summary>
    public Rectangle RcCaret;
}