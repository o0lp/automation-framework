using NUnit.Framework;
using Softly.Automation.Execution;
using Softly.Automation.NUnit;
using Softly.Extensions;

namespace PackageCheck;

public sealed class PackageTests : AutomationNUnitTests
{
    [Test]
    public async Task RunsAProgramAndWritesAReport()
    {
        var run = await ProcessRunner.RunAsync(new("dotnet") { Arguments = ["--version"] });
        var budgets = Budget.Check(
            "Speed", [new("Start time", 60, "s")], new Dictionary<string, double> { ["Start time"] = run.Duration.TotalSeconds });
        var report = new TestReport("Package check", [run.ToTestResult("Programs", "dotnet"), .. budgets]);
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "report");

        ReportWriter.Write(report, folder);

        report.ExitCode.IsEqualTo(0);
        File.Exists(Path.Combine(folder, ReportWriter.SummaryFileName)).IsTrue();
        File.Exists(Path.Combine(folder, ReportWriter.JUnitFileName)).IsTrue();
    }
}
