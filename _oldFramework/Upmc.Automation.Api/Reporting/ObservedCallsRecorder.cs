#nullable enable
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace Upmc.Automation.Api.Reporting;

/// <summary>
/// Records and tracks API service calls for reporting and coverage analysis.
/// </summary>
internal static class ObservedCallsRecorder
{
    private static readonly ConcurrentBag<ObservedCall> ObservedCalls = [];
    private static readonly AsyncLocal<string?> CurrentTestCaseId = new();
    private static readonly Lock FlushLock = new();

    /// <summary>
    /// Sets the current test case identifier for tracking API calls within a test context.
    /// </summary>
    /// <param name="testCaseId">The test case identifier to associate with subsequent API calls.</param>
    internal static void SetCurrentTestCaseId(string? testCaseId)
    {
        CurrentTestCaseId.Value = testCaseId;
    }

    /// <summary>
    /// Clears the current test case identifier.
    /// </summary>
    internal static void ClearCurrentTestCaseId()
    {
        CurrentTestCaseId.Value = null;
    }

    /// <summary>
    /// Records an API call with its request, response, timing, and error information.
    /// </summary>
    /// <param name="request">The service request that was made.</param>
    /// <param name="httpStatusCode">The HTTP status code from the response.</param>
    /// <param name="content">The content of the response.</param>
    /// <param name="startedUtc">The UTC timestamp when the call started.</param>
    /// <param name="completedUtc">The UTC timestamp when the call completed.</param>
    /// <param name="exception">The exception that occurred during the call, if any.</param>
    internal static void RecordCall(
        ServiceRequest request,
        HttpStatusCode httpStatusCode,
        string content,
        DateTime startedUtc,
        DateTime completedUtc,
        Exception? exception)
    {
        var method = request.Method.ToString().ToUpperInvariant();
        var url = BuildUrl(request.BaseUrl, request.Route);
        var statusCode = ResolveStatusCode(httpStatusCode, exception);
        var durationMs = Math.Max(0, (long)(completedUtc - startedUtc).TotalMilliseconds);
        var testCaseId = string.IsNullOrWhiteSpace(CurrentTestCaseId.Value)
            ? "UnknownTestCase"
            : CurrentTestCaseId.Value;

        // ReSharper disable once InconsistentlySynchronizedField
        ObservedCalls.Add(new ObservedCall
        {
            Method = method,
            Url = url,
            StatusCode = statusCode,
            TimestampUtc = completedUtc.ToString("o"),
            TestCaseId = testCaseId,
            DurationMs = durationMs,
            ResponseBody = content.Length > 4000 ? content[..4000] : content,
            ErrorMessage = exception?.Message
        });
    }

    /// <summary>
    /// Flushes all recorded calls to a JSON artifact file.
    /// </summary>
    internal static void FlushRawArtifact()
    {
        lock (FlushLock)
        {
            var repository = DomainSettings.REPOSITORY_NAME;
            var runId = ResolveRunId();
            var outputPath = ResolveRawOutputPath();
            var payload = new ObservedCallsRaw
            {
                RunId = runId,
                Repository = repository,
                EnvironmentName = DomainSettings.AUTOMATION_ENVIRONMENT_NAME,
                CapturedAtUtc = DateTime.UtcNow.ToString("o"),
                Calls = [.. ObservedCalls.OrderBy(c => c.TimestampUtc, StringComparer.Ordinal)]
            };
            var outputDirectory = Path.GetDirectoryName(outputPath);

            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var options = InitJsonSerializerOptions();
            var json = JsonSerializer.Serialize(payload, options);

            File.WriteAllText(outputPath, json);
        }
    }

    private static JsonSerializerOptions InitJsonSerializerOptions(
        bool writeIndented = true,
        JsonIgnoreCondition defaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull) => new()
        {
            WriteIndented = writeIndented,
            DefaultIgnoreCondition = defaultIgnoreCondition
        };

