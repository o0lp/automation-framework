#nullable enable
using System.IO;
using System.Text.Json.Serialization;

namespace Upmc.Automation.Playwright.Reporting;

/// <summary>
/// Records and tracks Playwright page navigations for reporting and coverage analysis.
/// </summary>
internal static class ObservedNavigationsRecorder
{
    private static readonly ConcurrentBag<ObservedNavigation> Navigations = [];
    private static readonly Lock FlushLock = new();

    /// <summary>
    /// Records navigation details for test coverage analysis, including URL, status code, timing, and any exceptions that occurred during navigation.
    /// </summary>
    /// <param name="response">The response object containing navigation details.</param>
    /// <param name="startedUtc">The UTC timestamp when the navigation started.</param>
    /// <param name="completedUtc">The UTC timestamp when the navigation completed.</param>
    /// <param name="navigationException">Any exception that occurred during navigation, if applicable.</param>
    internal static void RunRecordNavigation(IResponse response, DateTime startedUtc, DateTime completedUtc,
        Exception? navigationException)
    {
        // Record the failed navigation for test coverage analysis (if enabled)
        if (!DomainSettings.ENABLE_OBSERVED_NAVIGATION_RECORDER)
        {
            return;
        }

        try
        {
            // Store navigation details including failure info for reporting
            RecordNavigation(
                response.Url,
                response.Status,
                startedUtc,
                completedUtc,
                navigationException);
        } catch (Exception e)
        {
            // Don't let recording failures break the test - just log to console
            Console.WriteLine($"ObservedNavigationsRecorder error for {response.Url}: {e.Message}");
        }
    }

    /// <summary>
    /// Records a page URL or a navigation failure when no HTTP response is available.
    /// </summary>
    /// <param name="url">The navigation URL.</param>
    /// <param name="startedUtc">The navigation start time, if available.</param>
    /// <param name="completedUtc">The navigation completion time, if available.</param>
    /// <param name="navigationException">The navigation failure, if any.</param>
    internal static void RunRecordNavigation(string url, DateTime? startedUtc = null, DateTime? completedUtc = null,
        Exception? navigationException = null)
    {
        // Record the failed navigation for test coverage analysis (if enabled)
        if (!DomainSettings.ENABLE_OBSERVED_NAVIGATION_RECORDER)
        {
            return;
        }

        try
        {
            // Store navigation details including failure info for reporting
            RecordNavigation(
                url,
                200,
                startedUtc ?? DateTime.UtcNow,
                completedUtc ?? DateTime.UtcNow,
                navigationException);
        } catch (Exception e)
        {
            // Don't let recording failures break the test - just log to console
            Console.WriteLine($"ObservedNavigationsRecorder error for {url.RedactSensitiveQueryParameters()}: {e.Message.RedactSensitiveQueryParameters()}");
        }
    }

    /// <summary>
    /// Records a page navigation with its URL, status code, and timing information.
    /// </summary>
    /// <param name="url">The URL that was navigated to.</param>
    /// <param name="statusCode">The HTTP status code from the response.</param>
    /// <param name="startedUtc">The UTC timestamp when the navigation started.</param>
    /// <param name="completedUtc">The UTC timestamp when the navigation completed.</param>
    /// <param name="exception">The exception that occurred during the navigation, if any.</param>
    private static void RecordNavigation(
        string url,
        int statusCode,
        DateTime startedUtc,
        DateTime completedUtc,
        Exception? exception)
    {
        // Ignore default browser blank pages - not useful for coverage analysis
        if (string.Equals(url, "about:blank", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var resolvedStatusCode = exception is not null ? 500 : statusCode;
        var durationMs = Math.Max(0, (long)(completedUtc - startedUtc).TotalMilliseconds);

        Navigations.Add(new ObservedNavigation
        {
            Url = url,
            StatusCode = resolvedStatusCode,
            TimestampUtc = completedUtc.ToString("o"),
            DurationMs = durationMs,
            ErrorMessage = exception?.Message
        });
    }

    /// <summary>
    /// Flushes all recorded navigations to a JSON artifact file.
    /// </summary>
    internal static void FlushRawArtifact()
    {
        lock (FlushLock)
        {
            var repository = DomainSettings.REPOSITORY_NAME;
            var runId = ResolveRunId();
            var outputPath = ResolveRawOutputPath();

            var payload = new ObservedNavigationsRaw
            {
                RunId = runId,
                Repository = repository,
                EnvironmentName = DomainSettings.AUTOMATION_ENVIRONMENT_NAME,
                CapturedAtUtc = DateTime.UtcNow.ToString("o"),
                Navigations = Navigations.OrderBy(n => n.TimestampUtc, StringComparer.Ordinal).ToList()
            };

            var outputDirectory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var json = JsonSerializer.Serialize(payload, options);
            File.WriteAllText(outputPath, json);
        }
    }

    /// <summary>
    /// Resolves the output path for the raw observed navigations artifact.
    /// </summary>
    /// <returns>The full path where the raw artifact should be written.</returns>
    private static string ResolveRawOutputPath()
    {
        var configured = Environment.GetEnvironmentVariable("OBSERVED_NAVIGATIONS_RAW_PATH");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return Path.GetFullPath(configured);
        }

        var environment = DomainSettings.AUTOMATION_ENVIRONMENT_NAME;
        var fileName = string.IsNullOrWhiteSpace(environment)
            ? "observed_navigations.raw.json"
            : $"observed_navigations.{environment}.raw.json";

        var path = Helper.GetPathFromFolderName("", "Reporting\\Coverage");
        return Path.Combine(path, fileName);
    }

    /// <summary>
    /// Resolves the build or run identifier from environment variables or generates a timestamp-based identifier.
    /// </summary>
    /// <returns>The run identifier.</returns>
    private static string ResolveRunId()
    {
        var buildId = Environment.GetEnvironmentVariable("BUILD_BUILDID");
        if (!string.IsNullOrWhiteSpace(buildId))
        {
            return buildId;
        }

        var buildNumber = Environment.GetEnvironmentVariable("BUILD_BUILDNUMBER");
        if (!string.IsNullOrWhiteSpace(buildNumber))
        {
            return buildNumber;
        }

        return "run-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
    }

    /// <summary>
    /// Represents the raw output structure for observed navigations artifacts.
    /// </summary>
    private sealed class ObservedNavigationsRaw
    {
        /// <summary>
        /// Gets or sets the build or run identifier.
        /// </summary>
        public string RunId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the repository name.
        /// </summary>
        public string Repository { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the environment name the navigations were captured in (e.g., "tst", "stg", "prd").
        /// </summary>
        public string? EnvironmentName { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the navigations were captured.
        /// </summary>
        public string CapturedAtUtc { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the list of observed navigations.
        /// </summary>
        public List<ObservedNavigation> Navigations { get; set; } = [];
    }

    /// <summary>
    /// Represents a single observed page navigation with its details.
    /// </summary>
    private sealed class ObservedNavigation
    {
        /// <summary>
        /// Gets or sets the full URL that was navigated to.
        /// </summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the HTTP status code.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the navigation completed.
        /// </summary>
        public string TimestampUtc { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the duration of the navigation in milliseconds.
        /// </summary>
        public long DurationMs { get; set; }

        /// <summary>
        /// Gets or sets the error message if an exception occurred.
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}
