using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Runtime.InteropServices;

namespace Upmc.Automation.Selenium.Reporting;

/// <summary>
/// reporting engine
/// </summary>
public class ReportingEngine
{
    /// <summary>
    /// reporting engine constructor
    /// </summary>
    /// <param name="seleniumBase"></param>
    public ReportingEngine(SeleniumBase seleniumBase)
    {
        SeleniumBaseInstance = seleniumBase;
        BaseTestContext = seleniumBase.TestContext;
        CaptureScreenShots = SeleniumSettings.SELENIUM_CAPTURE_SCREENSHOTS;
        InitializeNewReport();
    }

    /// <summary>
    /// add new step status
    /// </summary>
    /// <param name="logLevel"></param>
    /// <param name="message"></param>
    /// <param name="takeScreenShot"></param>
    public void AddNewStepStatus(
        ReportLogLevel logLevel,
        string message,
        bool takeScreenShot)
    {
        CurrentStep = message;
        CurrentStepNumber = _testStepNumber++;
        AddStep(logLevel);
        AddStepStatus(logLevel, message, takeScreenShot);
    }

    /// <summary>
    /// compile summary report
    /// </summary>
    public void CompileSummaryReport()
    {
        CurrentFeature = CurrentScenario;
        ScenarioExecutionEndTime = CurrentDateTime;
        AddScenario();
        _testStepNumber = 0;
        PublishSummaryReport();
    }

    private const string ScreenShots = "ScreenShots";
    private static readonly List<Scenario> Scenarios = [];
    private static readonly List<Feature> Features = [];
    private static readonly List<TestStep> TestSteps = [];
    private static int _testStepNumber;
    private static int CurrentStepNumber { get; set; }
    private static int DataRowCounter { get; set; }
    private static int Failed => GetFeatureCount(ReportLogLevel.FAIL);
    private static int Inconclusive => GetFeatureCount(ReportLogLevel.INCONCLUSIVE);
    private static int Iterator { get; set; }
    private static int Passed => GetFeatureCount(ReportLogLevel.PASS);
    private static bool CaptureScreenShots { get; set; }
    private bool IsSummaryReportGenerated { get; set; }
    private static bool IsTakeNoScreenshots { get; set; }
    private static SeleniumBase SeleniumBaseInstance { get; set; }
    private static DateTimeOffset CurrentDateTime => DateTimeOffset.Now;
    private static DateTimeOffset FeatureExecutionBeginTime { get; set; }
    private static DateTimeOffset FeatureExecutionEndTime { get; set; }
    private static DateTimeOffset ScenarioExecutionBeginTime { get; set; }
    private static DateTimeOffset ScenarioExecutionEndTime { get; set; }
    private static DateTimeOffset TestRunExecutionBeginTime { get; set; }
    private static DateTimeOffset TestRunExecutionEndTime { get; set; }
    private static TestContext BaseTestContext { get; set; }
    private static Platforms DevicePlatform { get; set; }
    private static string Environment { get; set; }
    private static string Browser { get; set; }
    private static string CurrentFeature { get; set; }
    private static string CurrentScenario { get; set; }
    private static string CurrentStep { get; set; }
    private static string CurrentAssemblyName { get; set; }
    private static string ScenarioFileName { get; set; }
    private static string ScenarioResultFileName { get; set; }
    private static string ScenarioResultPath { get; set; }
    private static string Server => System.Environment.MachineName;
    private static string SummaryReportPath { get; set; }
    private static string RunReportPath { get; set; }

    private static void AddFeature()
    {
        FeatureExecutionBeginTime = CurrentDateTime;

        if (Features.Any(f => f.FeatureName.HasValue(CurrentFeature)))
        {
            return;
        }

        var inconclusiveCount = Scenarios.Count(sc => sc.InconclusiveCount is not 0);
        var failCount = Scenarios.Count(sc => sc.FailCount is not 0);   //Scenarios.Count - passCount;
        var passCount = Scenarios.Count(sc => sc.ScenarioPassed);
        var warningCount = Scenarios.Sum(sc => sc.WarningCount);
        var sc = new List<Scenario>();

        Scenarios.ForEach(s => sc.Add(s));
        Features.Add(new Feature
        {
            FeatureName = CurrentFeature,
            Scenarios = sc,
            PassCount = passCount,
            FailCount = failCount,
            InconclusiveCount = inconclusiveCount,
            WarningCount = warningCount,
            FeaturePassed = failCount + inconclusiveCount is 0,
            FeatureResultFilePath = ScenarioResultFileName
        });
    }

