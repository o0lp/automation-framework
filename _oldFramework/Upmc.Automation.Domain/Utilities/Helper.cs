using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace Upmc.Automation.Domain.Utilities;

/// <summary>
/// Provides utility helper methods for file paths, JSON validation, string manipulation, random generation, and more.
/// </summary>
public static class Helper
{
    /// <summary>
    /// Shared random number generator instance.
    /// </summary>
    public static readonly Random GetRandom = new();

    /// <summary>
    /// Constructs a path from base and final folder names and ensures it exists.
    /// </summary>
    /// <param name="baseFolder">The base folder name.</param>
    /// <param name="finalFolder">The final folder name to append.</param>
    /// <returns>The full path to the folder.</returns>
    public static string GetPathFromFolderName(string baseFolder, string finalFolder)
    {
        var applicationPathGet = GetApplicationPathByFolderNames(baseFolder, finalFolder);
        CreateFilePathIfNeeded(applicationPathGet);
        return applicationPathGet;
    }

    /// <summary>
    /// Finds the application path based on specified folder names.
    /// Iterates through directories to locate the desired folder structure.
    /// </summary>
    /// <param name="baseFolder">The base folder name to search for.</param>
    /// <param name="finalFolder">The final folder name to append.</param>
    /// <returns>The full path to the application folder.</returns>
    public static string GetApplicationPathByFolderNames(string baseFolder, string finalFolder)
    {
        var currentDirectory = Environment.CurrentDirectory;
        var directoryInfo = new DirectoryInfo(currentDirectory);
        var automationDirectory = "";

        while (directoryInfo.Parent != null)
        {
            try
            {
                currentDirectory = Directory.GetParent(currentDirectory)!.ToString();

                foreach (var directory in Directory.GetDirectories(currentDirectory))
                {
                    if (directory.ToLower().EndsWith($"\\{baseFolder.ToLower()}") || directory.ToLower().EndsWith("\\.vs"))
                    {
                        automationDirectory = directory;
                        break;
                    }
                    directoryInfo = new DirectoryInfo(directory);
                }

                directoryInfo = new DirectoryInfo(currentDirectory);

                if (!automationDirectory.IsNullOrEmpty())
                {
                    break;
                }
            } catch (Exception e)
            {
                TestLogs.Log.WriteLine($"Unable to find {baseFolder} folder - {e.Message}");
            }
        }

        if (automationDirectory.IsNullOrEmpty())
        {
            var currentDirectoryTests = Environment.CurrentDirectory;
            var directoryInfoTests = new DirectoryInfo(currentDirectoryTests);
            while (directoryInfoTests.Parent != null)
            {
                try
                {
                    currentDirectoryTests = Directory.GetParent(currentDirectoryTests)!.ToString();

                    foreach (var directory in Directory.GetDirectories(currentDirectoryTests))
                    {
                        if (directory.ToLower().EndsWith("tests"))
                        {
                            automationDirectory = directory;
                            break;
                        }

                        directoryInfoTests = new DirectoryInfo(directory);
                    }

                    directoryInfoTests = new DirectoryInfo(currentDirectoryTests);

                    if (!automationDirectory.IsNullOrEmpty())
                    {
                        break;
                    }
                } catch (Exception e)
                {
                    TestLogs.Log.WriteLine($"Unable to find {baseFolder} folder - {e.Message}");
                    throw;
                }
            }
        }

        var path = $"\\{finalFolder}";

        currentDirectory = Directory.GetParent(automationDirectory)!.ToString();
        currentDirectory += path;

        if (!Directory.Exists(currentDirectory))
        {
            Directory.CreateDirectory(currentDirectory);
        }

        return currentDirectory;
    }

    /// <summary>
    /// Ensures that a given directory exists, creating it if needed.
    /// </summary>
    /// <param name="pathArgs">The path to check or create.</param>
    public static void CreateFilePathIfNeeded(string pathArgs)
    {
        try
        {
            if (Directory.Exists(pathArgs))
            {
                return;
            }

            Directory.CreateDirectory(pathArgs!);
            TestLogs.Log.WriteLine($"Directory created successfully at {Directory.GetCreationTime(pathArgs)}");
        } catch (Exception e)
        {
            TestLogs.Log.WriteLine($"The process failed {e.Message}");
        }
    }

    /// <summary>
    /// A custom StringWriter that overrides the default encoding to UTF-8.
    /// </summary>
    public class Utf8StringWriter : StringWriter
    {
        /// <summary>
        /// Gets the encoding type for this writer, ensuring it uses UTF-8.
        /// </summary>
        public override Encoding Encoding => Encoding.UTF8;
    }

