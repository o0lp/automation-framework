#nullable enable
using System.Diagnostics;
using OpenQA.Selenium.Internal;
using LogLevel = OpenQA.Selenium.LogLevel;

namespace Upmc.Automation.Selenium.WebDriver;

internal class EdgeDriverTypeInstance : IWebDriverTypeInstance
{
    public WebDriverType Create()
    {
        EdgeDriver? edgeDriver = null;
        EdgeDriverService? edgeDriverService = null;

        try
        {
            CleanupOrphanedDriverProcesses();
            edgeDriverService = CreateEdgeDriverService();

            var commandTimeout = ApplicationTimeouts.Long.TimeoutToTimeSpan();
            var edgeOptions = SetEdgeOptions();
            var processId = edgeDriverService.ProcessId;

            edgeDriver = new EdgeDriver(edgeDriverService, edgeOptions, commandTimeout);
            return new WebDriverType(processId)
            {
                WebDriver = new EventFiringWebDriver(edgeDriver)
            };
        } catch (Exception ex)
        {
            // Clean up and rethrow — caller handles the failure.
            edgeDriver?.Dispose();
            edgeDriverService?.Dispose();
            ReportLogLevel.EXCEPTION.WriteToConsole($"Creating an instance of the EdgeDriver failed with error: {ex.Message}");
            PrintRunningProcesses();
            throw;
        }
    }

    private static string Profile => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    // Temp user data dir for the current session; deleted at the start of the next run.
    private static string? _tempUserDataDir;

