using System.Diagnostics;
using System.Text;

namespace Softly.Automation.Execution;

/// <summary>Starts desktop programs, waits for them with a time limit, and captures what they write.</summary>
public static class ProcessRunner
{
    private static readonly TimeSpan OutputGracePeriod = TimeSpan.FromSeconds(2);

    /// <summary>Runs a program until it exits or reaches its time limit.</summary>
    /// <remarks>
    /// At the time limit, or when <paramref name="cancellationToken"/> is cancelled, only the process started here and
    /// its descendants are stopped. Other running copies of the same program are left alone.
    /// </remarks>
    /// <param name="request">The program to run.</param>
    /// <param name="cancellationToken">Stops the program early.</param>
    /// <returns>The exit code, output and duration. A failed or timed out program is a result, not an exception.</returns>
    /// <exception cref="System.ComponentModel.Win32Exception">The program could not be started.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public static async Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.FileName);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(request.MaxOutputCharacters, 0);
        if (request.Timeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(request), request.Timeout, "The time limit must be more than zero.");
        }

        cancellationToken.ThrowIfCancellationRequested();
        var resultFile = request.ResultFile is null
            ? null
            : Path.GetFullPath(request.ResultFile, Path.GetFullPath(request.WorkingDirectory ?? "."));
        if (resultFile is not null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(resultFile)!);
            File.Delete(resultFile);
        }

        using var process = new Process { StartInfo = CreateStartInfo(request) };
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var clock = Stopwatch.StartNew();
        process.Start();
        process.StandardInput.Close();
        var output = new OutputTail(request.MaxOutputCharacters);
        var error = new OutputTail(request.MaxOutputCharacters);
        var reading = Task.WhenAll(ReadAsync(output, process.StandardOutput), ReadAsync(error, process.StandardError));

        var stopped = false;
        limit.CancelAfter(request.Timeout);
        try
        {
            await process.WaitForExitAsync(limit.Token).ConfigureAwait(false);
        } catch (OperationCanceledException)
        {
            stopped = true;
            Stop(process);
            await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false);
        }

        clock.Stop();

        // A background process that the program left behind can hold the output open for ever, so don't wait for the end.
        await Task.WhenAny(reading, Task.Delay(OutputGracePeriod, CancellationToken.None)).ConfigureAwait(false);
        if (stopped)
        {
            cancellationToken.ThrowIfCancellationRequested();
        }

        return new ProcessResult
        {
            ExitCode = stopped ? null : process.ExitCode,
            TimedOut = stopped,
            Output = output.ToString(),
            Error = error.ToString(),
            Duration = clock.Elapsed,
            ResultFile = resultFile,
        };
    }

    /// <summary>
    /// Reads a stream to its end. On Windows these pipes only support blocking reads, and "async" reads would each hold a
    /// thread of the shared pool. When many programs run at once a read could then start too late and lose output, so
    /// each stream gets a thread of its own there.
    /// </summary>
    private static Task ReadAsync(OutputTail tail, StreamReader reader) => OperatingSystem.IsWindows()
        ? Task.Factory.StartNew(() => tail.Read(reader), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)
        : tail.ReadAsync(reader);

    private static ProcessStartInfo CreateStartInfo(ProcessRequest request)
    {
        var info = new ProcessStartInfo(request.FileName, request.Arguments)
        {
            WorkingDirectory = request.WorkingDirectory ?? "",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = request.OutputEncoding,
            StandardErrorEncoding = request.OutputEncoding,
        };
        foreach (var (name, value) in request.Environment)
        {
            info.Environment[name] = value;
        }

        return info;
    }

    private static void Stop(Process process)
    {
        try
        {
            process.Kill(entireProcessTree: true);
        } catch (InvalidOperationException)
        {
            // It exited on its own in the meantime.
        }
    }

    private sealed class OutputTail(int limit)
    {
        private readonly StringBuilder _text = new();

        public void Read(StreamReader reader)
        {
            var buffer = new char[4096];
            try
            {
                int count;
                while ((count = reader.Read(buffer)) > 0)
                {
                    Append(buffer, count);
                }
            } catch (Exception exception) when (IsClosed(exception))
            {
                // See IsClosed.
            }
        }

        public async Task ReadAsync(StreamReader reader)
        {
            var buffer = new char[4096];
            try
            {
                int count;
                while ((count = await reader.ReadAsync(buffer).ConfigureAwait(false)) > 0)
                {
                    Append(buffer, count);
                }
            } catch (Exception exception) when (IsClosed(exception))
            {
                // See IsClosed.
            }
        }

        /// <summary>Whether the stream was closed after the wait for a leftover background process ended.</summary>
        private static bool IsClosed(Exception exception) =>
            exception is IOException or ObjectDisposedException or OperationCanceledException;

        private void Append(char[] buffer, int count)
        {
            lock (_text)
            {
                _text.Append(buffer, 0, count);
                if (_text.Length > limit * 2L)
                {
                    _text.Remove(0, _text.Length - limit);
                }
            }
        }

        public override string ToString()
        {
            lock (_text)
            {
                return _text.Length <= limit ? _text.ToString() : _text.ToString(_text.Length - limit, limit);
            }
        }
    }
}