    private static void AddScenario()
    {
        var testStep = new List<TestStep>();

        TestSteps
            .ForEach(t =>
            {
                t.Status = true switch
                {
                    { } when t.Status is ReportLogLevel.EXCEPTION => ReportLogLevel.FAIL,
                    { } when t.Status is ReportLogLevel.ERROR => ReportLogLevel.FAIL,
                    { } when t.Status is ReportLogLevel.FAIL => ReportLogLevel.FAIL,
                    { } when t.Status is ReportLogLevel.FATAL => ReportLogLevel.FAIL,
                    { } when t.Status is ReportLogLevel.INCONCLUSIVE => ReportLogLevel.INCONCLUSIVE,
                    { } when t.Status is ReportLogLevel.WARN => ReportLogLevel.WARN,
                    { } when t.StepActions.Any(sa => sa.Status is ReportLogLevel.ERROR) => ReportLogLevel.FAIL,
                    { } when t.StepActions.Any(sa => sa.Status is ReportLogLevel.EXCEPTION) => ReportLogLevel.FAIL,
                    { } when t.StepActions.Any(sa => sa.Status is ReportLogLevel.FAIL) => ReportLogLevel.FAIL,
                    { } when t.StepActions.Any(sa => sa.Status is ReportLogLevel.FATAL) => ReportLogLevel.FAIL,
                    { } when t.StepActions.Any(sa => sa.Status is ReportLogLevel.WARN) => ReportLogLevel.WARN,
                    { } when BaseTestContext.CurrentTestOutcome is UnitTestOutcome.Passed => ReportLogLevel.PASS,
                    { } when BaseTestContext.CurrentTestOutcome is UnitTestOutcome.Failed => ReportLogLevel.FAIL,
                    _ => ReportLogLevel.PASS
                };
                testStep.Add(t);
            });

        var failed = testStep.Count(s => s.Status is ReportLogLevel.FAIL);
        var inconclusive = testStep.Count(s => s.Status is ReportLogLevel.INCONCLUSIVE);
        var passed = testStep.Count - (failed + inconclusive);
        var warnings = testStep.Count(s => s.Status is ReportLogLevel.WARN);

        Scenarios.Add(new Scenario
        {
            ScenarioName = CurrentScenario,
            Steps = testStep,
            FeatureName = CurrentFeature,
            PassCount = passed,
            FailCount = failed,
            InconclusiveCount = inconclusive,
            WarningCount = warnings,
            ExecutionBeginTime = ScenarioExecutionBeginTime,
            ExecutionEndTime = ScenarioExecutionEndTime,
            ScenarioPassed = failed + inconclusive is 0
        });
    }

    private static void AddStep(ReportLogLevel logLevel) => TestSteps.Add(new TestStep
    {
        ScenarioName = CurrentScenario,
        Status = logLevel,
        StepName = CurrentStep,
        StepNumber = CurrentStepNumber
    });

