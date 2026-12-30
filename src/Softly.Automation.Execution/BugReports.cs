using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Softly.Automation.Execution;

/// <summary>Finds the bug report that a test wrote, or makes one from the result, so that every failure can be pasted into a work item as it is.</summary>
internal static class BugReports
{
    // The lines that Softly 1.2 puts around a report. This package has no dependencies, so it repeats them.
    internal const string StartMarker = "===== BUG REPORT: copy everything below this line =====";
    internal const string EndMarker = "===== END OF BUG REPORT =====";
    private const int MaxTitleLength = 150;
    private static readonly Lazy<string?> Root = new(() => FindRoot(Environment.CurrentDirectory));

    public static string? Find(string? text)
    {
        var start = text?.IndexOf(StartMarker, StringComparison.Ordinal) ?? -1;
        if (start < 0)
        {
            return null;
        }

        start += StartMarker.Length;
        var end = text!.IndexOf(EndMarker, start, StringComparison.Ordinal);
        // Without its end, the output was cut. Half a report could hide what is missing.
        var report = end < 0 ? "" : text[start..end].ReplaceLineEndings("\n").Trim();
        return report.Length == 0 ? null : report;
    }

    public static string For(TestCaseResult result)
    {
        if (!string.IsNullOrWhiteSpace(result.BugReport))
        {
            return result.BugReport.ReplaceLineEndings("\n").Trim();
        }

        var message = ReportWriter.Clean(result.Message ?? "").ReplaceLineEndings("\n").Trim();
        var details = ShortenPaths(ReportWriter.Clean(result.Details ?? "").ReplaceLineEndings("\n").TrimEnd(), Root.Value);
        var suite = result.Suite.Contains(' ', StringComparison.Ordinal) ? result.Suite : result.Suite[(result.Suite.LastIndexOf('.') + 1)..];
        var title = $"{suite}: {ReportWriter.Clean(result.Name)}: {(message.Length > 0 ? message.Split('\n')[0] : "failed without a message")}".ReplaceLineEndings(" ");
        var text = new StringBuilder("# ").Append(title.Length > MaxTitleLength ? title[..MaxTitleLength].TrimEnd() + "..." : title).Append("\n\n");
        text.Append("- **Test:** ").Append(Code(result.Id ?? $"{result.Suite}: {result.Name}")).Append('\n');
        text.Append(CultureInfo.InvariantCulture, $"- **Reported:** {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss} UTC\n");
        if (result.Outcome == TestOutcome.Flaky)
        {
            text.Append("- **Flaky:** the test failed, and passed when it was run again\n");
        }

        text.Append(CultureInfo.InvariantCulture, $"\n## Steps to reproduce\n\n1. Run {Code(result.Id ?? result.Name)}. It took {result.Duration.TotalSeconds:0.0} s.\n");
        text.Append("\n## Expected result\n\nIt passes.\n\n## Actual result\n\n");
        var body = string.Join("\n\n", new[] { message, details }.Where(part => part.Length > 0));
        if (body.Length == 0)
        {
            text.Append("It failed without a message.\n");
        } else
        {
            var fence = ReportWriter.Fence(body);
            text.Append(fence).Append("text\n").Append(body).Append('\n').Append(fence).Append('\n');
        }

        text.Append("\n## Environment\n\n");
        foreach (var (name, value) in Environments(Environment.GetEnvironmentVariable))
        {
            text.Append("- **").Append(name).Append(":** ").Append(value).Append('\n');
        }

        if (result.Attachments.Count > 0)
        {
            text.Append("\n## Files attached to the test result\n\n");
            foreach (var file in result.Attachments)
            {
                text.Append("- ").Append(Code(Path.GetFileName(file))).Append('\n');
            }
        }

        return text.ToString().TrimEnd();
    }

    /// <summary>Where the run took place, from the variables that each CI system documents. Lines without a value are left out.</summary>
    internal static List<(string Name, string Value)> Environments(Func<string, string?> read)
    {
        string? Get(string name) => read(name) is { } value && !string.IsNullOrWhiteSpace(value) ? value.Trim() : null;
        string? Join(params string?[] parts) => Array.TrueForAll(parts, part => part is not null) ? string.Concat(parts) : null;

        var lines = new List<(string Name, string? Value)>
        {
            ("Repository", Get("GITHUB_REPOSITORY") ?? Get("BUILD_REPOSITORY_NAME") ?? Get("CI_PROJECT_PATH")),
            ("Branch", Get("GITHUB_HEAD_REF") ?? Get("GITHUB_REF_NAME") ?? Get("BUILD_SOURCEBRANCHNAME") ?? Get("CI_COMMIT_REF_NAME") ?? Get("BRANCH_NAME")),
            ("Commit", Get("GITHUB_SHA") ?? Get("BUILD_SOURCEVERSION") ?? Get("CI_COMMIT_SHA") ?? Get("GIT_COMMIT")),
            ("Build", Join(Get("GITHUB_SERVER_URL"), "/", Get("GITHUB_REPOSITORY"), "/actions/runs/", Get("GITHUB_RUN_ID"))
                ?? Join(Get("SYSTEM_COLLECTIONURI"), Get("SYSTEM_TEAMPROJECT")?.Replace(" ", "%20", StringComparison.Ordinal), "/_build/results?buildId=", Get("BUILD_BUILDID"))
                ?? Get("CI_JOB_URL")
                ?? Get("BUILD_URL")),
            ("System", $"{RuntimeInformation.OSDescription.Trim()}, {RuntimeInformation.OSArchitecture}"),
            ("Runtime", RuntimeInformation.FrameworkDescription),
        };
        return [.. lines.Where(line => line.Value is not null).Select(line => (line.Name, line.Value!))];
    }

    /// <summary>A full path says nothing to somebody else, and can hold the name of a person.</summary>
    internal static string ShortenPaths(string text, string? root) => root is null ? text : text.Replace(root, "", StringComparison.Ordinal);

    /// <summary>The folder of the repository, with the separator at its end.</summary>
    internal static string? FindRoot(string folder)
    {
        for (var directory = new DirectoryInfo(folder); directory is not null; directory = directory.Parent)
        {
            // In a worktree, .git is a file.
            if (Path.Exists(Path.Combine(directory.FullName, ".git")))
            {
                return Path.TrimEndingDirectorySeparator(directory.FullName) + Path.DirectorySeparatorChar;
            }
        }

        return null;
    }

    private static string Code(string value)
    {
        value = ReportWriter.Clean(value).ReplaceLineEndings(" ").Replace('`', '\'');
        return $"`{value}`";
    }
}
