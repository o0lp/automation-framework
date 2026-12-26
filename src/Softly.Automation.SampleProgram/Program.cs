using System.Diagnostics;
using System.Globalization;
using System.Text;

// A stand-in for a desktop program under test. The first argument picks what it does.
switch (args[0])
{
    case "echo":
        // Without this, Windows would use its older code page.
        Console.OutputEncoding = args[1] == "latin1" ? Encoding.Latin1 : Encoding.UTF8;
        await Console.Out.WriteLineAsync(string.Join('|', args[1..]));
        await Console.Out.WriteLineAsync(Environment.GetEnvironmentVariable("SAMPLE_VALUE"));
        await Console.Error.WriteLineAsync("to error é");
        return 0;
    case "exit":
        return int.Parse(args[1], CultureInfo.InvariantCulture);
    case "flood":
        for (var line = 0; line < 50_000; line++)
        {
            await Console.Out.WriteLineAsync($"line {line}");
            await Console.Error.WriteLineAsync($"error {line}");
        }

        return 0;
    case "write":
        await File.WriteAllTextAsync(args[1], args[2]);
        return 0;
    case "read-input":
        await Console.In.ReadToEndAsync();
        return 0;
    case "sleep":
        await Console.Out.WriteLineAsync($"pid {Environment.ProcessId}");
        await Task.Delay(TimeSpan.FromMinutes(2));
        return 0;
    case "leave-child":
        // The child inherits the output streams and outlives this process when "wait" is not given.
        using (var child = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, ["sleep"]))!)
        {
            await File.WriteAllTextAsync(args[1], child.Id.ToString(CultureInfo.InvariantCulture));
            if (args.Length > 2)
            {
                await child.WaitForExitAsync();
            }
        }

        return 0;
    default:
        return 64;
}
