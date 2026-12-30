namespace Softly.Automation.Execution;

/// <summary>How a test ended.</summary>
public enum TestOutcome
{
    /// <summary>The test passed the first time.</summary>
    Passed,

    /// <summary>The test failed every time it ran.</summary>
    Failed,

    /// <summary>The test did not run.</summary>
    Skipped,

    /// <summary>The test failed and then passed when it was run again.</summary>
    Flaky,
}

/// <summary>The result of one test or check.</summary>
/// <param name="Suite">The suite, usually the full name of the test class.</param>
/// <param name="Name">The name of the test, with its arguments if it has any.</param>
/// <param name="Outcome">How the test ended.</param>
public sealed record TestCaseResult(string Suite, string Name, TestOutcome Outcome)
{
    /// <summary>The fully qualified name that selects this test, or <see langword="null"/> when there is none.</summary>
    public string? Id { get; init; }

    /// <summary>How long the test took.</summary>
    public TimeSpan Duration { get; init; }

    /// <summary>Why the test failed or was skipped. For a flaky test, why it failed the first time.</summary>
    public string? Message { get; init; }

    /// <summary>More about the failure, such as a stack trace.</summary>
    public string? Details { get; init; }

    /// <summary>
    /// The bug report that the test wrote about its failure, in Markdown, or <see langword="null"/> when there is none.
    /// Softly 1.2 writes one. For any other failure, <see cref="ReportWriter"/> makes a report from what is known.
    /// </summary>
    public string? BugReport { get; init; }

    /// <summary>Full paths of files that belong to the result, such as screenshots and logs.</summary>
    public IReadOnlyList<string> Attachments { get; init; } = [];

    /// <summary>How many times the test ran.</summary>
    public int Attempts { get; init; } = 1;
}
