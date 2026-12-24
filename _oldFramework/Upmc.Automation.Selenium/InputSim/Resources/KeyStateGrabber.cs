using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.InputSim.Resources;

internal class KeyStateGrabber : IKeyStateGrabber
{
    public bool IsHardwareKeyDown(VirtualKeyShort key) => (NativeMethods.GetKeyState((int)key) & 0x8000) is not 0;

    public bool IsHardwareKeyUp(VirtualKeyShort key) => (NativeMethods.GetKeyState((int)key) & 0x8000) is 0;

    public bool IsToggleKeyInEffect(VirtualKeyShort key) => (NativeMethods.GetKeyState((int)key) & 0x1000) is not 0;

    public bool IsVirtualKeyDown(VirtualKeyShort key) => (NativeMethods.GetAsyncKeyState((int)key) & 0x8000) is not 0;

    public bool IsVirtualKeyUp(VirtualKeyShort key) => (NativeMethods.GetAsyncKeyState((int)key) & 0x8000) is 0;
}