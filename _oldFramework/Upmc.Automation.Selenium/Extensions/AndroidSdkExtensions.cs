#nullable enable
using System.Threading;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// Provides extension methods for working with Android SDK-related functionalities, 
/// such as verifying installed packages and configuring emulator options.
/// </summary>
public static class AndroidSdkExtensions
{
    extension(AndroidSdkManager androidSdkManager)
    {
        /// <summary>
        /// Creates a new Android Virtual Device (AVD) with the specified configuration.
        /// </summary>
        /// <param name="avdName">The name of the AVD to be created.</param>
        /// <param name="avdPackageId">The unique identifier of the Android SDK package to be used for the AVD.</param>
        /// <param name="device">The device profile to be used for the AVD (e.g., phone, tablet).</param>
        /// <param name="path">The file system path where the AVD will be stored.</param>
        /// <param name="skin">The skin configuration for the AVD (e.g., screen resolution).</param>
        /// <remarks>
        /// This method ensures that the specified Android SDK package is installed before creating the AVD.
        /// It also verifies that the newly created AVD is listed among the available AVDs.
        /// </remarks>
        public void CreateAndroidVirtualDevice(
            string avdName,
            string avdPackageId,
            string device,
            string path,
            string skin)
        {
            var avdCreateOptions = new AvdManager.AvdCreateOptions()
            {
                Device = device,
                Path = path,
                Skin = skin,
                Force = true
            };

            androidSdkManager.InstallAndroidPackage(avdPackageId);
            androidSdkManager.AvdManager.Create(avdName, avdPackageId, avdCreateOptions);
            androidSdkManager.AvdManager.ListAvds().ToList().Should().Contain(e => e.Name.HasValue(avdName));
        }

        /// <summary>
        /// Deletes the specified Android Virtual Device (AVD) if it exists and is located outside the AVD home
        /// directory.
        /// </summary>
        /// <remarks>The method checks if the AVD exists and ensures that it is not located in the AVD
        /// home directory before attempting to delete it. If the AVD does not exist or the conditions are not met, the
        /// deletion is skipped.</remarks>
        /// <param name="avdName">The name of the AVD to delete. This should match the beginning of the AVD's name.</param>
        public void DeleteAvd(string avdName)
        {
            var avd = androidSdkManager.AvdManager.ListAvds().FirstOrDefault(avd => avd.Name.StartsWith(avdName));
            var avdHomePath = Environment.GetEnvironmentVariable("ANDROID_AVD_HOME");
            var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var tempPath = Path.GetTempPath();

            if (avd is null || (avd.Path.StartsWith(profile) && !avdHomePath!.StartsWith(tempPath)))
            {
                return;
            }

            ReportLogLevel.INFORMATION.WriteToConsole($"Deleting AVD \"{avdName}\"");
            androidSdkManager.AvdManager.Delete(avdName);
        }

        /// <summary>
        /// Determines whether an Android emulator exists with the device name configured in the current settings.
        /// </summary>
        /// <remarks>This method checks the device name from the settings and verifies if it matches any
        /// available Android Virtual Devices (AVDs). If the device name is null or empty, the method returns
        /// false.</remarks>
        /// <returns>true if an emulator with the specified device name exists; otherwise, false.</returns>
        public bool EmulatorExists(string deviceName)
        {
            return !deviceName.IsNullOrEmpty() && androidSdkManager.AvdManager.ListAvds().Any(d => d.Name.HasValue(deviceName));
        }

        /// <summary>
        /// Finds the first Android Virtual Device (AVD) whose name starts with the specified prefix.
        /// </summary>
        /// <remarks>This method searches the list of available AVDs and returns the first one whose name
        /// begins with the provided prefix. The search is case-sensitive.</remarks>
        /// <param name="avdName">The optional name prefix to search for. If null or empty, the method returns null.</param>
        /// <returns>An instance of AvdManager.Avd that matches the specified name prefix, or null if no matching AVD is found.</returns>
        public AvdManager.Avd? FindAvd(
            string? avdName = null) => avdName.IsNullOrEmpty()
            ? null
            : androidSdkManager.AvdManager.ListAvds().FirstOrDefault(d => d.Name.StartsWith(avdName!))!;

        /// <summary>
        /// Gets the first running Android Virtual Device (AVD) detected by the connected Android SDK.
        /// </summary>
        /// <remarks>This method queries the list of devices available through the Android SDK and returns
        /// the first device that is an AVD. If there are no running AVDs, the method returns <see
        /// langword="null"/>.</remarks>
        /// <returns>An <see cref="Adb.AdbDevice"/> instance representing the first running AVD, or <see langword="null"/> if no AVD
        /// is currently running.</returns>
        public Adb.AdbDevice? GetRunningAvd() => androidSdkManager.Adb.GetDevices().FirstOrDefault(avd => avd.IsEmulator);

