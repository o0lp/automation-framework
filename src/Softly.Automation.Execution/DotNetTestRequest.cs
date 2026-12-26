namespace Softly.Automation.Execution;

/// <summary>Describes how to run the tests in a built test assembly.</summary>
/// <param name="AssemblyPath">The built test assembly (<c>.dll</c>).</param>
/// <param name="ResultsDirectory">The folder for result files and attachments. Each run gets its own folder inside it.</param>
public sealed record DotNetTestRequest(string AssemblyPath, string ResultsDirectory)
{
    /// <summary>How many processes to split the tests across. Tests in different processes run at the same time.</summary>
    public int Processes { get; init; } = 1;

    /// <summary>How many more times to run the tests that failed. A test that then passes is reported as flaky.</summary>
    public int Retries { get; init; }

    /// <summary>The time limit for each process.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(30);

    /// <summary>Picks tests by fully qualified name, or <see langword="null"/> to run them all.</summary>
    /// <remarks>NUnit skips explicit tests unless a process has nothing else to run, so select only those to run them.</remarks>
    public Func<string, bool>? Select { get; init; }

    /// <summary>A <c>.runsettings</c> file to start from, or <see langword="null"/> for none. It must not hold a test case filter.</summary>
    public string? RunSettingsPath { get; init; }

    /// <summary>Environment variables for the test processes. A <see langword="null"/> value removes the variable.</summary>
    public IReadOnlyDictionary<string, string?> Environment { get; init; } = new Dictionary<string, string?>();
}
