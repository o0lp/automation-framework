#nullable enable

using System.Diagnostics;
using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.InputSim.Resources;

/// <summary>
/// A class used for dispatching and sending inputs to the native SendInput method.
/// </summary>
internal class InputDispatcher
{
    /// <summary>
    /// Dispatches the inputs.
    /// </summary>
    /// <param name="inputs"> An <see cref="INPUT"/> array that holds the inputs that should be simulated</param>
    /// <returns> 
    /// A <see cref="bool"/> that indicates wether all inputs were inserted correctly into the input stream of the device
    /// A <see cref="int"/> that indicates how many inputs were successfully inserted into the input stream of the device
    /// A <see cref="int"/> that indicates how many inputs should've been inserted into the input stream of the device
    /// A <see cref="string"/> that holds a message with extra info.
    /// </returns>
    public static (bool?, int?, int?, string?) DispatchInput(INPUT[] inputs)
    {
        var creativeNameLength = NativeMethods.SendInput((uint)inputs.Length, inputs, INPUT.Size);

        if (creativeNameLength is 0)
        {
            InputSim32.Debugger.Log($"At {new StackTrace().GetFrame(1)?.GetMethod()}:\nNone of the inputs were inserted correctly into the Input-Stream of the device.");

            return (false, (int)creativeNameLength, inputs.Length, $"At {new StackTrace().GetFrame(1)?.GetMethod()}:\nNone of the inputs were inserted correctly into the Input-Stream of the device.");
        }

        if (creativeNameLength < inputs.Length)
        {
            InputSim32.Debugger.Log($"At {new StackTrace().GetFrame(1)?.GetMethod()}:\nSome of the inputs were inserted correctly into the Input-Stream of the device.");

            return (false, (int)creativeNameLength, inputs.Length, $"At {new StackTrace().GetFrame(1)?.GetMethod()}:\nSome of the inputs were not inserted correctly into the Input-Stream of the device.");
        }

        if (creativeNameLength != inputs.Length)
        {
            return (null, null, null, null);
        }

        InputSim32.Debugger.Log($"At {new StackTrace().GetFrame(1)?.GetMethod()}:\nAll of the inputs were inserted correctly into the Input-Stream of the device. At");

        return (true, (int)creativeNameLength, inputs.Length, $"At {new StackTrace().GetFrame(1)?.GetMethod()}:\nAll of he inputs were inserted correctly into the Input-Stram of the device.");
    }
}