using NUnit.Framework;

namespace Softly.Automation.Execution.Tests;

public sealed class BudgetTests
{
    [TestCase(16.6, false, TestOutcome.Passed)]
    [TestCase(16.7, false, TestOutcome.Failed)]
    [TestCase(16.6, true, TestOutcome.Passed)]
    [TestCase(16.5, true, TestOutcome.Failed)]
    [TestCase(double.NaN, false, TestOutcome.Failed)]
    [TestCase(double.NaN, true, TestOutcome.Failed)]
    public void ComparesWithTheLimit(double value, bool isMinimum, TestOutcome expected)
    {
        var budget = new Budget("Frame time", 16.6, "ms") { IsMinimum = isMinimum };

        var result = Budget.Check("Speed", [budget], new Dictionary<string, double> { ["Frame time"] = value }).Single();

        Assert.That(result.Outcome, Is.EqualTo(expected));
    }

    [Test]
    public void SaysWhatWasMeasured()
    {
        var results = Budget.Check(
            "Speed",
            [new("Memory", 900, "MB"), new("Load time", 5, "s")],
            new Dictionary<string, double> { ["Memory"] = 912.5 });

        Assert.Multiple(() =>
        {
            Assert.That(results[0].Message, Is.EqualTo("912.5 MB. The budget is at most 900 MB."));
            Assert.That(results[1].Outcome, Is.EqualTo(TestOutcome.Failed));
            Assert.That(results[1].Message, Is.EqualTo("Not measured. The budget is at most 5 s."));
        });
    }
}
