using Fetchly.Diagnostics;
using Softly.Logging;
using Waitr.Diagnostics;

namespace Softly.Automation;

/// <summary>
/// Puts the requests that a test sends with Fetchly, and the waits that it makes with Waitr, into its Softly log and into the bug report of a failed test.
/// <c>SoftlyTest</c> does this for every test. Call <see cref="Start"/> yourself only when your tests have another base class.
/// </summary>
public static class TestRecorder
{
    /// <summary>
    /// Gets or sets whether requests and waits are recorded. When <see langword="null"/>, they are recorded while <see cref="BugReport.IsEnabled"/> is true.
    /// Set it to <see langword="false"/> before the tests run when response bodies must not be in your test output.
    /// </summary>
    public static bool? Enabled { get; set; }

    /// <summary>Starts to record the requests and waits of the current test. Tests that run in parallel are kept apart.</summary>
    /// <param name="log">The log of the test.</param>
    /// <returns>Stops the recording when disposed. Do that before the log is checked for failures.</returns>
    public static IDisposable Start(BaseLog log)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(log);
#else
        if (log is null)
        {
            throw new ArgumentNullException(nameof(log));
        }
#endif

        return Enabled ?? BugReport.IsEnabled ? new Recording(log) : new Nothing();
    }

    private sealed class Nothing : IDisposable
    {
        public void Dispose()
        {
        }
    }

    private sealed class Recording : IDisposable
    {
        private static readonly string[] Titles = ["Last request and its response", "Second to last request", "Third to last request"];
        private readonly BaseLog _log;
        private readonly object _lock = new();
        private readonly List<HttpExchange> _exchanges = [];
        private readonly List<WaitReport> _failedWaits = [];
        private readonly IDisposable _exchangeRecording;
        private readonly IDisposable _waitRecording;

        public Recording(BaseLog log)
        {
            _log = log;
            log.AddReportSection("Waits that failed", () => Read(() => string.Join("\n\n", _failedWaits)));
            log.AddReportSection(Titles[0], () => Read(() => Exchange(0)?.ToString()));
            log.AddReportSection("Command that repeats the last request", () => Read(() => Exchange(0)?.ToCurl()));
            log.AddReportSection(Titles[1], () => Read(() => Exchange(1)?.ToString()));
            log.AddReportSection(Titles[2], () => Read(() => Exchange(2)?.ToString()));
            _exchangeRecording = ExchangeRecorder.Start(Add);
            _waitRecording = WaitRecorder.Start(Add);
        }

        public void Dispose()
        {
            _waitRecording.Dispose();
            _exchangeRecording.Dispose();
        }

        private void Add(HttpExchange exchange)
        {
            lock (_lock)
            {
                // A test that polls sends the same request again and again. Only the last of these is worth a place in the report.
                var last = Exchange(0);
                if (last is not null && last.Method == exchange.Method && last.Address == exchange.Address && last.Outcome == exchange.Outcome)
                {
                    _exchanges.RemoveAt(_exchanges.Count - 1);
                } else if (_exchanges.Count == Titles.Length)
                {
                    _exchanges.RemoveAt(0);
                }

                _exchanges.Add(exchange);
                AddStep($"Send `{exchange.Method} {exchange.Address}`. The answer is {exchange.Outcome}.");
            }
        }

        private void Add(WaitReport wait)
        {
            lock (_lock)
            {
                if (!wait.Succeeded)
                {
                    if (_failedWaits.Count == Titles.Length)
                    {
                        _failedWaits.RemoveAt(0);
                    }

                    _failedWaits.Add(wait);
                }

                AddStep($"Wait for {wait.Description}. {(wait.Succeeded ? "This succeeds" : wait.TimedOut ? "This times out" : "This stops with an error")}.");
            }
        }

        // Repeated steps would only fill the output of a test that polls.
        private void AddStep(string step)
        {
            var steps = _log.GetSteps();
            if (steps.Count == 0 || steps[steps.Count - 1] != step)
            {
                _log.Step(step);
            }
        }

        private HttpExchange? Exchange(int fromEnd) => _exchanges.Count > fromEnd ? _exchanges[_exchanges.Count - 1 - fromEnd] : null;

        private string? Read(Func<string?> read)
        {
            lock (_lock)
            {
                return read();
            }
        }
    }
}
