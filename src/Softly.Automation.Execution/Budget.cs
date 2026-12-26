using System.Globalization;

namespace Softly.Automation.Execution;

/// <summary>A limit for one measured number, such as frame time, memory or load time.</summary>
/// <param name="Name">The name of the measurement.</param>
/// <param name="Limit">The limit. A measurement equal to it is within budget.</param>
/// <param name="Unit">The unit to show, such as <c>ms</c> or <c>MB</c>.</param>
public sealed record Budget(string Name, double Limit, string Unit = "")
{
    /// <summary>Whether the limit is the least allowed, as for frames per second, instead of the most allowed.</summary>
    public bool IsMinimum { get; init; }

    /// <summary>Compares measurements with budgets.</summary>
    /// <remarks>A budget with no measurement, or with one that is not a number, fails. It is never passed over.</remarks>
    /// <param name="suite">The suite to list the checks under.</param>
    /// <param name="budgets">The limits to check.</param>
    /// <param name="measurements">The measured numbers by name.</param>
    /// <returns>One result for each budget.</returns>
    public static IReadOnlyList<TestCaseResult> Check(
        string suite, IEnumerable<Budget> budgets, IReadOnlyDictionary<string, double> measurements)
    {
        ArgumentNullException.ThrowIfNull(budgets);
        ArgumentNullException.ThrowIfNull(measurements);
        return [.. budgets.Select(budget => budget.Check(suite, measurements))];
    }

    private TestCaseResult Check(string suite, IReadOnlyDictionary<string, double> measurements)
    {
        var limit = $"{(IsMinimum ? "at least" : "at most")} {Format(Limit)}";
        if (!measurements.TryGetValue(Name, out var value))
        {
            return new(suite, Name, TestOutcome.Failed) { Message = $"Not measured. The budget is {limit}." };
        }

        // Written so that a NaN measurement or limit fails.
        var within = IsMinimum ? value >= Limit : value <= Limit;
        return new(suite, Name, within ? TestOutcome.Passed : TestOutcome.Failed)
        {
            Message = $"{Format(value)}. The budget is {limit}.",
        };
    }

    private string Format(double value) => $"{value.ToString("0.###", CultureInfo.InvariantCulture)} {Unit}".TrimEnd();
}