    private static void AddStepStatus(
        ReportLogLevel logLevel,
        string message,
        bool takeScreenShot)
    {
        var testStep = TestSteps.FirstOrDefault(z => z.StepNumber == CurrentStepNumber && z.StepName == CurrentStep);

        if (testStep is null)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Warning, $"Test step {CurrentStepNumber} {CurrentStep} was not found in the TestSteps collection!", false);
            return;
        }

        var screenShot = true switch
        {
            { } when IsTakeNoScreenshots || !takeScreenShot => string.Empty,
            { } when logLevel is ReportLogLevel.EXCEPTION or
                ReportLogLevel.FAIL or
                ReportLogLevel.FATAL or
                ReportLogLevel.INCONCLUSIVE or
                ReportLogLevel.PASS or
                ReportLogLevel.TESTSTEP or
                ReportLogLevel.SCREENSHOT or
                ReportLogLevel.WARN => GenerateScreenShot(logLevel),
            _ => string.Empty
        };

        if (testStep.StepActions is null)
        {
            testStep.StepActions =
            [
                new StepAction
                {
                    Status = logLevel,
                    StatusMessage = message,
                    Screenshot = screenShot
                }
            ];
        } else
        {
            testStep.StepActions.Add(new StepAction
            {
                Status = logLevel,
                StatusMessage = message,
                Screenshot = screenShot
            });
        }
    }

    private static string AppendScreenShot(string screenShot) => ReportTemplates.AppendScreenShotTemplate(screenShot);

    private static string BuildBarChartData() => ReportTemplates.BarChartDataTemplate(Passed, Failed, Inconclusive);

    private static string BuildBarChartTable()
    {
        var total = Passed + Failed + Inconclusive;
        return ReportTemplates.BarChartTableTemplate(CurrentAssemblyName, total, Passed, Failed, Inconclusive);
    }

    private static void ClearScenarios() => Scenarios.Clear();

    private static void ClearTestSteps() => TestSteps.Clear();

    private static string ComposeScreenShotFileName(ReportLogLevel reportLogLevel, string folder)
    {
        var index = Iterator++.PadNumericValue();
        var logLevel = reportLogLevel.ToString().ToPascalCase();
        var screenShot = $"{CurrentScenario.ToPascalCase()}_{logLevel}_{index}.png";

        return File.Exists(Path.Combine(folder, screenShot))
            ? screenShot.Replace(index, $"{Iterator++.PadNumericValue()}")
            : screenShot;
    }

    private static void GenerateDetailedReport()
    {
        try
        {
            var builder = new StringBuilder();
            var feature = Features.Find(s => s.FeatureName.HasValue(CurrentFeature));
            var featurePassed = (feature.FailCount + feature.InconclusiveCount) == 0;
            var detailReportPath = Path.Combine(RunReportPath, CurrentFeature).AddFolder().FullName;
            var detailReportFileName = Path.Combine(detailReportPath, ScenarioFileName);
            var duration = $@"{DateTimeOffset.Now.Subtract(ScenarioExecutionBeginTime).Duration():hh\:mm\:ss\.fff}  (hh: mm:ss.fff)";
            var statusIcon = true switch
            {
                { } when featurePassed => $"{GlyphIcons.OkIcon.Description()} brightgreen",
                { } when feature.InconclusiveCount > 0 => $"{GlyphIcons.QuestionSign.Description()} orange",
                _ => $"{GlyphIcons.RemoveIcon.Description()} brightred"
            };
            var template = UpdateDetailedReportTemplateValues(duration, feature.FeatureName, statusIcon);

            Scenarios
                .ForEach(scenario =>
                {
                    var icon = true switch
                    {
                        { } when featurePassed => $"{GlyphIcons.OkIcon.Description()} green",
                        { } when scenario.InconclusiveCount > 0 => $"{GlyphIcons.QuestionSign.Description()} orange",
                        _ => $"{GlyphIcons.RemoveIcon.Description()} red"
                    };

                    builder.Append($"<div><p class='Report-Scenario'>Scenario: {scenario.ScenarioName}<span class='pull-right'><span class='{icon} col-xs-12 text-center'></span></span></p></div>");
                    scenario
                        .Steps
                        .ForEach(step =>
                        {
                            builder.Append("<div class='wrapper'>");
                            step
                                .StepActions
                                .ForEach(stepAction =>
                                {
                                    var fontColor = ReportLogLevelToFontColor(stepAction.Status);
                                    var glyphIcon = ReportLogLevelToGlyphicon(stepAction.Status).Description();

                                    builder.Append($"<p class='Report-Action'><span style='font-size: 12px; color:{fontColor};'>{stepAction.StatusMessage}</span><span class='pull-right'>");

                                    if (!stepAction.Screenshot.IsNullOrEmpty())
                                    {
                                        builder.Append(AppendScreenShot(stepAction.Screenshot));
                                    }

                                    builder
                                        .Append($"<span class='{glyphIcon}' style='color:{fontColor}'></span>")
                                        .Append("</span></p>");
                                });

                            builder.Append("</div>");
                        });
                });

            var html = template
                .Replace("{{CONTENT}}", builder.ToString())
                .ToString();
            using var output = new StreamWriter(detailReportFileName);
            output.Write(html);
        } catch (Exception ex)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"{ex}", false);
            throw;
        }
    }

    private static string GenerateScreenShot(ReportLogLevel logLevel)
    {
        try
        {
            if (!SeleniumBaseInstance.CaptureScreenShots || SeleniumBaseInstance.WebDriver is null)
            {
                return string.Empty;
            }

            var folder = Path.Combine(RunReportPath, ScreenShots).AddFolder().FullName;
            var fileName = ComposeScreenShotFileName(logLevel, folder);
            var relativePath = Path.Combine($"..\\{ScreenShots}", fileName);

            SeleniumBaseInstance.TakeScreenShot(folder, fileName);
            return relativePath;
        } catch (Exception ex)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"{ex}", false);
            return string.Empty;
        }
    }

    private void GenerateSummaryReport()
    {
        var caseCounter = 1;
        var builder = new StringBuilder();
        var duration = $@"{DateTimeOffset.Now.Subtract(TestRunExecutionBeginTime).Duration():hh\:mm\:ss\.fff}  (hh: mm:ss.fff)";
        var summaryReportFullName = Path.Combine(RunReportPath, $"SummaryReport_{Path.GetFileName(RunReportPath)}.html");
        var template = new StringBuilder(ReportTemplates.SummaryReportTemplate);

        Features
            .ForEach(f =>
            {
                if (f.Scenarios.IsEmpty())
                {
                    return;
                }

                var glyphicon = true switch
                {
                    { } when f.FailCount is 0 && f.InconclusiveCount is 0 => $"{GlyphIcons.OkIcon.Description()} green",
                    { } when f.InconclusiveCount > 0 => $"{GlyphIcons.QuestionSign.Description()} orange",
                    _ => $"{GlyphIcons.RemoveIcon.Description()} red"
                };

                builder
                    .Append($"<tr class='detailed-report' data-url='{f.FeatureResultFilePath}'>")
                    .Append($"<td style='text-align:center;'>{caseCounter++}</td>")
                    .Append($"<td style='text-align:center;'>{Browser}</td>")
                    .Append($"<td>{f.FeatureName}</td>")
                    .Append($"<td style='text-align:center;'>{f.Scenarios.Count}</td>")
                    .Append($"<td style='text-align:center;'>{f.PassCount}</td>")
                    .Append($"<td style='text-align:center;'>{f.FailCount}</td>")
                    .Append($"<td style='text-align:center;'>{f.InconclusiveCount}</td>")
                    .Append($"<td><span class='glyphicon glyphicon-{glyphicon} col-xs-12 text-center'></span></td></tr>");
                //.Append($"<td><span><span class='glyphicon glyphicon-{glyphicon} col-xs-12 text-center'/></span></td></tr>");
            });

        TestRunExecutionEndTime = CurrentDateTime;
        template
            .Replace("{{SERVER}}", Server)
            .Replace("{{EXECUTION_BEGIN}}", TestRunExecutionBeginTime.ConvertToFormattedDate())
            .Replace("{{EXECUTION_END}}", TestRunExecutionEndTime.ConvertToFormattedDate())
            .Replace("{{EXECUTION_DURATION}}", duration)
            .Replace("{{BARCHART_TABLE}}", BuildBarChartTable())
            .Replace("{{BARCHART_DATA}}", BuildBarChartData());

        using var output = new StreamWriter(summaryReportFullName);
        output.Write(template.Replace("{{CONTENT}}", builder.ToString()));
        IsSummaryReportGenerated = true;
        Console.WriteLine($"Summary report generated: {summaryReportFullName}");
    }

    private static string GetEnvironment() => Environment.IsNullOrEmpty()
        ? RuntimeInformation.OSDescription.IsNullOrEmpty()
            ? DevicePlatform.Description()
            : RuntimeInformation.OSDescription
        : Environment;

    private static int GetFeatureCount(ReportLogLevel passOrFail) => true switch
    {
        { } when passOrFail is ReportLogLevel.PASS => Features.Count(f => f.Scenarios.Count > 0 && f.FeaturePassed),
        { } when passOrFail is ReportLogLevel.INCONCLUSIVE => Features.Count(f => f.Scenarios.Count > 0 && f.InconclusiveCount > 0),
        _ => Features.Count(f => f.Scenarios.Count > 0 && f.FailCount > 0),
    };

    private static void InitializeNewReport()
    {
        CurrentAssemblyName = SeleniumSettings.ASSEMBLY_NAME;
        DevicePlatform = SeleniumSettings.SELENIUM_DEVICE_PLATFORM;
        var automationTestType = SeleniumSettings.SELENIUM_TEST_TYPE;

        var contextTestName = BaseTestContext.TestName;
        var currentFeature = BaseTestContext.FullyQualifiedTestClassName.Split('.').Last();
        var dirInfo = SeleniumSettings.SELENIUM_TEST_RESULTS_DIRECTORY_INFO;
        var isDataRow = BaseTestContext.TestData is not null;
        var scenario = isDataRow ? $"{contextTestName}_{DataRowCounter++}" : contextTestName;

        if (CurrentFeature.IsNullOrEmpty())
        {
            TestRunExecutionBeginTime = dirInfo.CreationTime;
        } else if (CurrentFeature != currentFeature)
        {
            AddFeature();
            GenerateDetailedReport();
            ClearScenarios();
            TestRunExecutionEndTime = CurrentDateTime;
            CurrentFeature = null;
        }

        if (SummaryReportPath is null)
        {
            SummaryReportPath = Helper.GetPathFromFolderName("", @"Reporting\SummaryReports");
            var timestamp = DateTimeOffset.Now.ToString("yyyy-MM-dd HH_mm_ss");
            RunReportPath = Path.Combine(SummaryReportPath, $"SummaryReport_{timestamp}");
            Directory.CreateDirectory(RunReportPath);
        }
        Browser = SeleniumSettings.SELENIUM_DRIVER_TYPE.Description();
        CaptureScreenShots = SeleniumSettings.SELENIUM_CAPTURE_SCREENSHOTS;
        CurrentFeature = currentFeature;
        CurrentScenario = scenario;
        Environment = GetEnvironment();
        FeatureExecutionBeginTime = CurrentDateTime;
        IsTakeNoScreenshots = automationTestType is AutomationTestTypes.API || CaptureScreenShots is false;
        ScenarioFileName = $"{scenario}.html";
        ScenarioResultPath = $".\\{scenario}";
        ScenarioResultFileName = Path.Combine(ScenarioResultPath, ScenarioFileName);
        ScenarioExecutionBeginTime = CurrentDateTime;
        AddFeature();
        ClearScenarios();
        ClearTestSteps();
    }

    private void PublishSummaryReport()
    {
        if (!IsSummaryReportGenerated)
        {
            AddFeature();
            FeatureExecutionEndTime = CurrentDateTime;
            GenerateDetailedReport();
        }

        GenerateSummaryReport();
    }

    private static string ReportLogLevelToFontColor(ReportLogLevel stepActionStatus) => stepActionStatus switch
    {
        ReportLogLevel.DEBUG => "#2F4F4F",
        ReportLogLevel.EXCEPTION => "#8B008B",
        ReportLogLevel.FAIL => "#FF0000",
        ReportLogLevel.FATAL => "#8B0000",
        ReportLogLevel.INCONCLUSIVE => "#E67E22",
        ReportLogLevel.LOG => "#808080",
        ReportLogLevel.PASS => "#228B22",
        ReportLogLevel.TESTSTEP => "#0000FF",
        ReportLogLevel.WARN => "#FFA500",
        _ => "#000000"
    };

    private static GlyphIcons ReportLogLevelToGlyphicon(ReportLogLevel stepActionStatus) => stepActionStatus switch
    {
        ReportLogLevel.DEBUG => GlyphIcons.PauseIcon,
        ReportLogLevel.EXCEPTION => GlyphIcons.ExclamationSignIcon,
        ReportLogLevel.FAIL => GlyphIcons.RemoveIcon,
        ReportLogLevel.FATAL => GlyphIcons.StopIcon,
        ReportLogLevel.INCONCLUSIVE => GlyphIcons.AsteriskIcon,
        ReportLogLevel.INFORMATION => GlyphIcons.InfoSignIcon,
        ReportLogLevel.LOG => GlyphIcons.InfoSignIcon,
        ReportLogLevel.PASS => GlyphIcons.OkIcon,
        ReportLogLevel.SCREENSHOT => GlyphIcons.ScreenshotIcon,
        ReportLogLevel.TESTSTEP => GlyphIcons.StepForwardIcon,
        ReportLogLevel.WARN => GlyphIcons.WarningSignIcon,
        _ => GlyphIcons.QuestionSign
    };

    private static StringBuilder UpdateDetailedReportTemplateValues(
        string duration,
        string featureName,
        string statusIcon) =>
        new StringBuilder(ReportTemplates.DetailedReportTemplate)
            .Replace("{{SERVER}}", Server)
            .Replace("{{BROWSER}}", Browser)
            .Replace("{{ENVIRONMENT}}", Environment)
            .Replace("{{EXECUTION_BEGIN}}", FeatureExecutionBeginTime.ConvertToFormattedDate())
            .Replace("{{EXECUTION_END}}", FeatureExecutionEndTime.ConvertToFormattedDate())
            .Replace("{{EXECUTION_DURATION}}", duration)
            .Replace("{{TC_NAME}}", featureName)
            .Replace("{{STATUS_ICON}}", statusIcon);
}