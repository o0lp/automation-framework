using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class ReportingEngineExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can capture a screenshot")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void CaptureScreenShot()
    {
        var dirInfo = TestResultsDirectoryInfo;
        var dt = DateTime.Now;
        var expected = dirInfo.GetFiles().Length;

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable);
        Sa.ShouldNotThrowException(TestActions);

        var actual = dirInfo
            .GetFiles()
            .FirstOrDefault(f => f.Extension.HasValue(".png") && f.CreationTime > dt);

        Sa.ShouldNotBeNull(actual!);
        return;
        void TestActions()
        {
            var condition = new Func<IWebDriver, bool>(_ => dirInfo.GetFiles().Length > expected);

            this.CaptureScreenShot(true);
            this.WaitFor(condition);
        }
    }

    [TestMethod, Description("Can use the CreateTestStepLogEventAction extension method to add a test step in the current report")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void CreateTestStepLogEventAction()
    {
        const string testStep = "because it was expected that the Action class could be used to add a test step in the current report";

        FluentActions.Invoking(Action)
            .Should()
            .NotThrow();
        return;
        void Action() => this.CreateTestStepLogEventAction(testStep, true);
    }

    [TestMethod, Description("Can write an action or event to the test log/report")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine)]
    public void WriteEvent()
    {
        var logEventTypes = new List<LogEventType>
        {
            LogEventType.Assertion,
            LogEventType.AssertionFailed,
            LogEventType.Debug,
            LogEventType.Error,
            LogEventType.Exception,
            LogEventType.Fatal,
            LogEventType.Inconclusive,
            LogEventType.Information,
            LogEventType.TestStep,
            LogEventType.Warning
        };

        logEventTypes.ForEach(logEventType =>
        {
            FluentActions.Invoking(TestAction)
                .Should()
                .NotThrow("because the WriteEvet extension method was not expected to cause an exception");
            Sa.DecrementAssertionErrorCount();
            Sa.DecrementAssertionWarningCount();
            return;

            void TestAction() => this.WriteEvent(logEventType, $"Should write a \"{logEventType}\" LogEventType to the test log/report", false);
        });
    }

    [TestMethod, Description("Can write to the test report by calling the WriteLine extension with the applicable ReportLogLevel")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine)]
    public void WriteLine()
    {
        var logLevels = new List<ReportLogLevel>
        {
            ReportLogLevel.DEBUG,
            ReportLogLevel.ERROR,
            ReportLogLevel.EXCEPTION,
            ReportLogLevel.FATAL,
            ReportLogLevel.INCONCLUSIVE,
            ReportLogLevel.LOG,
            ReportLogLevel.PASS,
            ReportLogLevel.WARN,
            ReportLogLevel.FAIL,
            ReportLogLevel.TESTSTEP
        };

        logLevels
            .ForEach(logLevel =>
            {
                Sa.ShouldNotThrowException(TestAction, "because the WriteLine extension method was not expected to cause an exception");
                Sa.DecrementAssertionErrorCount();
                Sa.DecrementAssertionWarningCount();
                return;
                void TestAction() => this.WriteLine(logLevel, $"Should write a \"{logLevel}\" ReportLogLevel entry to the test log/report", false);
            });
    }

    [TestMethod, Description("Can write lines of text to the test log")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine)]
    public void WriteToConsole()
    {
        var message = $"WriteToConsole ► {GeneralExtensions.GetNewGuidAsString()}";

        Sa.ShouldNotThrowException(Action);
        return;
        void Action() => ReportLogLevel.LOG.WriteToConsole(message);
    }
}