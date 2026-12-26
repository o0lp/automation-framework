using System.Text.Json;

namespace Softly.Automation.Execution;

/// <summary>What happened when a program ran.</summary>
public sealed record ProcessResult
{
    /// <summary>The exit code, or <see langword="null"/> when the program was stopped at its time limit.</summary>
    public required int? ExitCode { get; init; }

    /// <summary>Whether the program was stopped at its time limit.</summary>
    public required bool TimedOut { get; init; }

    /// <summary>The text written to standard output.</summary>
    public required string Output { get; init; }

    /// <summary>The text written to standard error.</summary>
    public required string Error { get; init; }

    /// <summary>How long the program ran.</summary>
    public required TimeSpan Duration { get; init; }

    /// <summary>The result file named in the request, if any.</summary>
    public string? ResultFile { get; init; }

    /// <summary>Whether the program finished in time with exit code 0.</summary>
    public bool Succeeded => ExitCode == 0;

    /// <summary>Reads the JSON result file that the program wrote.</summary>
    /// <typeparam name="T">The type to read the file as.</typeparam>
    /// <param name="options">JSON options, or <see langword="null"/> to match property names in any letter case.</param>
    /// <returns>The value in the file.</returns>
    /// <exception cref="InvalidOperationException">The request named no result file.</exception>
    /// <exception cref="InvalidDataException">The file is missing, empty, or not valid JSON for <typeparamref name="T"/>.</exception>
    public T ReadResultFile<T>(JsonSerializerOptions? options = null)
    {
        if (ResultFile is null)
        {
            throw new InvalidOperationException($"Set {nameof(ProcessRequest)}.{nameof(ProcessRequest.ResultFile)} to read a result file.");
        }

        if (!File.Exists(ResultFile))
        {
            throw new InvalidDataException($"The program did not write its result file '{ResultFile}' ({Describe()}).");
        }

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(ResultFile), options ?? JsonDefaults.Web)
                ?? throw new InvalidDataException($"The result file '{ResultFile}' holds null ({Describe()}).");
        } catch (JsonException exception)
        {
            throw new InvalidDataException($"The result file '{ResultFile}' is not valid ({Describe()}): {exception.Message}", exception);
        }
    }

    /// <summary>Turns the run into a test result, which passes only when the program finished in time with exit code 0.</summary>
    /// <param name="suite">The suite to list it under.</param>
    /// <param name="name">The name to list it under.</param>
    /// <returns>The test result, with the end of the output as details when the program failed.</returns>
    public TestCaseResult ToTestResult(string suite, string name) => new(suite, name, Succeeded ? TestOutcome.Passed : TestOutcome.Failed)
    {
        Duration = Duration,
        Message = Succeeded ? null : $"The program {Describe()}.",
        Details = Succeeded ? null : OutputTail(),
    };

    internal string Describe() => TimedOut
        ? FormattableString.Invariant($"was stopped at its time limit after {Duration.TotalSeconds:0.#} s")
        : $"exited with code {ExitCode}";

    internal string OutputTail()
    {
        const int limit = 4000;
        var text = string.Join('\n', new[] { Output.Trim(), Error.Trim() }.Where(part => part.Length > 0));
        return text.Length <= limit ? text : "..." + text[^limit..];
    }

    private static class JsonDefaults
    {
        internal static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    }
}
