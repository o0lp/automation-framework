#nullable enable
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Management;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// general extension methods
/// </summary>
public static class GeneralSeleniumExtensions
{
    /// <param name="driverType"></param>
    extension(DriverTypes driverType)
    {
        /// <summary>
        /// A value from the AutomationProcesses enum applicable to the current browser instance
        /// </summary>
        /// <returns>A <see cref="String"/> value</returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public string GetBrowserProcessName() => (driverType switch
        {
            DriverTypes.Chrome => AutomationProcesses.Chrome,
            DriverTypes.Firefox => AutomationProcesses.FireFox,
            DriverTypes.Edge => AutomationProcesses.MsEdge,
            _ => throw new ArgumentOutOfRangeException($"The DriverType \"{driverType.Description()}\" is incorrect in this context! Please ensure that the correct \".runsettings\" file has been selected.")
        }).Description();

        /// <summary>Returns a list all process resources on the local computer that share the specified process name.</summary>
        /// <returns>A list process resources running the specified application or file.</returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public IList<Process> GetDriverProcessList()
        {
            var processName = (driverType switch
            {
                DriverTypes.Chrome => AutomationProcesses.ChromeDriver,
                DriverTypes.Firefox => AutomationProcesses.GeckoDriver,
                DriverTypes.Edge => AutomationProcesses.MsEdgeDriver,
                _ => throw new ArgumentOutOfRangeException($"The DriverType \"{driverType.Description()}\" is incorrect in this context! Please ensure that the correct \".runsettings\" file has been selected.")
            }).Description();
            return Process.GetProcessesByName(processName);
        }
    }

    /// <summary>
    /// Get the child processes for a given process by querying
    /// the management system objects for any process that has the
    /// id of the current process listed as it's ParentProcessId
    /// </summary>
    /// <param name="parentProcess"></param>
    /// <returns>Returns the enumerator, which supports a simple iteration over a <see cref="Process"/> collection</returns>
    public static IList<Process> GetChildProcesses(this Process parentProcess)
    {
        var children = new List<Process>();

        try
        {
            var query = $"Select ProcessID from Win32_Process Where ParentProcessID={parentProcess.Id}";
            using var mos = new ManagementObjectSearcher(query);

            foreach (var o in mos.Get())
            {
                try
                {
                    var mo = (ManagementObject)o;
                    var processId = Convert.ToInt32(mo["ProcessID"]);
                    var process = Process.GetProcessById(processId);

                    // ensure the current process is still live
                    if (!process.HasExited)
                    {
                        children.Add(process);
                    }
                } catch (ArgumentException)
                {
                    // Process may have exited between query and retrieval
                } catch (InvalidOperationException)
                {
                    // Process access denied or no longer exists
                }
            }
        } catch (Exception)
        {
            // Return empty list if WMI query fails (e.g., on non-Windows platforms or insufficient permissions)
            return children;
        }

        return children;
    }

    /// <summary>
    /// Convert image to a Base64Encoded string
    /// </summary>
    /// <param name="bitmap"></param>
    /// <param name="imageFormat"></param>
    /// <returns>A <see cref="String"/> value.</returns>
    public static string ImageToBase64String(this Image bitmap, ImageFormat imageFormat)
    {
        var byteArray = bitmap.ConvertImageToByteArray(imageFormat);
        return Convert.ToBase64String(byteArray);
    }

    /// <summary>
    /// Gets a list of properties of the current Type.
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="seleniumBase"></param>
    public static void ListObjectProperties(this object obj, SeleniumBase seleniumBase)
    {
        obj
            .GetType()
            .GetProperties()
            .ForEach(pi =>
            {
                var value = pi.GetValue(obj, null);

                if (value!.ToString().IsNullOrEmpty())
                {
                    return;
                }

                seleniumBase.WriteEvent(LogEventType.Information, $"\"{pi.Name}\": \"{pi.GetValue(obj, null)}\"");
            });
    }

    /// <summary>
    /// Convert a screenshot/image to a byte array
    /// </summary>
    /// <param name="img"></param>
    /// <param name="imageFormat"></param>
    /// <returns>An array of <see cref="byte"/> values.</returns>
    private static byte[] ConvertImageToByteArray(this Image img, ImageFormat imageFormat)
    {
        using var stream = new MemoryStream();

        img.Save(stream, imageFormat);
        stream.Position = 0;
        var byteBuffer = stream.ToArray();
        stream.Close();
        return byteBuffer;
    }

    /// <summary>
    /// Converts select options to an IList of <see cref="SelectOption"/> objects
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// <param name="optValue"></param>
    /// <param name="optText"></param>
    /// <returns>An <see cref="IList{T}"/> collection of <see cref="SelectOption"/>SelectOptions</returns>
    public static IList<SelectOption> ToSelectOptionList<T>(
        this IEnumerable<T> list,
        Func<T, string> optValue,
        Func<T, string> optText) => [.. list.Select(opt => new SelectOption
    {
        Text = optText(opt),
        Value = optValue(opt)
    })];
}