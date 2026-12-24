using System.ComponentModel;
using System.Runtime.InteropServices;
using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.InputSim;

/// <summary>
/// win32 api helper methods
/// </summary>
public static class Win32Api
{
    /// <summary>
    /// Brings the thread that created the specified window into the foreground and activates the window.
    /// Keyboard input is directed to the window, and various visual cues are changed for the user.
    /// The system assigns a slightly higher priority to the thread that created the foreground window
    /// than it does to other threads.
    /// </summary>
    /// <param name="hWnd"></param>
    public static void ActivateWindow(nint hWnd)
    {
        var remoteThreadId = NativeMethods.GetWindowThreadProcessId(hWnd, 0);
        var currentThreadId = NativeMethods.GetCurrentThreadId();

        // Need to attach to thread to give focus to window
        NativeMethods.AttachThreadInput(remoteThreadId, currentThreadId, true);
        NativeMethods.SetForegroundWindow(hWnd); //Activate it
        NativeMethods.AttachThreadInput(remoteThreadId, currentThreadId, false);
    }

    /// <summary>
    /// Simulates the user clicking a button. This message causes the button to receive 
    /// WM_LBUTTONDOWN and WM_LBUTTONUP messages, and the button's parent window to receive
    /// a BN_CLICKED notification code.
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="caption"></param>
    public static void ClickButtonByCaption(nint parent, string caption)
    {
        ActivateWindow(parent);
        var hWnd = GetChildWindowByClassAndCaption(parent, Button, caption);
        NativeMethods.SendMessage(hWnd, NativeMethods.BM_CLICK, 0, 0);
    }

    /// <summary>
    /// Simulates the user clicking on the control. This message causes the control to receive 
    /// WM_LBUTTONDOWN and WM_LBUTTONUP messages, and the button's parent window to receive
    /// a BN_CLICKED notification code.
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="className"></param>
    /// <param name="caption"></param>
    public static void ClickControlByCaption(IntPtr parent, string className, string caption)
    {
        ActivateWindow(parent);
        var hWnd = GetChildWindowByClassAndCaption(parent, className, caption);
        NativeMethods.SendMessage(hWnd, NativeMethods.BM_CLICK, 0, 0);
    }

