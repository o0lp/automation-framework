using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.InputSim.Resources;

/// <summary>
/// keyboard input simulator for 32-bit systems
/// </summary>
public class Keyboard32 : IKeyboard32
{
    /// <summary>
    /// key down
    /// </summary>
    /// <param name="keyShort"></param>
    public void KeyDown(VirtualKeyShort keyShort)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Keyboard;
        input[0].Group.Keyboard.VirtualKey = keyShort;
        input[0].Group.Keyboard.Flags = ((int)keyShort & 0x0100) == 0x0100 ? (KeyboardFlags32.Extendedkey) : 0;
        InputDispatcher.DispatchInput(input);
    }

    /// <summary>
    /// key up
    /// </summary>
    /// <param name="keyShort"></param>
    public void KeyUp(VirtualKeyShort keyShort)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Keyboard;
        input[0].Group.Keyboard.Flags = ((int)keyShort & 0x0100) == 0x0100 ? (KeyboardFlags32.Keyup | KeyboardFlags32.Extendedkey) : KeyboardFlags32.Keyup;
        input[0].Group.Keyboard.VirtualKey = keyShort;
        InputDispatcher.DispatchInput(input);
    }

    /// <summary>
    /// text entry
    /// </summary>
    /// <param name="text"></param>
    public void TextEntry(string text)
    {
        foreach (var chr in text.ToCharArray())
        {
            var input = new INPUT[1];
            input[0].Type = InputType.Keyboard;
            input[0].Group.Keyboard.ScanCodeShort = chr;
            input[0].Group.Keyboard.Flags = KeyboardFlags32.Unicode;

            InputDispatcher.DispatchInput(input);
            input[0].Group.Keyboard.Flags = KeyboardFlags32.Keyup | KeyboardFlags32.Unicode;
            InputDispatcher.DispatchInput(input);
        }
    }

    /// <summary>
    /// simultaneous key press
    /// </summary>
    /// <param name="keyShorts"></param>
    public void SimultaneousKeyPress(VirtualKeyShort[] keyShorts)
    {
        var inputs = new INPUT[keyShorts.Length];

        for (var i = 0; i < inputs.Length; i++)
        {
            inputs[i].Type = InputType.Keyboard;
            inputs[i].Group.Keyboard.VirtualKey = keyShorts[i];
            inputs[i].Group.Keyboard.Flags = ((int)keyShorts[i] & 0x0100) == 0x0100 ? (KeyboardFlags32.Extendedkey) : 0;
        }

        InputDispatcher.DispatchInput(inputs);

        for (var i = 0; i < inputs.Length; i++)
        {
            inputs[i].Type = InputType.Keyboard;
            inputs[i].Group.Keyboard.VirtualKey = keyShorts[i];
            inputs[i].Group.Keyboard.Flags = ((int)keyShorts[i] & 0x0100) == 0x0100
                ? (KeyboardFlags32.Keyup | KeyboardFlags32.Extendedkey)
                : KeyboardFlags32.Keyup;
        }
    }

    /// <summary>
    /// simultaneous key down
    /// </summary>
    /// <param name="keyShorts"></param>
    public void SimultaneousKeyDown(VirtualKeyShort[] keyShorts)
    {
        var inputs = new INPUT[keyShorts.Length];

        for (var i = 0; i < inputs.Length; i++)
        {
            inputs[i].Type = InputType.Keyboard;
            inputs[i].Group.Keyboard.VirtualKey = keyShorts[i];
            inputs[i].Group.Keyboard.Flags = ((int)keyShorts[i] & 0x0100) == 0x0100 ? (KeyboardFlags32.Extendedkey) : 0;
        }

        InputDispatcher.DispatchInput(inputs);
    }

    /// <summary>
    /// simultaneous key up
    /// </summary>
    /// <param name="keyShorts"></param>
    public void SimultaneousKeyUp(VirtualKeyShort[] keyShorts)
    {
        var inputs = new INPUT[keyShorts.Length];

        for (var i = 0; i < inputs.Length; i++)
        {
            inputs[i].Type = InputType.Keyboard;
            inputs[i].Group.Keyboard.VirtualKey = keyShorts[i];
            inputs[i].Group.Keyboard.Flags = ((int)keyShorts[i] & 0x0100) == 0x0100
                ? (KeyboardFlags32.Keyup | KeyboardFlags32.Extendedkey)
                : KeyboardFlags32.Keyup;
        }

        InputDispatcher.DispatchInput(inputs);
    }

    /// <summary>
    /// key press
    /// </summary>
    /// <param name="keyShort"></param>
    public void KeyPress(VirtualKeyShort keyShort)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Keyboard;
        input[0].Group.Keyboard.Flags = ((int)keyShort & 0x0100) == 0x0100
            ? (KeyboardFlags32.Extendedkey)
            : 0;
        input[0].Group.Keyboard.VirtualKey = keyShort;
        InputDispatcher.DispatchInput(input);
        input[0].Group.Keyboard.Flags = ((int)keyShort & 0x0100) == 0x0100
            ? (KeyboardFlags32.Keyup | KeyboardFlags32.Extendedkey)
            : KeyboardFlags32.Keyup;
        InputDispatcher.DispatchInput(input);
    }

    /// <summary>
    /// sleep
    /// </summary>
    /// <param name="milliseconds"></param>
    public void Sleep(int milliseconds) => milliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();

    /// <summary>
    /// sleep
    /// </summary>
    /// <param name="timeSpan"></param>
    public void Sleep(TimeSpan timeSpan) => timeSpan.Milliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();
}