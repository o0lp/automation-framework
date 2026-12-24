using System.Runtime.InteropServices;

#pragma warning disable CA2101
#pragma warning disable SYSLIB1054

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Selenium.InputSim.Resources.Natives;

/// <summary>
/// Platform Invocation methods, such as those that are marked by using the
/// System.Runtime.InteropServices.DllImportAttribute attribute access unmanaged
/// code. These methods should be in one of the following classes:
/// 
///     NativeMethods - This class does not suppress stack walks for unmanaged code
///      permission. (System.Security.SuppressUnmanagedCodeSecurityAttribute must not
///      be applied to this class.) This class is for methods that can be used anywhere
///      because a stack walk will be performed.
///
///     SafeNativeMethods - This class suppresses stack walks for unmanaged code permission.
///      (System.Security.SuppressUnmanagedCodeSecurityAttribute is applied to this class.)
///      This class is for methods that are safe for anyone to call. Callers of these methods
///      are not required to perform a full security review to make sure that the usage is
///      secure because the methods are harmless for any caller.
///
///     UnsafeNativeMethods - This class suppresses stack walks for unmanaged code permission.
///      (System.Security.SuppressUnmanagedCodeSecurityAttribute is applied to this class.)
///      This class is for methods that are potentially dangerous. Any caller of these methods
///      must perform a full security review to make sure that the usage is secure because no
///      stack walk will be performed.
/// 
/// These classes are declared as internal and declare a private constructor to prevent new
/// instances from being created. The methods in these classes should be static and internal
/// https://docs.microsoft.com/en-us/previous-versions/visualstudio/visual-studio-2015/code-quality/ca1060-move-p-invokes-to-nativemethods-class?view=vs-2015
/// </summary>
public static class NativeMethods
{
    /// <summary>
    /// bm click constant
    /// </summary>
    public const uint BM_CLICK = 0x00F5;
    /// <summary>
    /// cf unicode text constant
    /// </summary>
    public const uint CF_UNICODETEXT = 0x000D;
    /// <summary>
    /// mouse event right down constant
    /// </summary>
    public const uint MouseEventRightDown = 0x0008;
    /// <summary>
    /// mouse event right up constant
    /// </summary>
    public const uint MouseEventRightUp = 0x0010;
    /// <summary>
    /// wm close constant
    /// </summary>
    public const uint WM_CLOSE = 0x0010;
    /// <summary>
    /// wm command constant
    /// </summary>
    public const uint WM_COMMAND = 0x111;
    /// <summary>
    /// wm context menu constant
    /// </summary>
    public const uint WM_CONTEXTMENU = 0x007B;
    /// <summary>
    /// wm get text constant
    /// </summary>
    public const int WM_GETTEXT = 0x000D;
    /// <summary>
    /// wm get text length constant
    /// </summary>
    public const int WM_GETTEXTLENGTH = 0x000E;
    /// <summary>
    /// wm paste constant
    /// </summary>
    public const uint WM_PASTE = 0x0302;
    /// <summary>
    /// wm set text constant
    /// </summary>
    public const int WM_SETTEXT = 0x000C;
    /// <summary>
    /// wm timeout block constant
    /// </summary>
    public const uint WM_TIMEOUTBLOCK = 0x0001;

    /// <summary>
    /// Delegate to filter which windows to include 
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="lParam"></param>
    /// <returns type="bool"></returns>
    public delegate bool EnumWindowsProc(nint hWnd, nint lParam);