    /// <summary>
    /// Places data on the clipboard in the specified clipboard format.
    /// </summary>
    /// <param name="value"></param>
    public static void CopyValueToClipboard(string value)
    {
        var nullTermString = value + '\0';
        var strBytes = Encoding.Unicode.GetBytes(nullTermString);
        var hGlobal = Marshal.AllocHGlobal(strBytes.Length);

        //window must be the current clipboard owner and must call the OpenClipboard function. 
        Marshal.Copy(strBytes, 0, hGlobal, strBytes.Length);
        NativeMethods.OpenClipboard(nint.Zero);
        NativeMethods.EmptyClipboard();
        NativeMethods.SetClipboardData(NativeMethods.CF_UNICODETEXT, hGlobal);
        NativeMethods.CloseClipboard();
        Marshal.FreeHGlobal(hGlobal);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns>True to continue the enumeration</returns>
    public static IEnumerable<nint> EnumerateDesktopWindows()
    {
        NativeMethods.EnumDesktopWindows(IntPtr.Zero, WindowHandlesFilter, IntPtr.Zero);
        return WindowHandlesList;
    }

    /// <summary>
    /// enumerate all top level windows
    /// </summary>
    /// <returns></returns>
    public static IEnumerable<nint> EnumerateWindows()
    {
        NativeMethods.EnumWindows(WindowHandlesFilter, 0);
        return WindowHandlesList;
    }

    /// <summary>Find all windows that contain the given title text</summary>
    /// <param name="lpszClass"></param>
    /// <param name="lpszWindow"></param>
    /// <returns></returns>
    public static nint FindWindow(
        string lpszClass,
        string lpszWindow) => NativeMethods.FindWindow(lpszClass, lpszWindow);

    /// <summary> Find all windows that match the given filter</summary>
    /// <summary>
    /// Find the top level window with the given <param name="title"/>
    /// </summary>
    /// <returns></returns>
    public static nint FindWindowWithText(string title)
    {
        TextValue = title;
        NativeMethods.EnumWindows(WindowHandlesTextFilter, 0);
        return WindowHandlesList.FirstOrDefault();
    }

    /// <summary> 
    /// Find all windows that contain the given title text </summary>
    /// <param name="value"> The text that the window title must contain. </param>
    public static IEnumerable<nint> FindWindowsWithText(string value)
    {
        TextValue = value;
        NativeMethods.EnumWindows(WindowHandlesTextFilter, 0);
        return WindowHandlesList;
    }

    /// <summary>
    /// Retrieves a handle of the foreground window (window which the is currently in
    /// focus/at the top of the z-order of windows).
    /// </summary>
    /// <returns><see cref="nint"/></returns>
    public static nint GetActiveWindow() => NativeMethods.GetForegroundWindow();

    /// <summary>
    /// Retrieves the text of the foreground window (window which the is currently in
    /// focus/at the top of the z-order of windows).
    /// </summary>
    /// <returns><see cref="string"/></returns>
    public static string GetActiveWindowText()
    {
        var activeWindow = NativeMethods.GetForegroundWindow();
        return GetText(activeWindow);
    }

    /// <summary>
    /// Enumerate child windows and return as an IEnumerable collection
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns><see cref="IEnumerable{T}"/> collection</returns>
    public static IEnumerable<nint> GetAllChildHandles(nint hWnd) => GetChildWindows(hWnd);

    /// <summary>
    /// Enumerates the child windows that belong to the specified parent window by
    /// passing the handle to each child window, in turn, to an application-defined
    /// callback function. EnumChildWindows continues until the last child window is
    /// enumerated or the callback function returns FALSE.
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="className"></param>
    /// <returns></returns>
    public static IEnumerable<nint> GetAllChildWindowsByClass(nint hWnd, string className) => GetChildWindowsByClass(hWnd, className);

    /// <summary>
    /// Enumerates the child windows, returning the first match
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="className"></param>
    /// <returns><see cref="nint"/></returns>
    /// <exception cref="NotFoundException"></exception>
    public static nint GetChildWindowByClass(nint parent, string className) => GetChildByClass(parent, className);

    /// <summary>
    /// Retrieves the position of the mouse cursor, in screen coordinates.
    /// </summary>
    /// <param name="point"></param>
    public static void GetCursorPosition(out POINT point) => NativeMethods.GetCursorPos(out point);

    /// <summary>
    /// Get the text for the window pointed to by hWnd
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns>Return the window title of handle</returns>
    public static string GetWindowText(nint hWnd) => GetText(hWnd);

    /// <summary>
    /// Sends a WM_PASTE message to an edit control or combo box to copy the current content of the clipboard
    /// to the edit control at the current caret position. Data is inserted only if the clipboard contains
    /// data in CF_TEXT format.
    /// </summary>
    public static void PasteToWindow()
    {
        var hWnd = GetFocusedHandle();

        NativeMethods.SetForegroundWindow(hWnd);
        InputSim32.Keyboard.KeyDown(VirtualKeyShort.CONTROL);
        InputSim32.Keyboard.KeyPress(VirtualKeyShort.KEY_V);
        InputSim32.Keyboard.KeyUp(VirtualKeyShort.CONTROL);
    }

    /// <summary>
    /// Moves the cursor to the specified screen coordinates. If the new coordinates are not within the
    /// screen rectangle set by the most recent ClipCursor function call, the system automatically
    /// adjusts the coordinates so that the cursor stays within the rectangle.
    /// </summary>
    /// <param name="hWnd"></param>
    /// <param name="xPos"></param>
    /// <param name="yPos"></param>
    public static void SetCursorPosition(nint hWnd, int xPos, int yPos)
    {
        var p = new POINT(xPos, yPos);
        NativeMethods.ClientToScreen(hWnd, ref p);
        NativeMethods.SetCursorPos(p.X, p.Y);
    }

    /// <summary>
    /// Brings the specified window to the foreground and activates it, giving it focus and making it the active window
    /// on the desktop.
    /// </summary>
    /// <remarks>The system may not allow a process to set the foreground window in certain circumstances,
    /// such as when the calling process does not have permission or when the user is actively working in another
    /// application. In such cases, the request may be ignored.</remarks>
    /// <param name="hWnd">A handle to the window to be brought to the foreground. This must be a valid window handle.</param>
    public static void SetForegroundWindow(nint hWnd) => NativeMethods.SetForegroundWindow(hWnd);

    /// <summary>
    /// Sets the text representing the download file path in of a windows edit control.
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="value"></param>
    public static void SetTextValue(nint parent, string value)
    {
        ActivateWindow(parent);

        var child = GetChildByClass(parent, Edit);

        if (GetControlText(child) == value)
        {
            return;
        }

        _ = NativeMethods.SendMessage(child, NativeMethods.WM_SETTEXT, 0, value);
        NativeMethods.SetForegroundWindow(child);
    }

    /// <summary>
    /// Brings the thread that created the specified window into the foreground and activates the window.
    /// </summary>
    /// <param name="value"></param>
    public static void SetWindowFocus(string value)
    {
        TextValue = value;
        NativeMethods.EnumWindows(WindowHandlesTextFilter, 0);
        NativeMethods.SetForegroundWindow(WindowHandlesList.First());
    }

    /// <summary>
    /// window is visible
    /// </summary>
    /// <param name="hWnd"></param>
    /// <returns></returns>
    public static bool WindowIsVisible(nint hWnd) => NativeMethods.IsWindowVisible(hWnd);

    private const string Button = "Button";
    private const string Edit = "Edit";

    private static List<nint> WindowHandlesList { get; set; } = [];

    private static string TextValue { get; set; }

    /// <summary>
    /// Callback method to be used when enumerating windows.
    /// </summary>
    /// <param name="handle">Handle of the next window</param>
    /// <param name="pointer">Pointer to a GCHandle that holds a reference to the list to fill</param>
    /// <returns>True to continue the enumeration, false to bail</returns>
    private static bool EnumChildWindows(nint handle, nint pointer)
    {
        var gch = GCHandle.FromIntPtr(pointer);
        if (gch.Target is not List<IntPtr> list)
        {
            throw new InvalidCastException("GCHandle Target could not be cast as List<IntPtr>");
        }

        list.Add(handle);
        return true;
    }

    private static nint GetChildByClass(nint parent, string className)
    {
        var childHandle = GetChildWindowsByClass(parent, className).FirstOrDefault();

        return childHandle == nint.Zero
            ? throw new NotFoundException($"Unable to locate the required child {className} control!")
            : childHandle;
    }

    private static List<nint> GetChildWindows(nint parent)
    {
        var result = new List<nint>();
        var handle = GCHandle.Alloc(result);

        try
        {
            var childProc = new NativeMethods.EnumWindowsProc(EnumChildWindows);
            NativeMethods.EnumChildWindows(parent, childProc, GCHandle.ToIntPtr(handle));
        } finally
        {
            if (handle.IsAllocated)
            {
                handle.Free();
            }
        }
        return result;
    }

    private static List<nint> GetChildWindowsByClass(nint hWnd, string className) => GetChildWindows(hWnd)
        .Where(h =>
        {
            var result = GetClassNameText(h);
            return !result.IsNullOrEmpty() && result.ToLower().Equals(className.ToLower());
        }).ToList();

    private static nint GetChildWindowByClassAndCaption(nint parent, string className, string caption)
    {
        var childHandle = GetAllChildHandles(parent)
            .ToList()
            .FirstOrDefault(child =>
            {
                var lpszClassName = new StringBuilder(256);
                var result = NativeMethods.GetClassName(child, lpszClassName, lpszClassName.Capacity);

                return result != 0 &&
                       lpszClassName.ToString().HasValue(className) &&
                       GetText(child).HasValue(caption);
            });
        return childHandle != nint.Zero
            ? childHandle
            : throw new NotFoundException($"Unable to locate the required child {className} control!");
    }

    private static string GetClassNameText(nint hWnd)
    {
        var lpszClassName = new StringBuilder(256);
        var nRet = NativeMethods.GetClassName(hWnd, lpszClassName, lpszClassName.Capacity);

        return nRet is 0 ? string.Empty : lpszClassName.ToString();
    }

    private static string GetControlText(nint hWnd)
    {
        // Get length of string required to hold the window title (including trailing null.) 
        var dwTextLength = GetTextLength(hWnd);

        if (dwTextLength == 0)
        {
            // If titleSize is 0, there is no title so return an empty string (or null)
            return string.Empty;
        }

        var ctrlText = new StringBuilder(dwTextLength + 1);
        _ = NativeMethods.SendMessage((int)hWnd, NativeMethods.WM_GETTEXT, ctrlText.Capacity, ctrlText);
        return ctrlText.ToString();
    }

    private static nint GetFocusedHandle()
    {
        var info = new GuiThreadInfo();
        info.CbSize = Marshal.SizeOf(info);

        return !NativeMethods.GetGUIThreadInfo(0, ref info)
            ? throw new Win32Exception()
            : info.HwndFocus;
    }

    private static string GetText(nint hWnd)
    {
        var length = GetTextLength(hWnd);
        var sb = new StringBuilder(length + 1);

        if (length <= 0)
        {
            return string.Empty;
        }

        _ = NativeMethods.SendMessage((int)hWnd, NativeMethods.WM_GETTEXT, sb.Capacity, sb);
        return sb.ToString();
    }

    private static int GetTextLength(nint hWnd) => NativeMethods.SendMessage((int)hWnd, NativeMethods.WM_GETTEXTLENGTH, 0, 0).ToInt32();

    private static bool WindowHandlesFilter(nint wnd, nint param)
    {
        if (!NativeMethods.IsWindowVisible(wnd))
        {
            return true;
        }

        var strTitle = GetWindowText(wnd);

        if (!strTitle.IsNullOrEmpty())
        {
            WindowHandlesList.Add(wnd);
        }

        return true;
    }

    private static bool WindowHandlesTextFilter(nint wnd, nint param)
    {
        if (!NativeMethods.IsWindowVisible(wnd))
        {
            return true;
        }

        var strTitle = GetWindowText(wnd);

        if (!strTitle.IsNullOrEmpty() && strTitle.HasValue(TextValue))
        {
            WindowHandlesList.Add(wnd);
        }

        return true;
    }
}