    /// <summary>
    /// Determines the appropriate database setting based on the connections provided.
    /// If both connections point to the same database, returns the database name.
    /// Otherwise, returns a composite value of the data source and database.
    /// </summary>
    /// <param name="joinDbConnection">The first SQL connection.</param>
    /// <param name="runQueryDbConnection">The second SQL connection.</param>
    /// <returns>The database name or composite data source and database string.</returns>
    public static string GetDatabaseSettings(SqlConnection joinDbConnection, SqlConnection runQueryDbConnection)
    {
        if (joinDbConnection.DataSource!.Equals(runQueryDbConnection.DataSource))
        {
            return joinDbConnection.Database;
        }

        return $"{joinDbConnection.DataSource}.{joinDbConnection.Database}";
    }

    /// <summary>
    /// Returns the current epoch time (number of seconds since Jan 1, 1970 UTC).
    /// </summary>
    /// <returns>The current epoch time in seconds.</returns>
    public static int GetCurrentEpochTime()
    {
        return (int)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
    }

    /// <summary>
    /// Returns the current epoch time in a JSON-compatible format.
    /// </summary>
    /// <returns>The JSON-compatible epoch date string for the current time.</returns>
    public static string GetCurrentEpochJsonString()
    {
        return $"/Date({GetCurrentEpochTime()})/";
    }

    /// <summary>
    /// Creates an asynchronous delay for the given number of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to wait.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task Wait(double seconds)
    {
        var millisecondsDouble = seconds * 1000;
        var milliseconds = (int)millisecondsDouble;
        await Task.Delay(milliseconds);
    }

    /// <summary>
    /// Generates a random number within the specified range.
    /// Ensures thread safety by locking the random instance.
    /// </summary>
    /// <param name="min">The inclusive lower bound of the random number.</param>
    /// <param name="max">The exclusive upper bound of the random number.</param>
    /// <returns>A random integer between min (inclusive) and max (exclusive).</returns>
    public static int GetRandomNumber(int min, int max)
    {
        lock (GetRandom)
        {
            return GetRandom.Next(min, max);
        }
    }

    /// <summary>
    /// Creates a random string of specified length.
    /// </summary>
    /// <param name="stringLength">The length of the string to generate. Default is 20.</param>
    /// <param name="isNumeric">If true, generates a numeric string; otherwise, alphanumeric.</param>
    /// <returns>The generated random string.</returns>
    public static string CreateRandomString(int stringLength = 20, bool isNumeric = false)
    {
        // Initialize random number generator
        var randomNumber = new Random();

        // Define alphanumeric characters
        const string alphaNumeric = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var alphaNumericSize = alphaNumeric.Length;

        // Define numeric characters
        const string numeric = "0123456789";
        var numericSize = numeric.Length;

        // Initialize empty string to build the result
        var newText = "";

        // Loop through each position in the desired string length
        for (var i = 0; i < stringLength; i++)
        {
            if (isNumeric)
            {
                // Append numeric characters
                newText += numeric[randomNumber.Next(numericSize)];
            } else
            {
                // Append alphanumeric characters
                newText += alphaNumeric[randomNumber.Next(alphaNumericSize)];
            }
        }

        // Return the generated random string
        return newText;
    }

    /// <summary>
    /// Gets the path for storing screenshots in the reporting directory.
    /// </summary>
    /// <returns>The screenshot directory path.</returns>
    public static string GetScreenshotPath()
    {
        return GetPathFromFolderName("", "Reporting\\Screenshots");
    }

    /// <summary>
    /// Gets the path for storing trace files in the reporting directory.
    /// </summary>
    /// <returns>The trace directory path.</returns>
    public static string GetTracePath()
    {
        return GetPathFromFolderName("", "Reporting\\Trace");
    }

    /// <summary>
    /// Gets a random enum value from the specified enum type.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <returns>A random value from the specified enum type.</returns>
    public static TEnum GetRandomEnumValue<TEnum>()
    {
        var values = Enum.GetValues(typeof(TEnum)); // Retrieve all enum values.
        var random = new Random(); // Create a random number generator.
        var randomNumber = random.Next(0, values.Length); // Generate a random index.

        return (TEnum)values.GetValue(randomNumber); // Return the random enum value.
    }