    /// <summary>
    /// Resolves the output path for the raw observed calls artifact.
    /// </summary>
    /// <returns>The full path where the raw artifact should be written.</returns>
    private static string ResolveRawOutputPath()
    {
        var configured = Environment.GetEnvironmentVariable("OBSERVED_CALLS_RAW_PATH");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return Path.GetFullPath(configured);
        }

        var environment = DomainSettings.AUTOMATION_ENVIRONMENT_NAME;
        var fileName = string.IsNullOrWhiteSpace(environment)
            ? "observed_calls.raw.json"
            : $"observed_calls.{environment}.raw.json";

        try
        {
            var path = Helper.GetPathFromFolderName("", "Reporting\\Coverage");
            return Path.Combine(path, fileName);
        } catch
        {
            return Path.Combine(Environment.CurrentDirectory, "Reporting", "Coverage", fileName);
        }
    }

    /// <summary>
    /// Resolves the build or run identifier from environment variables or generates a timestamp-based identifier.
    /// </summary>
    /// <returns>The run identifier.</returns>
    private static string ResolveRunId()
    {
        var buildId = Environment.GetEnvironmentVariable("BUILD_BUILDID");
        var buildNumber = Environment.GetEnvironmentVariable("BUILD_BUILDNUMBER");

        return true switch
        {
            { } when !string.IsNullOrWhiteSpace(buildId) => buildId,
            { } when !string.IsNullOrWhiteSpace(buildNumber) => buildNumber,
            _ => $"run-{DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}"
        };
    }

    /// <summary>
    /// Resolves the HTTP status code from the response or exception.
    /// </summary>
    /// <param name="statusCode">The HTTP status code from the response.</param>
    /// <param name="exception">The exception that occurred, if any.</param>
    /// <returns>The HTTP status code, 500 for exceptions, or 0 if no response.</returns>
    private static int ResolveStatusCode(HttpStatusCode statusCode, Exception? exception) => exception is not null
        ? 500
        : (int)statusCode;

    /// <summary>
    /// Builds a complete URL by combining the base URL and route.
    /// </summary>
    /// <param name="baseUrl">The base URL.</param>
    /// <param name="route">The route path.</param>
    /// <returns>The combined URL.</returns>
    private static string BuildUrl(string? baseUrl, string? route)
    {
        var safeBase = string.IsNullOrWhiteSpace(baseUrl) ? string.Empty : baseUrl.TrimEnd('/');
        var safeRoute = string.IsNullOrWhiteSpace(route) ? string.Empty : route.TrimStart('/');

        return true switch
        {
            { } when string.IsNullOrWhiteSpace(safeBase) => $"/{safeRoute}",
            { } when string.IsNullOrWhiteSpace(safeBase) => safeBase,
            _ => $"{safeBase}/{safeRoute}"
        };
    }

    /// <summary>
    /// Represents the raw output structure for observed calls artifacts.
    /// </summary>
    private sealed class ObservedCallsRaw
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
        /// Gets or sets the environment name the calls were captured in (e.g., "tst", "stg", "prd").
        /// </summary>
        public string EnvironmentName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC timestamp when the calls were captured.
        /// </summary>
        public string CapturedAtUtc { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the list of observed calls.
        /// </summary>
        public List<ObservedCall> Calls { get; set; } = [];
    }

    /// <summary>
    /// Represents a single observed API call with its details.
    /// </summary>
    private sealed class ObservedCall
    {
        /// <summary>
        /// Gets or sets the HTTP method (GET, POST, etc.).
        /// </summary>
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the full URL of the API call.
        /// </summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the HTTP status code.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the UTC timestamp when the call completed.
        /// </summary>
        public string TimestampUtc { get; init; } = string.Empty;

        /// <summary>
        /// Gets or sets the test case identifier.
        /// </summary>
        public string TestCaseId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the duration of the call in milliseconds.
        /// </summary>
        public long DurationMs { get; set; }

        /// <summary>
        /// Gets or sets the response body.
        /// </summary>
        public string? ResponseBody { get; set; }

        /// <summary>
        /// Gets or sets the error message if an exception occurred.
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}