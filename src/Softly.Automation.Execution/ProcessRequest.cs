using System.Text;

namespace Softly.Automation.Execution;

/// <summary>Describes a program to start and how long it may run.</summary>
/// <param name="FileName">The executable to start.</param>
public sealed record ProcessRequest(string FileName)
{
    /// <summary>The arguments, passed one by one without shell quoting.</summary>
    public IReadOnlyList<string> Arguments { get; init; } = [];

    /// <summary>The working directory, or <see langword="null"/> for the current one.</summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>Environment variables to add or replace. A <see langword="null"/> value removes the variable.</summary>
    public IReadOnlyDictionary<string, string?> Environment { get; init; } = new Dictionary<string, string?>();

    /// <summary>How long the program may run before it and the processes it started are stopped.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(5);

    /// <summary>The most characters kept from each output stream. When a program writes more, the end is kept.</summary>
    public int MaxOutputCharacters { get; init; } = 1_000_000;

    /// <summary>How the program encodes its output. The default is UTF-8.</summary>
    /// <remarks>On Windows, a console program that does not choose an encoding usually writes in the system's older code page.</remarks>
    public Encoding OutputEncoding { get; init; } = Encoding.UTF8;

    /// <summary>
    /// A JSON file that the program writes. It is deleted before the program starts, so that a file left by an
    /// earlier run can never be read as the result of this one.
    /// </summary>
    public string? ResultFile { get; init; }
}