    private static void CleanupOrphanedDriverProcesses()
    {
        // Delete the previous session's temp profile dir before creating a new one.
        if (!string.IsNullOrEmpty(_tempUserDataDir) && Directory.Exists(_tempUserDataDir))
        {
            try
            {
                Directory.Delete(_tempUserDataDir, recursive: true);
                ReportLogLevel.INFORMATION.WriteToConsole($"Deleted previous temp user data directory: {_tempUserDataDir}");
            } catch (Exception ex)
            {
                ReportLogLevel.INFORMATION.WriteToConsole($"Could not delete temp user data directory '{_tempUserDataDir}' ({ex.GetType().Name}: {ex.Message}); continuing.");
            } finally
            {
                _tempUserDataDir = null;
            }
        }
        if (SeleniumSettings.SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP)
        {
            ReportLogLevel.INFORMATION.WriteToConsole("Skipping global driver cleanup as per configuration.");
            return;
        }
        string? processName = null;

        try
        {
            ReportLogLevel.INFORMATION.WriteToConsole("Checking for any orphaned browser/driver processes before attempting to create a new EdgeDriver instance...");
            Process
                .GetProcessesByName("msedgedriver")
                .ForEach(p =>
                {
                    processName = p.ProcessName;

                    ReportLogLevel.INFORMATION.WriteToConsole($"Found process {processName} (PID: {p.Id})");
                    switch (true)
                    {
                        case { } when p.MainWindowHandle != IntPtr.Zero:
                            // Has a visible window — not an orphan, leave it alone.
                            return;
                        case { } when p.HasExited:
                            Console.WriteLine($"process: {processName} (PID: {p.Id}) has already exited");
                            ReportLogLevel.INFORMATION.WriteToConsole($"process: {processName} (PID: {p.Id}) has already exited");
                            return;
                        default:
                            Console.WriteLine($"Killing orphaned process: {processName} (PID: {p.Id})");
                            ReportLogLevel.INFORMATION.WriteToConsole($"Killing orphaned process: {processName} (PID: {p.Id})");
                            p.Kill(entireProcessTree: true);
                            p.WaitForExit();
                            p.Dispose();
                            return;
                    }
                });
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"Failed to kill a {processName} process: {ex.Message}");
            throw;
        }
    }

    private static EdgeDriverService CreateEdgeDriverService()
    {
        var service = EdgeDriverService.CreateDefaultService();

        service.EnableVerboseLogging = true;
        service.HideCommandPromptWindow = true;
        return service;
    }

    private static void PrintRunningProcesses()
    {
        ReportLogLevel.INFORMATION.WriteToConsole("Printing the list of current main/parent processes...");
        Process
            .GetProcesses()
            .Where(proc => proc.MainWindowHandle == IntPtr.Zero && ProcessNamesList.Any(pn => pn.HasValue(proc.ProcessName)))
            .ForEach(proc =>
            {
                ReportLogLevel.INFORMATION.WriteToConsole($"Process: {proc.ProcessName} | (PID: {proc.Id})");
            });
    }

    private static EdgeOptions SetEdgeOptions()
    {
        var debuggingPort = PortUtilities.FindFreePort();
        var downloadPath = $@"{Profile}\Downloads\";
        var edgeOptions = new EdgeOptions
        {
            ImplicitWaitTimeout = SeleniumSettings.SELENIUM_IMPLICIT_TIMEOUT.TimeoutToTimeSpan(),
            PageLoadStrategy = SeleniumSettings.SELENIUM_PAGE_LOADING_STRATEGY,
            PageLoadTimeout = SeleniumSettings.SELENIUM_PAGE_LOAD_TIMEOUT.TimeoutToTimeSpan(),
            ScriptTimeout = SeleniumSettings.SELENIUM_SCRIPT_TIMEOUT.TimeoutToTimeSpan(),
            UnhandledPromptBehavior = UnhandledPromptBehavior.Ignore
        };
        var optionalArguments = new Dictionary<string, bool>
        {
            { nameof(SeleniumSettings.CLEAR_CACHE_BEFORE_TEST_RUN), SeleniumSettings.CLEAR_CACHE_BEFORE_TEST_RUN },
            { nameof(SeleniumSettings.SELENIUM_HEADLESS), SeleniumSettings.SELENIUM_HEADLESS },
            { nameof(SeleniumSettings.SELENIUM_INCOGNITO_OR_INPRIVATE), SeleniumSettings.SELENIUM_INCOGNITO_OR_INPRIVATE },
            { nameof(SeleniumSettings.SELENIUM_SET_WINDOW_SIZE), SeleniumSettings.SELENIUM_SET_WINDOW_SIZE }
        };

        // BrowserSignin=2 (Force) cannot be suppressed by flags — Edge requires a profile
        // with a resolvable WAM/Entra account. We copy the live Default profile into a
        // unique temp dir so the session is isolated (no lock on the live dir) while still
        // carrying the account identity needed to satisfy the policy. The temp dir is
        // deleted at the start of the next run via CleanupOrphanedDriverProcesses.
        var liveUserDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Microsoft", "Edge", "User Data");
        var liveDefaultProfile = Path.Combine(liveUserDataDir, "Default");

        var tempRoot = Path.Combine(Path.GetTempPath(), "SeleniumTests");
        var sessionId = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..8]}";
        _tempUserDataDir = Path.Combine(tempRoot, sessionId);

        var tempProfileName = $"AutoProfile_{sessionId}";
        var tempProfileDir = Path.Combine(_tempUserDataDir, tempProfileName);
        Directory.CreateDirectory(tempProfileDir);

        if (Directory.Exists(liveDefaultProfile))
        {
            // Copy the live Default profile, skipping locked and cache-only files.
            CopyProfileDirectory(liveDefaultProfile, tempProfileDir);

            // Suppress session restore in the copied profile. The live profile may have
            // restore_on_startup set to restore the previous session or open specific pages,
            // which races with test navigation and causes hangs on file:// URIs.
            SuppressSessionRestore(tempProfileDir);

            // Patch Local State so Edge opens the copied profile directly without showing the picker.
            var liveLocalState = Path.Combine(liveUserDataDir, "Local State");
            if (File.Exists(liveLocalState))
            {
                PatchAndWriteLocalState(liveLocalState, _tempUserDataDir, tempProfileName);
            }
        } else
        {
            ReportLogLevel.INFORMATION.WriteToConsole($"Live Edge profile not found at '{liveDefaultProfile}'; starting with a clean profile.");
        }

        ReportLogLevel.INFORMATION.WriteToConsole($"Created isolated session profile: {tempProfileDir}");
        edgeOptions.AddArgument($"--user-data-dir={_tempUserDataDir}");
        edgeOptions.AddArgument($"--profile-directory={tempProfileName}");

        // Suppress sync/sign-in prompts. Aggressive flags like
        // --disable-component-extensions-with-background-pages strip the browser UI on
        // enterprise Edge 150 and are intentionally omitted.
        edgeOptions.AddArgument("--disable-sync");

        // Use basic password store to bypass Windows Credential Manager / WAM handshake.
        edgeOptions.AddArgument("--password-store=basic");

        // Mock OS keychain so Edge never prompts for OS-level credentials.
        edgeOptions.AddArgument("--use-mock-keychain");

        // Multiple --disable-features args are ignored except the last; use one combined value.
        edgeOptions.AddArgument("--disable-features=msEdgeDevToolsToaster,msSmartScreenProtection");

        // Hide the "controlled by automated software" infobar.
        edgeOptions.AddArgument("--disable-infobars");

        // Skip the first-run wizard on fresh profile copies.
        edgeOptions.AddArgument("--no-first-run");

        // Prevent Edge from writing profile state back to disk on exit. Without this,
        // Edge flushes sync data, history, localStorage, and extension state when Quit()
        // is called on a copied profile, which adds ~20 seconds to browser shutdown.
        edgeOptions.AddArgument("--disable-background-mode");
        edgeOptions.AddArgument("--disable-extensions");
        edgeOptions.AddArgument("--disable-plugins");

        // Required in CI/CD environments where sandboxing is unavailable.
        edgeOptions.AddArgument("--no-sandbox");

        // Binds the CDP endpoint to a free port to avoid conflicts with other sessions.
        edgeOptions.AddArgument($"--remote-debugging-port={debuggingPort}");

        // Open maximized for a consistent viewport across machines.
        edgeOptions.AddArgument("--start-maximized");

        // Remove automation-detection flags that cause some sites to alter behavior.
        edgeOptions.AddExcludedArgument("--enable-automation");

        // Remove default-browser prompt flag.
        edgeOptions.AddExcludedArgument("--no-default-browser-check");

        // Disable password save prompts.
        edgeOptions.AddUserProfilePreference("credentials_enable_service", false);
        edgeOptions.AddUserProfilePreference("password_manager_enabled", false);

        // Suppress download hub popup.
        edgeOptions.AddUserProfilePreference("browser.show_hub_popup_on_download_start", false);

        // Configure download behavior.
        edgeOptions.AddUserProfilePreference("download.default_directory", downloadPath);
        edgeOptions.AddUserProfilePreference("download.prompt_for_download", true);
        edgeOptions.AddUserProfilePreference("download.directory_upgrade", true);

        // Open new tabs to about:blank for a clean, fast starting point.
        edgeOptions.AddUserProfilePreference("homepage", "about:blank");

        // Open PDFs externally or inline based on runsettings.
        edgeOptions.AddUserProfilePreference("plugins.always_open_pdf_externally", SeleniumSettings.SELENIUM_OPEN_PDF_EXTERNALLY);

        // Capture all log types for post-run diagnostics.
        edgeOptions.SetLoggingPreference(LogType.Browser, LogLevel.All);
        edgeOptions.SetLoggingPreference(LogType.Driver, LogLevel.All);
        edgeOptions.SetLoggingPreference(LogType.Performance, LogLevel.All);

        edgeOptions.UnhandledPromptBehavior = UnhandledPromptBehavior.Ignore;

        foreach (var (key, value) in optionalArguments)
        {
            switch (true)
            {
                case { } when key.Equals(nameof(SeleniumSettings.CLEAR_CACHE_BEFORE_TEST_RUN)) && value:
                    // Handled elsewhere in the framework.
                    break;
                case { } when key.Equals(nameof(SeleniumSettings.SELENIUM_HEADLESS)) && value:
                    // Modern headless mode (Chromium-based).
                    edgeOptions.AddArgument("--headless=new");
                    break;
                case { } when key.Equals(nameof(SeleniumSettings.SELENIUM_INCOGNITO_OR_INPRIVATE)) && value:
                    // Start with no cookies, history, or cached data.
                    edgeOptions.AddArgument("--inprivate");
                    break;
                case { } when key.Equals(nameof(SeleniumSettings.SELENIUM_SET_WINDOW_SIZE)) && value:
                    // Explicit size for pipeline agents where --start-maximized has no effect.
                    edgeOptions.AddArgument($"--window-size={SeleniumSettings.SELENIUM_WINDOW_SIZE}");
                    break;
            }
        }

        return edgeOptions;
    }

    // Recursively copies the source profile dir, skipping locked files and large
    // cache/storage directories that are not needed for WAM account resolution.
    private static void CopyProfileDirectory(string source, string destination)
    {
        var skipDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Cache", "Code Cache", "GPUCache", "DawnCache", "DawnGraphiteCache",
            "DawnWebGPUCache", "VideoDecodeStats", "blob_storage", "IndexedDB",
            "Service Worker", "File System", "WebStorage", "Sessions", "Session Storage"
        };

        // Skip SQLite WAL/journal/temp files that are locked while Edge is running.
        var skipSuffixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "-journal", "-wal", "-shm", ".tmp", ".lock"
        };

        foreach (var file in Directory.EnumerateFiles(source))
        {
            var name = Path.GetFileName(file);
            if (skipSuffixes.Any(s => name.EndsWith(s, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            try
            {
                File.Copy(file, Path.Combine(destination, name), overwrite: true);
            } catch (IOException)
            {
                // Locked by a running Edge process — safe to skip.
            }
        }

        foreach (var dir in Directory.EnumerateDirectories(source))
        {
            var dirName = Path.GetFileName(dir);
            if (skipDirs.Contains(dirName))
            {
                continue;
            }

            var destSub = Path.Combine(destination, dirName);
            Directory.CreateDirectory(destSub);
            CopyProfileDirectory(dir, destSub);
        }
    }

    // Reads the live Local State, patches last_used to point at the copied profile,
    // and writes it into the temp user data dir so Edge skips the profile picker.
    private static void PatchAndWriteLocalState(string liveLocalStatePath, string tempUserDataDir, string profileDirName)
    {
        try
        {
            const string pattern = """
                                   "last_used"\s*:\s*"[^"]*"
                                   """;
            var json = File.ReadAllText(liveLocalStatePath);
            var replacement = $"""
                               "last_used": "{profileDirName}"
                               """;
            // Targeted regex replace avoids a System.Text.Json dependency and preserves the rest of the file.
            var patched = GeneralExtensions.RegExGenerator(pattern).Replace(json, replacement);

            File.WriteAllText(Path.Combine(tempUserDataDir, "Local State"), patched);
        } catch (Exception ex)
        {
            ReportLogLevel.INFORMATION.WriteToConsole(
                $"Could not patch Local State (non-fatal, Edge will create a fresh one): {ex.Message}");
        }
    }

    // Sets restore_on_startup to 1 (new tab page) and clears startup_urls in the copied
    // profile's Preferences so Edge does not attempt to restore the previous session.
    // Session restore races with test navigation and causes hangs on file:// URIs.
    private static void SuppressSessionRestore(string profileDir)
    {
        var prefsPath = Path.Combine(profileDir, "Preferences");
        if (!File.Exists(prefsPath))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(prefsPath);

            json = System.Text.RegularExpressions.Regex.Replace(
                json, @"""restore_on_startup""\s*:\s*\d+", @"""restore_on_startup"": 1");

            json = System.Text.RegularExpressions.Regex.Replace(
                json, @"""startup_urls""\s*:\s*\[[^\]]*\]", @"""startup_urls"": []");

            File.WriteAllText(prefsPath, json);
        } catch (Exception ex)
        {
            ReportLogLevel.INFORMATION.WriteToConsole(
                $"Could not suppress session restore in profile Preferences (non-fatal): {ex.Message}");
        }
    }

    private static List<string> ProcessNamesList => ["msedge", "msedgedriver"];
}