    /// <summary>
    /// attach input threads
    /// </summary>
    /// <param name="idAttach"></param>
    /// <param name="idAttachTo"></param>
    /// <param name="fAttach"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    /// <summary>
    /// client to screen
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="point"></param>
    /// <returns></returns>
    [DllImport("User32.Dll")]
    internal static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);

    /// <summary>
    /// close clipboard
    /// </summary>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool CloseClipboard();

    /// <summary>
    /// close handle
    /// </summary>
    /// <param name="handle"></param>
    /// <returns></returns>
    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool CloseHandle(nint handle);

    /// <summary>
    /// empty clipboard
    /// </summary>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool EmptyClipboard();

    /// <summary>
    /// enumerator on all child windows
    /// </summary>
    /// <param name="window"></param>
    /// <param name="callback"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool EnumChildWindows(nint window, EnumWindowsProc callback, nint lParam);

    /// <summary>
    /// enumerator on all desktop windows
    /// </summary>
    /// <param name="hDesktop"></param>
    /// <param name="lpEnumCallbackFunction"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("user32.dll", EntryPoint = "EnumDesktopWindows", ExactSpelling = false, CharSet = CharSet.Auto, SetLastError = true)]
    internal static extern bool EnumDesktopWindows(nint hDesktop, EnumWindowsProc lpEnumCallbackFunction, nint lParam);

    /// <summary>
    /// enumerator on all windows
    /// </summary>
    /// <param name="enumWindowsProc"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool EnumWindows(EnumWindowsProc enumWindowsProc, nint lParam);

    /// <summary>
    /// find window by class name and window name
    /// </summary>
    /// <param name="className"></param>
    /// <param name="windowName"></param>
    /// <returns></returns>
    [DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
    internal static extern nint FindWindow(string className, string windowName);

    /// <summary>
    /// find window by class name and window name (ANSI version)
    /// </summary>
    /// <param name="lpClassName"></param>
    /// <param name="lpWindowName"></param>
    /// <returns></returns>
    [DllImport("user32.dll", SetLastError = true)]
    internal static extern nint FindWindowA(string lpClassName, string lpWindowName);

    /// <summary>
    /// find window by class name and window name (Unicode version)
    /// </summary>
    /// <param name="parentHandle"></param>
    /// <param name="childAfter"></param>
    /// <param name="lclassName"></param>
    /// <param name="windowTitle"></param>
    /// <returns></returns>
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern nint FindWindowEx(nint parentHandle, nint childAfter, string lclassName, string windowTitle);

    /// <summary>
    /// get active window
    /// </summary>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern nint GetActiveWindow();

    /// <summary>
    /// get async key state
    /// </summary>
    /// <param name="VirtualKey"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern short GetAsyncKeyState(int VirtualKey);

    /// <summary>
    /// get class name
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="lpClassName"></param>
    /// <param name="nMaxCount"></param>
    /// <returns></returns>
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    internal static extern int GetClassName(nint hWnd, StringBuilder lpClassName, int nMaxCount);

    /// <summary>
    /// get console window
    /// </summary>
    /// <returns></returns>
    [DllImport("Kernel32.dll")]
    internal static extern nint GetConsoleWindow();

    /// <summary>
    /// get current thread id
    /// </summary>
    /// <returns></returns>
    [DllImport("kernel32.dll")]
    internal static extern uint GetCurrentThreadId();

    /// <summary>
    /// get cursor position
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetCursorPos(out POINT point);

    /// <summary>
    /// get desktop window
    /// </summary>
    /// <returns></returns>
    [DllImport("user32.dll", SetLastError = false)]
    internal static extern nint GetDesktopWindow();

    /// <summary>
    /// get device capabilities
    /// </summary>
    /// <param name="hDC"></param>
    /// <param name="nIndex"></param>
    /// <returns></returns>
    [DllImport("gdi32.dll", CharSet = CharSet.Auto, SetLastError = true, ExactSpelling = true)]
    internal static extern int GetDeviceCaps(nint hDC, int nIndex);

    /// <summary>
    /// get dialog item
    /// </summary>
    /// <param name="hwnd"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    [DllImport("user32.dll", EntryPoint = "GetDlgItem", SetLastError = true)]
    internal static extern nint GetDialogItem(nint hwnd, int item);

    /// <summary>
    /// get dialog control id
    /// </summary>
    /// <param name="hwndCtl"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern int GetDlgCtrlID(nint hwndCtl);

    /// <summary>
    /// get foreground window
    /// </summary>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern nint GetForegroundWindow();

    /// <summary>
    /// get gui thread info
    /// </summary>
    /// <param name="hTreadID"></param>
    /// <param name="lpgui"></param>
    /// <returns></returns>
    [DllImport("user32.dll", SetLastError = true)]
    internal static extern bool GetGUIThreadInfo(uint hTreadID, ref GuiThreadInfo lpgui);

    /// <summary>
    /// get key state
    /// </summary>
    /// <param name="VirtualKey"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern short GetKeyState(int VirtualKey);

    /// <summary>
    /// get parent window
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns></returns>
    [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Auto)]
    internal static extern nint GetParent(nint hWnd);

    [DllImport("user32.dll")]
    internal static extern IntPtr GetShellWindow();

    [DllImport("user32.dll")]
    internal static extern int GetSystemMetrics(int nIndex);

    [DllImport("Kernel32.dll", CallingConvention = CallingConvention.Winapi)]
    internal static extern void GetSystemTimePreciseAsFileTime(out long fileTime);

    /// <summary>
    /// get window text
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="strText"></param>
    /// <param name="maxCount"></param>
    /// <returns></returns>
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern int GetWindowText(nint hWnd, StringBuilder strText, int maxCount);

    /// <summary>
    /// get window thread process id
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="ProcessId"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(nint hWnd, int ProcessId);

    /// <summary>
    /// get window text length
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns></returns>
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern int GetWindowTextLength(nint hWnd);

    /// <summary>
    /// get window thread process id
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="lpdwProcessId"></param>
    /// <returns></returns>
    [DllImport("user32.dll", SetLastError = true)]
    internal static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId);

    /// <summary>
    /// is window visible
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool IsWindowVisible(nint hWnd);

    /// <summary>
    /// mouse event
    /// </summary>
    /// <param name="dwFlags"></param>
    /// <param name="dx"></param>
    /// <param name="dy"></param>
    /// <param name="dwData"></param>
    /// <param name="dwExtraInfo"></param>
    [DllImport("user32.dll")]
    internal static extern void Mouse_Event(uint dwFlags, uint dx, uint dy, uint dwData, nint dwExtraInfo);

    /// <summary>
    /// open clipboard
    /// </summary>
    /// <param name="hWndNewOwner"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool OpenClipboard(IntPtr hWndNewOwner);

    /// <summary>
    /// post message
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="Msg"></param>
    /// <param name="wParam"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern nint PostMessage(nint hWnd, uint Msg, nint wParam, nint lParam);

    /// <summary>
    /// send input
    /// </summary>
    /// <param name="nInputs"></param>
    /// <param name="pInputs"></param>
    /// <param name="cbSize"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

    /// <summary>
    /// send message
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="Msg"></param>
    /// <param name="wParam"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("User32.dll")]
    internal static extern nint SendMessage(int hWnd, int Msg, int wParam, int lParam);

    /// <summary>
    /// send message
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="Msg"></param>
    /// <param name="wParam"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("User32.dll")]
    internal static extern int SendMessage(int hWnd, int Msg, int wParam, StringBuilder lParam);

    /// <summary>
    /// send message
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="msg"></param>
    /// <param name="wParam"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    internal static extern nint SendMessage(nint hWnd, uint msg, int wParam, int lParam);

    /// <summary>
    /// send message
    /// </summary>
    /// <param name="hwnd"></param>
    /// <param name="msg"></param>
    /// <param name="wparam"></param>
    /// <param name="lparam"></param>
    /// <returns></returns>
    [DllImport("user32.dll", EntryPoint = "SendMessage", SetLastError = true)]
    internal static extern bool SendMessage(nint hwnd, uint msg, nint wparam, nint lparam);

    /// <summary>
    /// send message
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="msg"></param>
    /// <param name="wparam"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    [DllImport("User32.dll", EntryPoint = "SendMessage", SetLastError = true)]
    internal static extern int SendMessage(nint hWnd, int msg, int wparam, string lParam);

    /// <summary>
    /// set active window
    /// </summary>
    /// <param name="hwnd"></param>
    [DllImport("user32.dll", EntryPoint = "SetActiveWindow", SetLastError = true)]
    internal static extern void SetActiveWindow(nint hwnd);

    /// <summary>
    /// set clipboard data
    /// </summary>
    /// <param name="uFormat"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool SetClipboardData(uint uFormat, IntPtr data);

    /// <summary>
    /// set cursor position
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    [DllImport("user32.dll", EntryPoint = "SetCursorPos", SetLastError = true)]
    internal static extern bool SetCursorPos(int x, int y);

    /// <summary>
    /// set foreground window
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool SetForegroundWindow(nint hWnd);

    /// <summary>
    /// set window long
    /// </summary>
    /// <param name="hwnd"></param>
    /// <param name="index"></param>
    /// <param name="handle"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern nint SetWindowLong(nint hwnd, int index, nint handle);

    /// <summary>
    /// set window long ptr
    /// </summary>
    /// <param name="hwnd"></param>
    /// <param name="index"></param>
    /// <param name="handle"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern nint SetWindowLongPtr(nint hwnd, int index, nint handle);

    /// <summary>
    /// set window text
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="lpString"></param>
    /// <returns></returns>
    [DllImport("user32.dll", EntryPoint = "SetWindowText")]
    internal static extern bool SetWindowText(nint hWnd, string lpString);

    /// <summary>
    /// show window
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="nCmdShow"></param>
    /// <returns></returns>
    [DllImport("user32.dll")]
    internal static extern bool ShowWindow(nint hWnd, int nCmdShow);
}