using System.Diagnostics;

namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Factory for creating and managing WebDriver instances and related processes.
/// </summary>
public class WebDriverFactory(DateTime testRunStartTime) : IWebDriverFactory
{
    /// <summary>
    /// Gets the count of browser processes for the specified driver type started after the given time.
    /// </summary>
    /// <param name="driverType">The driver type.</param>
    /// <param name="startTime">The start time to filter processes.</param>
    /// <returns>The count of browser processes.</returns>
    public static int BrowserProcessCount(DriverTypes driverType, DateTime startTime)
    {
        var processName = driverType.GetBrowserProcessName();
        return Process.GetProcessesByName(processName).Count(p => p.StartTime > startTime);
    }

    /// <summary>
    /// Creates a new event firing WebDriver instance with event listeners.
    /// </summary>
    /// <returns>The configured <see cref="EventFiringWebDriver"/> instance.</returns>
    public EventFiringWebDriver CreateEventFiringWebDriverInstance()
    {
        CleanupStaleDriverProcesses();
        DriverTypeInstance = true switch
        {
            { } when AutomationTestType is AutomationTestTypes.MOBILE => Platform switch
            {
                Platforms.Android => new AndroidDriverTypeInstance().Create(),
                Platforms.Apple => new IosDriverTypeInstance().Create(),
                Platforms.Windows => throw new ArgumentOutOfRangeException(nameof(Platform), DriverTypesNoneException),
                _ => throw new ArgumentOutOfRangeException(nameof(Platform), DriverTypesNoneException)
            },
            { } when AutomationTestType is AutomationTestTypes.WEB or AutomationTestTypes.WEB_NO_ASSEM_INIT => DriverType switch
            {
                DriverTypes.Chrome => new ChromeDriverTypeInstance().Create(),
                DriverTypes.Edge => new EdgeDriverTypeInstance().Create(),
                DriverTypes.Firefox => new FirefoxDriverTypeInstance().Create(),
                _ => throw new ArgumentOutOfRangeException(nameof(DriverType), DriverTypesNoneException)
            },
            _ => throw new ArgumentOutOfRangeException(DriverTypesNoneException)
        };

        // Defensive null check to prevent NullReferenceException
        if (DriverTypeInstance?.WebDriver is null)
        {
            throw new InvalidOperationException("Failed to create WebDriver instance: DriverTypeInstance.WebDriver is null");
        }

        WebDriver = AutomationTestType is AutomationTestTypes.MOBILE
            ? DriverTypeInstance.WebDriver
            : SetEventListeners(DriverTypeInstance.WebDriver);
        return WebDriver;
    }

    /// <summary>
    /// Destroys the WebDriver instance and associated processes started after the given time.
    /// </summary>
    /// <param name="startTime">The start time to filter processes.</param>
    public void Destroy(DateTime startTime)
    {
        if (WebDriver is null)
        {
            var count = BrowserProcessCount(DriverType, startTime);

            ReportLogLevel.INFORMATION.WriteToConsole($"Disposing of {count} {DriverType.Description()} driver processes");
            EndCurrentWebDriverProcesses(DriverTypeInstance);
            return;
        }

        WebDriver.Quit();
        WebDriver.Dispose();
        WebDriver = null;
    }

    private AutomationTestTypes AutomationTestType => SeleniumSettings.SELENIUM_TEST_TYPE;
    private DriverTypes DriverType => SeleniumSettings.SELENIUM_DRIVER_TYPE;
    private DateTime TestRunStartTime => testRunStartTime;
    private EventFiringWebDriver WebDriver { get; set; }
    private Platforms Platform => SeleniumSettings.APPIUM_DEVICE_PLATFORM;

    /// <summary>
    /// Gets or sets the current WebDriver type instance used for browser automation.
    /// </summary>
    public WebDriverType DriverTypeInstance { get; set; }

    private void CleanupStaleDriverProcesses()
    {
        var procList = GetListOfAutomationProcesses;
        KillStaleWebDriverProcess(procList, TestRunStartTime);
    }

