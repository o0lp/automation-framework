#nullable enable
namespace Upmc.Automation.Selenium.Helpers;

/// <summary>
/// Represents a scope for managing the Android Virtual Device (AVD) home directory during test execution.
/// </summary>
/// <remarks>
/// This class is responsible for setting up a temporary AVD home directory for testing purposes and restoring
/// the previous AVD home directory upon disposal. It ensures proper cleanup of temporary resources and handles
/// exceptions that may occur during the setup or disposal process.
/// </remarks>
public sealed class AvdHomeScope : IDisposable
{
    /// <summary>
    /// 
    /// </summary>
    public readonly string AndroidAvdHomeTemp = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="AvdHomeScope"/> class.
    /// </summary>
    /// <param name="androidSdkManager">
    /// The <see cref="AndroidSdkManager"/> instance used to manage Android SDK operations.
    /// </param>
    /// <param name="avdName">
    /// The name of the Android Virtual Device (AVD) to be used.
    /// </param>
    /// <param name="testId">
    /// An optional identifier for the test, used to create a unique temporary AVD home directory.
    /// </param>
    /// <remarks>
    /// This constructor sets up the environment for the AVD home directory. If the specified AVD does not exist,
    /// a temporary AVD home directory is created. The previous AVD home directory is restored upon disposal.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Thrown if <paramref name="androidSdkManager"/> or <paramref name="avdName"/> is null.
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown if an error occurs while setting up the AVD home directory.
    /// </exception>
    public AvdHomeScope(AndroidSdkManager androidSdkManager, string avdName, string? testId = null)
    {
        Avd = androidSdkManager.FindAvd(avdName);
        SdkManager = androidSdkManager;

        try
        {
            _avdName = avdName;
            _previousAndroidAvdHome = Environment.GetEnvironmentVariable("ANDROID_AVD_HOME");
            ReportLogLevel.INFORMATION.WriteToConsole($"Previous ANDROID_AVD_HOME: '{_previousAndroidAvdHome}'");

            if (Avd is null)
            {
                _tempRootFolderPath = Path.GetTempPath();
                AndroidAvdHomeTemp = testId.IsNullOrEmpty()
                    ? Path.Combine(_tempRootFolderPath, GeneralExtensions.GetNewUlidAsString(), "avd")
                    : Path.Combine(_tempRootFolderPath, $"{testId!}_{GeneralExtensions.GetNewUlidAsString()}", "avd");
                Directory.CreateDirectory(AndroidAvdHomeTemp);
                ReportLogLevel.INFORMATION.WriteToConsole($"Created temporary AVD home directory '{AndroidAvdHomeTemp}'");
                Environment.SetEnvironmentVariable("ANDROID_AVD_HOME", AndroidAvdHomeTemp);
                ReportLogLevel.INFORMATION.WriteToConsole($"Set ANDROID_AVD_HOME to '{AndroidAvdHomeTemp}'");
            } else
            {
                var path = Avd.Path.Split($"\\{Avd.Name}").First();

                switch (true)
                {
                    case { } when !_previousAndroidAvdHome.IsNullOrEmpty() && path.HasValue(_previousAndroidAvdHome!):
                        AndroidAvdHomeTemp = _previousAndroidAvdHome!;
                        ReportLogLevel.INFORMATION.WriteToConsole($"ANDROID_AVD_HOME is already set to '{AndroidAvdHomeTemp}'");
                        break;
                    default:
                        AndroidAvdHomeTemp = path;
                        Environment.SetEnvironmentVariable("ANDROID_AVD_HOME", AndroidAvdHomeTemp);
                        ReportLogLevel.INFORMATION.WriteToConsole($"Set ANDROID_AVD_HOME to '{AndroidAvdHomeTemp}'");
                        _previousAndroidAvdHome = AndroidAvdHomeTemp;
                        break;
                }
            }
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"Failed to update AVD home directory: {ex.Message}");
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="AvdHomeScope"/> instance and restores the previous
    /// Android Virtual Device (AVD) home directory, if applicable.
    /// </summary>
    /// <remarks>
    /// This method ensures proper cleanup of the temporary AVD home directory created during the scope's lifetime.
    /// It handles exceptions that may occur during the disposal process, such as I/O errors or unauthorized access,
    /// and logs relevant information for debugging purposes.
    /// </remarks>
    /// <exception cref="IOException">
    /// Thrown when an I/O error occurs while attempting to delete the temporary AVD home directory.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">
    /// Thrown when access to the temporary AVD home directory is denied during the disposal process.
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown when an unexpected error occurs during the disposal process.
    /// </exception>
    public void Dispose()
    {
        try
        {
            var androidAvdHome = Environment.GetEnvironmentVariable("ANDROID_AVD_HOME");

            switch (true)
            {
                case { } when !_previousAndroidAvdHome.IsNullOrEmpty() && androidAvdHome == _previousAndroidAvdHome:
                    return;
                case { } when !_previousAndroidAvdHome.IsNullOrEmpty() && AndroidAvdHomeTemp.HasValue(_tempRootFolderPath!):
                    SdkManager.DeleteAvd(_avdName!);
                    DeleteAvdTempFolder();
                    Environment.SetEnvironmentVariable("ANDROID_AVD_HOME", _previousAndroidAvdHome);
                    ReportLogLevel.INFORMATION.WriteToConsole($"Restored ANDROID_AVD_HOME to '{_previousAndroidAvdHome}'");
                    return;
            }
        } catch (IOException ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"Failed to dispose of the temporary AVD home directory '{AndroidAvdHomeTemp}': {ex.Message}");
            throw;
        } catch (UnauthorizedAccessException ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"Failed to dispose of the temporary AVD home directory '{AndroidAvdHomeTemp}': {ex.Message}");
            throw;
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"Failed to dispose of the temporary AVD home directory '{AndroidAvdHomeTemp}': {ex.Message}");
            throw;
        }
    }

    private AndroidSdkManager SdkManager { get; }
    private AvdManager.Avd? Avd { get; }

    private readonly string? _avdName;
    private readonly string? _previousAndroidAvdHome;
    private readonly string? _tempRootFolderPath;

    private void DeleteAvdTempFolder()
    {
        var dir = new DirectoryInfo(AndroidAvdHomeTemp).Parent;

        // Delete subdirectories and contents recursively
        if (dir is null)
        {
            return;
        }

        dir.Delete(true);
        ReportLogLevel.INFORMATION.WriteToConsole($"Folder \"{dir.FullName}\" was recursively deleted.");
    }
}