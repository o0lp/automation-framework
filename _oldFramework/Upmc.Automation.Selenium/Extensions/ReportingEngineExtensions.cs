using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// Provides extension methods for reporting engine functionality, including screenshot capture and test step logging.
/// </summary>
public static class ReportingEngineExtensions
{
    /// <summary>
    /// Extension methods for <see cref="SeleniumBase"/> to support reporting and screenshot capture.
    /// </summary>
    /// <param name="seleniumBase">The SeleniumBase instance to extend.</param>
    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Adds the specified file path to the TestResult.ResultFileNames list for the currently executing test.
        /// </summary>
        /// <param name="file">The path to the test result file to add.</param>
        public void AddTestResultFile(string file)
        {
            if (!File.Exists(file))
            {
                return;
            }

            seleniumBase.TestContext.AddResultFile(file);
        }

        /// <summary>
        /// Captures a screenshot if <paramref name="captureScreenShot"/> is true and the WebDriver is available.
        /// </summary>
        /// <param name="captureScreenShot">Whether to capture a screenshot.</param>
        public void CaptureScreenShot(bool captureScreenShot)
        {
            try
            {
                if (!captureScreenShot || seleniumBase.WebDriver is null)
                {
                    return;
                }

                seleniumBase.TakeScreenShot();
            } catch (ObjectDisposedException)
            {
                // ignored
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"[Exception] CaptureScreenShot -> {ex}");
            }
        }

        /// <summary>
        /// Appends a test step to the current test report
        /// </summary>
        /// <param name="testStepAction"></param>
        /// <param name="takeScreenShot"></param>
        /// <param name="isFatalOrInconclusive"></param>
        /// <param name="callerName">
        ///     The name of the calling method (automatically supplied).
        /// </param>
        public void CreateTestStepLogEventAction(string testStepAction,
            bool takeScreenShot,
            bool isFatalOrInconclusive = false,
            [CallerMemberName] string callerName = "") => seleniumBase.WriteEvent(LogEventType.TestStep, testStepAction, takeScreenShot, isFatalOrInconclusive, callerName);

        /// <summary>
        /// Gets a <see cref="T:OpenQA.Selenium.Screenshot" /> object representing the image of the page on the screen.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="fName"></param>
        public void TakeScreenShot(string folder = null, string fName = null)
        {
            try
            {
                var browser = seleniumBase.DriverType.Description();
                var directory = (folder is null
                    ? seleniumBase.TestResultsDirectoryInfo
                    : Directory.CreateDirectory(folder)).FullName;
                var fileName = fName ?? $"{seleniumBase.TestName}_{browser}_{Iterator++.PadNumericValue()}.png";
                var filePath = Path.Combine(directory, fileName);
                var format = SetImageFormat(seleniumBase.ScreenShotFormatFileExtension);
                var fullFileName = File.Exists(filePath)
                    ? filePath.Replace(".png", $"_{Iterator + 1.PadNumericValue()}.png")
                    : filePath;

                switch (seleniumBase.AutomationTestType)
                {
                    case AutomationTestTypes.MOBILE:
                        ((ITakesScreenshot)seleniumBase.WebDriver).GetScreenshot().SaveAsFile(fullFileName);
                        break;
                    case AutomationTestTypes.WEB:
                    case AutomationTestTypes.WEB_NO_ASSEM_INIT:
                        switch (true)
                        {
                            case { } when seleniumBase.AlertIsVisible():
                                if (seleniumBase.OnPremAgent)
                                {
                                    seleniumBase.WriteEvent(LogEventType.Warning,
                                        $"An alert is visible but it is not possible to capture an image on {seleniumBase.MachineName}!",
                                        false);
                                    break;
                                }

                                CopyImageFromScreen(seleniumBase.BrowserWindow).Save(fullFileName, format);
                                break;
                            case { } when seleniumBase.CaptureScreenShots:
                            case { } when seleniumBase.OnPremAgent:
                            case { } when seleniumBase.UseITakeScreenShots:
                                ((ITakesScreenshot)seleniumBase.WebDriver).GetScreenshot().SaveAsFile(fullFileName);
                                break;
                            default:
                                CopyImageFromScreen(seleniumBase.BrowserWindow).Save(fullFileName, format);
                                seleniumBase.AddTestResultFile(fullFileName);
                                break;
                        }

                        break;
                    default:
                        return;
                }

                seleniumBase.AddTestResultFile(fullFileName);
            } catch (StackOverflowException ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"A StackOverflowException occurred while trying to capture a screen shot! {ex}", false);
            } catch (Win32Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"A Win32Exception occurred while trying to capture a screen shot! {ex}", false);
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"An Exception has occurred while trying to capture a screen shot: {ex}", false);
            }
        }

        /// <summary>
        /// Writes the specified log event to the test log
        /// </summary>
        /// <param name="logEventType"></param>
        /// <param name="event"></param>
        /// <param name="takeScreenShot"></param>
        /// <param name="isFatalOrInConclusive"></param>
        /// <param name="callerName"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <summary>
        /// Writes the specified log event to the test log.
        /// </summary>
        public void WriteEvent(LogEventType logEventType,
            string @event,
            bool takeScreenShot = true,
            bool isFatalOrInConclusive = false,
            [CallerMemberName] string callerName = "")
        {
            var logLevel = SetReportLogLevel(logEventType);
            var message = FormatReportMessage(logLevel, $"{callerName} ► {@event}");

            switch (logEventType)
            {
                case LogEventType.Assertion:
                case LogEventType.Debug:
                case LogEventType.Event:
                case LogEventType.Information:
                case LogEventType.TestStep:
                    LogEvent(seleniumBase, logLevel, message, takeScreenShot);
                    return;
                case LogEventType.AssertionFailed:
                case LogEventType.Error:
                case LogEventType.Exception:
                case LogEventType.Fatal:
                case LogEventType.Inconclusive:
                case LogEventType.ScreenShot:
                    LogEvent(seleniumBase, logLevel, message, takeScreenShot, isFatalOrInConclusive);
                    return;
                case LogEventType.Warning:
                    LogEvent(seleniumBase, logLevel, message, takeScreenShot, false, isFatalOrInConclusive);
                    return;
                default:
                    message = $"LogEventType {nameof(logEventType)} is out of range in this context!";
                    throw new ArgumentOutOfRangeException(nameof(logEventType), logEventType, message);
            }
        }

        /// <summary>
        /// Appends a <paramref name="message"/> to the log output, annotating the
        /// <paramref name="logLevel"/>
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="message"></param>
        /// <param name="takeScreenShot"></param>
        /// <param name="isFatal"></param>
        /// <param name="isInconclusive"></param>
        public void WriteLine(ReportLogLevel logLevel,
            string message,
            bool takeScreenShot = true,
            bool isFatal = false,
            bool isInconclusive = false) => LogEvent(seleniumBase, logLevel, message, takeScreenShot, isFatal, isInconclusive);
    }

    /// <summary>
    /// Wrapper to handle writing to console from static contexts for which seleniumBase is not available
    /// </summary>
    /// <param name="logLevel"></param>
    /// <param name="event"></param>
    /// <param name="callerName"></param>
    /// <summary>
    /// Writes a log event to the console from static contexts where seleniumBase is not available.
    /// </summary>
    public static void WriteToConsole(
        this ReportLogLevel logLevel,
        string @event,
        [CallerMemberName] string callerName = "")
    {
        var dt = DateTime.Now;
        var message = FormatReportMessage(logLevel, $"{callerName} ► {@event}");

        Console.WriteLine($"{dt.ConvertToFormattedDate("MMM/dd HH:mm:ss.fff")} {message}");
    }

    private static void AddTestReportEntry(
        SeleniumBase seleniumBase,
        ReportLogLevel logLevel,
        string message,
        bool takeScreenShot = true)
    {
        try
        {
            seleniumBase?.ReportEngine?.AddNewStepStatus(logLevel, message, takeScreenShot);
        } catch (Exception e)
        {
            seleniumBase?.WriteLine(ReportLogLevel.EXCEPTION, $"{e}", false, false, true);
        }
    }

    /// <summary>
    /// Performs a gdi "Bitbit" operation with the given size to take a screen capture of the entire viewport
    /// </summary>
    /// <param name="window"></param>
    /// <returns></returns>
    private static Bitmap CopyImageFromScreen(BrowserWindow window)
    {
        try
        {
            var bitmap = new Bitmap(window.WindowSize.Width, window.WindowSize.Height);
            var size = new Size(bitmap.Width, bitmap.Height);
            var x = window.WindowPosition.X;
            var y = window.WindowPosition.Y;
            using var graphics = Graphics.FromImage(bitmap);

            graphics.CopyFromScreen(x, y, 0, 0, size);
            return bitmap;
        } catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private static int Iterator { get; set; }

    private static string FormatReportMessage(ReportLogLevel logLevel, string message) => $"[{logLevel}] {message}";

    private static void LogEvent(
        SeleniumBase seleniumBase,
        ReportLogLevel logLevel,
        string message,
        bool takeScreenShot = true,
        bool isFatal = false,
        bool isInconclusive = false)
    {
        var dt = DateTime.Now;
        var logEvent = $"{dt.ConvertToFormattedDate("MMM/dd HH:mm:ss.fff")} {message}";

        // output to console otherwise the event will not be added to the .trx file
        Console.WriteLine(logEvent);

        if (seleniumBase.UseReportingEngine)
        {
            AddTestReportEntry(seleniumBase, logLevel, logEvent, takeScreenShot);
        } else
        {
            seleniumBase.CaptureScreenShot(takeScreenShot);
        }

        if (isFatal)
        {
            Assert.Fail(logEvent);
        } else if (isInconclusive)
        {
            Assert.Inconclusive(logEvent);
        }
    }

    /// <summary>
    /// Sets the image format used to save screenshots
    /// </summary>
    /// <param name="fileExtension"></param>
    /// <returns>A <see cref="T:ImageFormat">ImageFormat</see></returns>
    private static ImageFormat SetImageFormat(string fileExtension)
    {
        return fileExtension switch
        {
            not null when fileExtension.HasValue("bmp") => ImageFormat.Bmp,
            not null when fileExtension.HasValue("gif") => ImageFormat.Gif,
            not null when fileExtension.HasValue("jpg") => ImageFormat.Jpeg,
            not null when fileExtension.HasValue("jpeg") => ImageFormat.Jpeg,
            not null when fileExtension.HasValue("tif") => ImageFormat.Tiff,
            not null when fileExtension.HasValue("tiff") => ImageFormat.Tiff,
            _ => ImageFormat.Png
        };
    }

    private static ReportLogLevel SetReportLogLevel(LogEventType logEventType) => logEventType switch
    {
        LogEventType.Assertion => ReportLogLevel.PASS,
        LogEventType.AssertionFailed => ReportLogLevel.FAIL,
        LogEventType.Debug => ReportLogLevel.DEBUG,
        LogEventType.Error => ReportLogLevel.FAIL,
        LogEventType.Event => ReportLogLevel.LOG,
        LogEventType.Exception => ReportLogLevel.EXCEPTION,
        LogEventType.Fatal => ReportLogLevel.FATAL,
        LogEventType.Inconclusive => ReportLogLevel.INCONCLUSIVE,
        LogEventType.Information => ReportLogLevel.INFORMATION,
        LogEventType.ScreenShot => ReportLogLevel.SCREENSHOT,
        LogEventType.TestStep => ReportLogLevel.TESTSTEP,
        LogEventType.Warning => ReportLogLevel.WARN,
        _ => throw new ArgumentOutOfRangeException(nameof(logEventType), logEventType, $"LogEventType {nameof(logEventType)} is out of range in this context!")
    };
}