    private string DriverTypesNoneException => $"Although the AutomationTestType is defined as \"{AutomationTestType.Description()}\", " +
                                               $"the DriverType \"{DriverType.Description()}\" is incorrect in this context! Please check that the " +
                                               $"correct \".runsettings\" file has been selected and that the TestRunParameters node includes " +
                                               $"a \"browserType\" field.";

    /// <summary>
    /// Gets a list of process ids for the current parent driver process,
    /// and terminates the associated child processes, waiting while the
    /// associated process exits.
    /// </summary>
    /// <param name="driverType">The driver type instance.</param>
    public void EndCurrentWebDriverProcesses(WebDriverType driverType)
    {
        if (driverType is null)
        {
            return;
        }

        var driverProcess = Process.GetProcessById(driverType.ProcessId);
        var processList = driverProcess.GetChildProcesses();

        KillProcessList(processList);
        KillProcess(driverProcess);
    }
    private AutomationProcesses GetListOfAutomationProcesses => DriverType switch
    {
        DriverTypes.Chrome => AutomationProcesses.ChromeDriver,
        DriverTypes.Edge => AutomationProcesses.MsEdgeDriver,
        DriverTypes.Firefox => AutomationProcesses.GeckoDriver,
        _ => AutomationProcesses.ChromeDriver
    };

    private static void KillProcess(Process process)
    {
        try
        {
            if (process.HasExited)
            {
                return;
            }

            ReportLogLevel.INFORMATION.WriteToConsole($"Ending the \"{process.ProcessName}\" process [StartTime {process.StartTime}]...");
            process.Kill();
            process.WaitForExit();
        } catch (Exception e)
        {
            ReportLogLevel.ERROR.WriteToConsole(e.Message);
        }
    }

    private static void KillProcessList(IEnumerable<Process> processes)
    {
        processes
            .ToList()
            .ForEach(proc =>
            {
                try
                {
                    if (proc.HasExited)
                    {
                        return;
                    }

                    ReportLogLevel.INFORMATION.WriteToConsole($"Ending the \"{proc.ProcessName}\" process [StartTime {proc.StartTime}]...");
                    proc.Kill();
                    proc.WaitForExit();
                } catch (Exception e)
                {
                    ReportLogLevel.ERROR.WriteToConsole(e.Message);
                }
            });
    }

    private static void KillSpecifiedProcesses(IEnumerable<string> processes) => processes
        .SelectMany(Process.GetProcessesByName)
        .ForEach(proc =>
        {
            try
            {
                if (proc.HasExited)
                {
                    return;
                }

                KillProcess(proc);
            } catch (Exception e)
            {
                ReportLogLevel.ERROR.WriteToConsole(e.Message);
            }
        });

    private static void KillStaleWebDriverProcess(AutomationProcesses automationProcess, DateTime startTime)
    {
        try
        {
            var pName = automationProcess.Description().ToLower();
            var procList = Process
                .GetProcesses()
                .Where(p => p.ProcessName.ToLower().HasValue(pName) &&
                            p.StartTime.ToLocalTime() < startTime.ToLocalTime() &&
                            !p.HasExited)
                .Select(proc => proc.ProcessName)
                .ToList();

            KillSpecifiedProcesses(procList);
        } catch (Exception e)
        {
            ReportLogLevel.ERROR.WriteToConsole(e.Message);
        }
    }

    private static EventFiringWebDriver SetEventListeners(EventFiringWebDriver driver)
    {
        driver.ElementValueChanging += DefaultWebDriverEventListener.OnElementValueChanging;
        driver.ElementValueChanged += DefaultWebDriverEventListener.OnElementValueChanged;
        driver.ElementClicking += DefaultWebDriverEventListener.OnElementClicking;
        driver.ElementClicked += DefaultWebDriverEventListener.OnElementClicked;
        driver.Navigated += DefaultWebDriverEventListener.OnNavigatedTo;
        driver.OpenBlankPage();
        return driver;
    }
}