    /// <summary>
    /// Converts an enumeration type to a dictionary with names as keys and values as integers.
    /// </summary>
    /// <typeparam name="TK">The enum type.</typeparam>
    /// <returns>A dictionary mapping enum names to their integer values.</returns>
    /// <exception cref="InvalidCastException">Thrown if the type parameter is not an enum.</exception>
    public static IDictionary<string, int> ConvertEnumToDictionary<TK>()
    {
        // Check if the generic type TK is derived from the Enum base class
        if (typeof(TK).BaseType != typeof(Enum))
        {
            // If not, throw an exception indicating the type cannot be cast to Enum
            throw new InvalidCastException();
        }

        // Retrieve all values of the enum type TK
        // Cast them to integers and create a dictionary with enum names as keys and their integer values as values
        return Enum.GetValues(typeof(TK))
            .Cast<int>()
            .ToDictionary(currentItem => Enum.GetName(typeof(TK), currentItem));
    }

    /// <summary>
    /// Retrieves all descriptions of the values in the specified enum type.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <returns>A list of descriptions for all enum values.</returns>
    public static List<string> GetAllEnumDescriptionsList<TEnum>()
    {
        return [.. from TEnum value in Enum.GetValues(typeof(TEnum)) select value.GetDescription()];
        // Iterate through all enum values and retrieve their descriptions.
    }

    private static readonly char[] Slashes = { '/', '\\' };

    /// <summary>
    /// Combines a base path with multiple additional paths, ensuring proper formatting and avoiding duplicate slashes.
    /// </summary>
    /// <param name="path"></param>
    /// <param name="thesePaths"></param>
    /// <returns></returns>
    public static string CombineWith(this string path, params string[] thesePaths)
    {
        path ??= "";

        if (thesePaths.Length == 1 && thesePaths[0] == null)
        {
            return path;
        }

        var startPath = path.TrimEndIf(Slashes);
        var sb = StringBuilderThreadStatic.Allocate().Append(startPath);

        AppendPaths(sb, thesePaths);
        return StringBuilderThreadStatic.ReturnAndFree(sb);
    }

    /// <summary>
    /// Appends multiple paths to a StringBuilder, ensuring proper formatting and avoiding duplicate slashes.
    /// </summary>
    /// <param name="sb"></param>
    /// <param name="paths"></param>
    public static void AppendPaths(StringBuilder sb, string[] paths)
    {
        foreach (var path in paths)
        {
            if (path.IsNullOrEmpty())
            {
                continue;
            }

            if (sb.Length > 0 && sb[^1] != '/')
            {
                sb.Append('/');
            }

            sb.Append(path.Replace('\\', '/').TrimStart('/'));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //only trim/allocate if need to
    private static string TrimEndIf(this string path, char[] chars)
    {
        if (path.IsNullOrEmpty() || chars == null || chars.Length == 0)
        {
            return path;
        }

        var lastChar = path[^1];

        if (chars.Any(c => c == lastChar))
        {
            return path.TrimEnd(chars);
        }
        return path;
    }

    /// <summary>
    /// Times the execution of an asynchronous action and logs the duration with a provided description.
    /// </summary>
    /// <param name="description">A description of the action being timed.</param>
    /// <param name="action">The asynchronous action to be timed.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task TimeAction(string description, Func<Task> action)
    {
        var stopwatch = Stopwatch.StartNew();
        await action.Invoke();
        stopwatch.Stop();
        var elapsed = stopwatch.Elapsed;
        var duration = elapsed.TotalMinutes >= 1
            ? $"{(int)elapsed.TotalMinutes}m {elapsed.Seconds}s"
            : elapsed.TotalSeconds >= 1
                ? $"{elapsed.TotalSeconds:F2}s"
                : $"{elapsed.TotalMilliseconds:F0}ms";
        TestLogs.Log.Info($"{description} completed in {duration}");
    }

    /// <summary>
    /// Times the execution of an asynchronous function, logs the duration, and returns the result.
    /// </summary>
    /// <typeparam name="T">The type returned by <paramref name="action"/>.</typeparam>
    /// <param name="description">A description of the action being timed.</param>
    /// <param name="action">The asynchronous function to be timed.</param>
    /// <returns>The value returned by <paramref name="action"/>.</returns>
    public static async Task<T> TimeAction<T>(string description, Func<Task<T>> action)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = await action.Invoke();
        stopwatch.Stop();
        var elapsed = stopwatch.Elapsed;
        var duration = elapsed.TotalMinutes >= 1
            ? $"{(int)elapsed.TotalMinutes}m {elapsed.Seconds}s"
            : elapsed.TotalSeconds >= 1
                ? $"{elapsed.TotalSeconds:F2}s"
                : $"{elapsed.TotalMilliseconds:F0}ms";
        TestLogs.Log.Info($"{description} completed in {duration}");
        return result;
    }
}