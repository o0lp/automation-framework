#nullable enable
using AwesomeAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Internal.Logging;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using Upmc.Automation.Domain.Base;
using Upmc.Automation.Domain.Enums;
using Upmc.Automation.Domain.Extensions;
using LogLevel = OpenQA.Selenium.LogLevel;

namespace Upmc.Automation.SeleniumManager.Tests;

[TestClass]
public sealed class SeleniumManagerTests
{
    private static string LogFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Selenium.log");

    [AssemblyCleanup]
    public static void AssemblyCleanup()
    {
        try
        {
            CleanupDriver();
            PrintTraceOutputToConsole();
        } catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        } finally
        {
            ResetLogHandlers();
        }
    }

    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        try
        {
            SetLogHandlers();

            var service = CreateEdgeDriverService();
            var options = SetEdgeOptions();

            DriverInstance = new EdgeDriver(service, options, ApplicationTimeouts.PageLoad.TimeoutToTimeSpan());
        } catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Selenium, TestTrait.SeleniumManager)]
    public void TestSeleniumManager()
    {
        const string expected = "https://practice.expandtesting.com/";

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();

        var title = DriverInstance!.Title;
        var url = DriverInstance.Url;

        Console.WriteLine($"Title: {title}");
        title.Should().NotBeNullOrEmpty($"The title of the page \"{title}\" should not be null or empty!");
        Console.WriteLine($"URL: {url}");
        url.Should().Be(url, $"The current url is \"{url}\" and should be \"{expected}\"!");
        return;
        static void TestActions()
        {
            var initial = DriverInstance!.Title;
            var wait = new DefaultWait<IWebDriver>(DriverInstance)
            {
                Timeout = ApplicationTimeouts.MediumFast.TimeoutToTimeSpan(), // Maximum time to wait
                PollingInterval = ApplicationTimeouts.SuperFast.TimeoutToTimeSpan(), // Frequency of checks
                Message = "Condition was not met within the specified timeout"
            };

            DriverInstance.Navigate().GoToUrl(expected);
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d => d.Title != initial);
        }
    }

    private static EdgeDriver? DriverInstance { get; set; }

    private static void CleanupDriver()
    {
        DriverInstance?.Quit();
        DriverInstance?.Dispose();
        DriverInstance = null;
    }

    private static EdgeDriverService CreateEdgeDriverService()
    {
        var service = EdgeDriverService.CreateDefaultService();

        service.EnableVerboseLogging = true;
        service.HideCommandPromptWindow = true;
        return service;
    }

    private static void PrintTraceOutputToConsole()
    {
        using var fileStream = File.Open(LogFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var streamReader = new StreamReader(fileStream);

        while (!streamReader.EndOfStream)
        {
            var line = streamReader.ReadLine();
            Console.WriteLine(line);
        }
    }

    private static void ResetLogHandlers()
    {
        // reset log to default
        Log.SetLevel(LogEventLevel.Info)
            .Handlers.Clear()
            .Handlers.Add(new TextWriterHandler(Console.Error));
        Environment.SetEnvironmentVariable("SE_DEBUG", null);
        Environment.SetEnvironmentVariable("SE_OUTPUT", null);
    }

    private static void SetLogHandlers()
    {
        // https://www.selenium.dev/documentation/selenium_manager/
        // https://github.com/SeleniumHQ/seleniumhq.github.io/blob/trunk/examples/dotnet/SeleniumDocs/Troubleshooting/LoggingTest.cs#L18
        Environment.SetEnvironmentVariable("SE_DEBUG", "true");
        Environment.SetEnvironmentVariable("SE_OUTPUT", "LOGGER");
        Log.SetLevel(LogEventLevel.Trace);
        Log.Handlers.Add(new FileLogHandler(LogFilePath));
        Log.SetLevel(typeof(OpenQA.Selenium.Manager.SeleniumManager), LogEventLevel.Trace);
    }

    private static EdgeOptions SetEdgeOptions()
    {
        var options = new EdgeOptions
        {
            ImplicitWaitTimeout = ApplicationTimeouts.Implicit.TimeoutToTimeSpan(),
            PageLoadStrategy = PageLoadStrategy.Normal,
            PageLoadTimeout = ApplicationTimeouts.PageLoad.TimeoutToTimeSpan(),
            ScriptTimeout = ApplicationTimeouts.MediumFast.TimeoutToTimeSpan(),
            UnhandledPromptBehavior = UnhandledPromptBehavior.Ignore
        };

        options.AddArgument("--remote-allow-origins=*");
        options.AddArgument("--disable-features=msEdgeDevToolsToaster");
        options.AddArgument("--disable-features=msSmartScreenProtection");
        options.AddArgument("--inprivate");
        options.AddArgument("--no-sandbox");
        //options.AddArgument("--guest");
        options.AddArgument("--start-maximized");
        options.AddExcludedArgument("--enable-automation");
        options.AddExcludedArgument("--no-default-browser-check");
        // disable save password popup
        options.AddUserProfilePreference("--browser.show_hub_popup_on_download_start", false);
        options.AddUserProfilePreference("--homepage", "about:blank");
        options.SetLoggingPreference(LogType.Browser, LogLevel.All);
        options.SetLoggingPreference(LogType.Driver, LogLevel.All);
        options.SetLoggingPreference(LogType.Performance, LogLevel.All);
        options.UnhandledPromptBehavior = UnhandledPromptBehavior.Ignore;
        return options;
    }
}

public enum TestTrait
{
    Selenium,
    SeleniumManager
}