        /// <summary>
        /// Installs the specified Android SDK package if it is not already present on the device.
        /// </summary>
        /// <remarks>If the specified package is already installed, the method performs no action.
        /// Otherwise, it retrieves the list of available packages and installs the one matching the provided
        /// identifier.</remarks>
        /// <param name="avdPackageId">The unique identifier of the Android SDK package to install. This value must correspond to a valid package
        /// available in the SDK manager.</param>
        public void InstallAndroidPackage(string avdPackageId)
        {
            var list = androidSdkManager.SdkManager.List();

            if (list.AndroidPackageInstalled(avdPackageId))
            {
                return;
            }

            var packageId = list
                .AvailablePackages
                .Single(p => p.Path.HasValue(avdPackageId))
                .Path;

            androidSdkManager.SdkManager.Install(packageId);
            ReportLogLevel.INFORMATION.WriteToConsole($"Installing Android package \"{packageId}\"");
        }

        /// <summary>
        /// Programatically starts the specified Android Virtual Device (AVD)
        /// </summary>
        /// <param name="avdName"></param>
        /// <param name="timeout"></param>
        public void StartAndroidVirtualDevice(
            string avdName,
            ApplicationTimeouts timeout = ApplicationTimeouts.VeryLong)
        {
            if (androidSdkManager.GetRunningAvd() is not null)
            {
                return;
            }

            var count = 0;
            var options = CreateEmulatorStartOptions();
            var emulatorProcess = androidSdkManager.Emulator.Start(avdName, options);
            var ts = timeout.TimeoutToTimeSpan();

            emulatorProcess
                .GetOutput()
                .ForEach(l =>
                {
                    ReportLogLevel.INFORMATION.WriteToConsole(l);
                    count++;
                });

            // Wait for the boot
            using var cts = new CancellationTokenSource();
            cts.CancelAfter(ts);

            var bootComplete = emulatorProcess.WaitForBootComplete(cts.Token);

            // Write the rest
            emulatorProcess
                .GetOutput()
                .Skip(count)
                .ForEach(l => ReportLogLevel.INFORMATION.WriteToConsole(l));
            bootComplete.Should().BeTrue($"The avd \"{avdName}\" did not complete booting within {ts.Milliseconds} ms!");
        }
    }

    /// <summary>
    /// Determines whether the specified Android package is installed in the provided SDK manager list.
    /// </summary>
    /// <param name="list">The SDK manager list containing the collection of installed Android packages to check.</param>
    /// <param name="package">The name of the Android package to verify for installation.</param>
    /// <returns>true if the specified package is installed; otherwise, false.</returns>
    public static bool AndroidPackageInstalled(
        this SdkManager.SdkManagerList list,
        string package) => list.InstalledPackages.Any(p => p.Path.HasValue(package));

    /// <summary>
    /// Creates a new instance of EmulatorStartOptions configured with the specified emulator settings.
    /// </summary>
    /// <remarks>The returned options configure the emulator to run without a window, audio, or boot
    /// animations. On Linux systems, the GPU is set to 'swiftshader_indirect'. Snapshots are disabled to prevent
    /// corruption during continuous integration (CI) testing.</remarks>
    /// <param name="port">The optional port number to which the emulator will bind. If not specified, a default port is used.</param>
    /// <param name="memoryMegabytes">The optional amount of memory, in megabytes, to allocate to the emulator. If not specified, a default value is
    /// used.</param>
    /// <param name="partitionSizeMegabytes">The optional size, in megabytes, of the emulator's partition. If not specified, a default value is used.</param>
    /// <returns>An EmulatorStartOptions instance initialized with the provided parameters and default settings for other
    /// options.</returns>
    public static Emulator.EmulatorStartOptions CreateEmulatorStartOptions(
        uint? port = null,
        int? memoryMegabytes = null,
        int? partitionSizeMegabytes = null) => new()
        {
            Port = port,
            // Always headless on CI, but allow non-CI to specify if they want headless or not
            NoWindow = false,
            // Use the right GPU on Linux
            Gpu = OperatingSystem.IsLinux()
            ? "swiftshader_indirect"
            : "guest",
            // Don't use snapshots on CI to better test cold boot and avoid snapshot corruption issues on CI agents
            NoSnapshot = false,
            NoAudio = true,
            NoBootAnim = true,
            MemoryMegabytes = memoryMegabytes,
            PartitionSizeMegabytes = partitionSizeMegabytes,
        };
}