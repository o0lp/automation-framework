namespace Softly.Automation.Execution;

/// <summary>Results merged from any number of test runs, programs and budgets.</summary>
/// <param name="Title">The heading of the report.</param>
/// <param name="Results">Every result, in the order to list them.</param>
public sealed record TestReport(string Title, IReadOnlyList<TestCaseResult> Results)
{
    /// <summary>Whether a flaky test makes the whole report fail. Flaky tests are listed either way.</summary>
    public bool FailOnFlaky { get; init; }

    /// <summary>Whether something ran and nothing failed. A report in which no test ran is not a success.</summary>
    public bool Succeeded => Count(TestOutcome.Failed) == 0
        && !(FailOnFlaky && Count(TestOutcome.Flaky) > 0)
        && Results.Any(result => result.Outcome != TestOutcome.Skipped);

    /// <summary>The exit code for a command that produces this report: 0 for success, otherwise 1.</summary>
    public int ExitCode => Succeeded ? 0 : 1;

    /// <summary>Counts the results with an outcome.</summary>
    /// <param name="outcome">The outcome to count.</param>
    /// <returns>The number of results.</returns>
    public int Count(TestOutcome outcome) => Results.Count(result => result.Outcome == outcome);
}
