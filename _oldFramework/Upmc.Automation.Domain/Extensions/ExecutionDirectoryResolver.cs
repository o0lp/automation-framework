namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides methods for resolving execution and driver directories.
/// </summary>
public static class ExecutionDirectoryResolver
{
    /// <summary>
    /// Gets the path to the driver executable directory.
    /// </summary>
    /// <returns>The driver executable directory path.</returns>
    public static string GetDriverExecutablePath()
    {
        if (!DriverPath.IsNullOrEmpty())
        {
            return DriverPath;
        }

        var assemblyFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var directoryInfo = new DirectoryInfo(assemblyFolder ?? string.Empty);
        var parentDirectories = GetAllParentDirectories(directoryInfo);

        if (parentDirectories.Count(x => x.Equals(directoryInfo.Name)) <= 1)
        {
            return directoryInfo.FullName;
        }

        for (var i = 0; i < 4; i++)
        {
            directoryInfo = directoryInfo?.Parent;
        }

        return directoryInfo?.FullName;
    }

    /// <summary>
    /// Gets the DirectoryInfo for the test run directory.
    /// </summary>
    /// <param name="testRunDirectory">The test run directory path.</param>
    /// <returns>The <see cref="DirectoryInfo"/> for the executable path.</returns>
    public static DirectoryInfo GetExecutablePathDirectoryInfo(string testRunDirectory)
    {
        var assemblyFolder = Path.GetDirectoryName(testRunDirectory);
        return new DirectoryInfo(assemblyFolder ?? string.Empty).Parent;
    }

    /// <summary>
    /// Gets all parent directory names for the specified directory.
    /// </summary>
    /// <param name="directoryToScan">The directory to scan.</param>
    /// <returns>A list of parent directory names.</returns>
    private static List<string> GetAllParentDirectories(DirectoryInfo directoryToScan)
    {
        var parentFolders = new List<string>();

        GetAllParentDirectories(directoryToScan, parentFolders);
        return parentFolders;
    }

    /// <summary>
    /// Recursively adds parent directory names to the provided list.
    /// </summary>
    /// <param name="directoryToScan">The directory to scan.</param>
    /// <param name="directories">The list to add parent directory names to.</param>
    private static void GetAllParentDirectories(DirectoryInfo directoryToScan, List<string> directories)
    {
        while (true)
        {
            if (directoryToScan is null || directoryToScan.Name.Equals(directoryToScan.Root.Name))
            {
                return;
            }

            directories.Add(directoryToScan.Name);
            directoryToScan = directoryToScan.Parent;
        }
    }

    private static readonly string DriverPath = string.Empty;
}