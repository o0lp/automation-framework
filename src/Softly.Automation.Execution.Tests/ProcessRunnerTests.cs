using NUnit.Framework;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Softly.Automation.Execution.Tests;

[Parallelizable(ParallelScope.All)]
public sealed class ProcessRunnerTests
{
    private static string Program { get; } = Path.Combine(
        AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "Softly.Automation.SampleProgram.exe" : "Softly.Automation.SampleProgram");

    [Test]
    public async Task CapturesOutputAndPassesArgumentsUnchanged()
    {
        var result = await ProcessRunner.RunAsync(new(Program)
        {
            Arguments = ["echo", "two words", "\"quoted\"", ""],
            Environment = new Dictionary<string, string?> { ["SAMPLE_VALUE"] = "from the test" },
        });

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Output, Does.Contain("two words|\"quoted\"|").And.Contain("from the test"));
            Assert.That(result.Error, Does.Contain("to error é"));
        });
    }

    [Test]
    [NonParallelizable]
    public async Task CapturesAllOutputWhileOtherProgramsRun()
    {
        var others = Enumerable.Range(0, 10)
            .Select(_ => ProcessRunner.RunAsync(new(Program) { Arguments = ["sleep"], Timeout = TimeSpan.FromSeconds(8) })).ToList();
        var results = await Task.WhenAll(Enumerable.Range(0, 5)
            .Select(number => ProcessRunner.RunAsync(new(Program) { Arguments = ["echo", $"program {number}"] })));
        await Task.WhenAll(others);

        Assert.Multiple(() =>
        {
            Assert.That(results.Select(result => result.Output), Is.All.Contains("program "));
            Assert.That(results.Select(result => result.Error), Is.All.Contains("to error é"));
        });
    }

    [Test]
    public async Task ReadsOutputInTheEncodingOfTheProgram()
    {
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["echo", "latin1"], OutputEncoding = Encoding.Latin1 });

        Assert.That(result.Error, Does.Contain("to error é"));
    }

    [Test]
    public async Task ReportsAFailingExitCode()
    {
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["exit", "7"] });

        Assert.Multiple(() =>
        {
            Assert.That(result.ExitCode, Is.EqualTo(7));
            Assert.That(result.ToTestResult("Game", "Self-test").Outcome, Is.EqualTo(TestOutcome.Failed));
            Assert.That(result.ToTestResult("Game", "Self-test").Message, Is.EqualTo("The program exited with code 7."));
        });
    }

    [Test]
    public async Task KeepsTheEndOfLongOutput()
    {
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["flood"], MaxOutputCharacters = 1000 });

        Assert.Multiple(() =>
        {
            Assert.That(result.Output, Has.Length.EqualTo(1000));
            Assert.That(result.Output.TrimEnd(), Does.EndWith("line 49999"));
            Assert.That(result.Error.TrimEnd(), Does.EndWith("error 49999"));
        });
    }

    [Test]
    public async Task DoesNotLetAProgramWaitForInput()
    {
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["read-input"], Timeout = TimeSpan.FromSeconds(30) });

        Assert.That(result.Succeeded, Is.True);
    }

    [Test]
    public async Task StopsOnlyItsOwnProcessAtTheTimeLimit()
    {
        using var other = Process.Start(new ProcessStartInfo(Program, ["sleep"]) { RedirectStandardOutput = true })!;
        try
        {
            var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["sleep"], Timeout = TimeSpan.FromSeconds(10) });
            var id = int.Parse(result.Output.Trim()["pid ".Length..], CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(result.TimedOut, Is.True);
                Assert.That(result.ExitCode, Is.Null);
                Assert.That(result.Duration, Is.LessThan(TimeSpan.FromSeconds(30)));
                Assert.That(IsRunning(id), Is.False);
                Assert.That(other.HasExited, Is.False);
            });
        } finally
        {
            other.Kill();
        }
    }

    [Test]
    public async Task StopsTheProcessesThatTheProgramStarted()
    {
        var file = NewPath("child.txt");
        using var source = new CancellationTokenSource();
        var run = ProcessRunner.RunAsync(new(Program) { Arguments = ["leave-child", file, "wait"] }, source.Token);

        // Stop the program only once it has started its child, however long that takes on a busy machine.
        while (!run.IsCompleted && !(File.Exists(file) && new FileInfo(file).Length > 0))
        {
            await Task.Delay(50);
        }

        await source.CancelAsync();
        Assert.That(async () => await run, Throws.InstanceOf<OperationCanceledException>());
        var id = int.Parse(await File.ReadAllTextAsync(file), CultureInfo.InvariantCulture);

        Assert.That(() => IsRunning(id), Is.False.After(5000, 100));
    }

    [Test]
    public async Task DoesNotWaitForABackgroundProcessThatHoldsTheOutput()
    {
        var file = NewPath("child.txt");
        var clock = Stopwatch.StartNew();
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["leave-child", file] });
        var id = int.Parse(await File.ReadAllTextAsync(file), CultureInfo.InvariantCulture);
        using (var child = Process.GetProcessById(id))
        {
            child.Kill();
        }

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.True);
            Assert.That(clock.Elapsed, Is.LessThan(TimeSpan.FromSeconds(60)));
        });
    }

    [Test]
    public void CancellingStopsTheProgram()
    {
        using var source = new CancellationTokenSource(TimeSpan.FromSeconds(1));

        Assert.That(
            async () => await ProcessRunner.RunAsync(new(Program) { Arguments = ["sleep"] }, source.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }

    [Test]
    public async Task ReadsTheResultFile()
    {
        var file = NewPath("result.json");
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["write", file, """{"holes":126}"""], ResultFile = file });

        Assert.That(result.ReadResultFile<SelfTest>().Holes, Is.EqualTo(126));
    }

    [Test]
    public async Task NeverReadsAResultFileFromAnEarlierRun()
    {
        var file = NewPath("result.json");
        await File.WriteAllTextAsync(file, """{"holes":126}""");
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["exit", "0"], ResultFile = file });

        Assert.That(() => result.ReadResultFile<SelfTest>(), Throws.TypeOf<InvalidDataException>().With.Message.Contains("did not write"));
    }

    [TestCase("")]
    [TestCase("null")]
    [TestCase("{\"holes\":")]
    public async Task ExplainsABrokenResultFile(string content)
    {
        var file = NewPath("result.json");
        var result = await ProcessRunner.RunAsync(new(Program) { Arguments = ["write", file, content], ResultFile = file });

        Assert.That(() => result.ReadResultFile<SelfTest>(), Throws.TypeOf<InvalidDataException>());
    }

    [Test]
    public void AMissingProgramIsAnError() => Assert.That(
        async () => await ProcessRunner.RunAsync(new("no-such-program-here")),
        Throws.InstanceOf<System.ComponentModel.Win32Exception>());

    private static bool IsRunning(int id)
    {
        try
        {
            using var process = Process.GetProcessById(id);
            return !process.HasExited;
        } catch (ArgumentException)
        {
            return false;
        }
    }

    private static string NewPath(string name)
    {
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "runs", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, name);
    }

    private sealed record SelfTest(int Holes);
}
