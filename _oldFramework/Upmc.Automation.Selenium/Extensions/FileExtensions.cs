#nullable enable
using Upmc.Automation.Selenium.InputSim;
using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// file extension methods
/// </summary>
public static class FileExtensions
{
    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Create a new file of the specified size and type
        /// </summary>
        /// <param name="size"></param>
        /// <param name="extensionType"></param>
        /// <param name="dirPath"></param>
        /// <param name="optFileName"></param>
        /// <returns></returns>
        public string CreateNewFile(
            FileSize size,
            string extensionType,
            string? dirPath = null,
            string? optFileName = null)
        {
            dirPath ??= seleniumBase.TestResultsDirectoryInfo.GetDirectories().First().FullName;

            var data = new byte[(int)size * 1024];
            var fileName = (optFileName.IsNullOrEmpty()
                ? $"{GeneralExtensions.GetNewGuidAsString()}.{extensionType}"
                : optFileName)!;
            var file = Path.Combine(dirPath, fileName);
            var rng = new Random();

            rng.NextBytes(data);
            File.WriteAllBytes(file, data);
            return file;
        }

        /// <summary>
        /// Essentially an overload of the CreateFile method. This method takes a
        /// file size parameter of the type integer as well as a value from the
        /// FileExtensionTypes smart enum, and an option string value for that
        /// specifies the path where the file is to be created.
        /// </summary>
        /// <param name="fileSize"></param>
        /// <param name="extensionType"></param>
        /// <param name="dirPath"></param>
        /// <param name="optFileName"></param>
        /// <returns></returns>
        public string CreateNewFile(
            int fileSize,
            string extensionType,
            string? dirPath = null,
            string? optFileName = null)
        {
            dirPath ??= seleniumBase.TestResultsDirectoryInfo.GetDirectories().First().FullName;

            var data = new byte[fileSize * 1024];
            var fileName = (optFileName.IsNullOrEmpty()
                ? $"{GeneralExtensions.GetNewGuidAsString()}.{extensionType}"
                : optFileName)!;
            var file = Path.Combine(dirPath, fileName);

            if (!Path.Exists(dirPath))
            {
                CreateNewFolder(dirPath);
            }

            new Random().NextBytes(data);
            File.WriteAllBytes(file, data);
            return file;
        }

        /// <summary>
        /// Permanently delete file from specified folder
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="pathToFile"></param>
        public void DeleteFile(
            string fileName,
            string? pathToFile = null)
        {
            pathToFile ??= seleniumBase.DownloadDirectory;
            seleniumBase.WriteEvent(LogEventType.Information, $"Checking if the file \"{fileName}\" exists in the {pathToFile} folder");
            new DirectoryInfo(pathToFile)
                .GetFiles()
                .Where(f => f.Name.HasValue(fileName))
                .ForEach(file =>
                {
                    seleniumBase.WriteEvent(LogEventType.Information, $"Deleting file \"{file.Name}\" from the \"{pathToFile}\" directory");
                    file.Delete();
                });
        }

        /// <summary>
        /// Wrapper to trigger a file download from a website
        /// </summary>
        /// <param name="fileDownLoadTrigger"></param>
        /// <param name="fileName"></param>
        /// <param name="delay"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public string DownloadDocument(
            Action fileDownLoadTrigger,
            string? fileName,
            ApplicationTimeouts delay,
            ApplicationTimeouts timeout)
        {
            var driverType = SeleniumSettings.SELENIUM_DRIVER_TYPE;
            return true switch
            {
                { } when driverType is DriverTypes.Edge => seleniumBase.DownloadWithSaveAsDialog(fileDownLoadTrigger, fileName!),
                { } when fileName.IsNullOrEmpty() => seleniumBase.DownloadFile(fileDownLoadTrigger),
                _ => seleniumBase.DownloadFile(fileDownLoadTrigger, fileName!, delay, timeout)
            };
        }

        /// <summary>
        /// Utility method used to delete files and folders from the TestResults folder on the local device
        /// Typical usage is to call as the TestResultsDirectoryInfo from SettingsBase which is derived from
        /// the current TestContext.
        /// </summary>
        /// <param name="offset"></param>
        /// public static void DeleteOldTestResults(this DirectoryInfo dirInfo, int offset = 10)
        public void DeleteOldTestResults(int offset = 10)
        {
            try
            {
                var dirInfo = seleniumBase.TestResultsDirectoryInfo;
                var parent = Directory.GetParent(dirInfo.FullName)!;

                if (!parent.Name.HasValue("TestResults"))
                {
                    return;
                }

                parent
                    .GetDirectories()
                    .Where(folder => folder.CreationTime < DateTime.Now.AddMinutes(-offset))
                    .OrderBy(f => f.LastWriteTime)
                    .ForEach(folder =>
                    {
                        Directory.Delete(folder.FullName, true);
                    });
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{ex}");
            }
        }

        /// <summary>
        /// Wrapper to trigger a file upload to a website
        /// </summary>
        /// <param name="trigger"></param>
        /// <param name="filePath"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        public void UploadDocumentWithOpenDialog(
            Action trigger,
            string filePath,
            ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperShort)
        {
            const string dlgClass = "#32770";
            const string dlgTitle = "Open";

            trigger.Invoke();
            WaitForFileOpenDialog(seleniumBase, dlgClass, dlgTitle, timeout, pollInterval);
            seleniumBase.WriteEvent(LogEventType.Debug, $"Found window: Class: {dlgClass} Handle: {WndDialog} Title: {dlgTitle}");
            seleniumBase.WriteEvent(LogEventType.TestStep, $"Selecting the filepath \"{filePath}\" in the Open dialog");
            Win32Api.SetTextValue(WndDialog, filePath);
            seleniumBase.WriteEvent(LogEventType.TestStep, "Submitting the Open dialog");
            Win32Api.ClickButtonByCaption(WndDialog, "Open");
        }

        private string DownloadFile(Action fileDownLoadTrigger)
        {
            const string errMsg = "Downloading the file failed!";
            var downloadDirectory = seleniumBase.DownloadDirectory;
            var files = GetFileList(downloadDirectory);
            var waitFor = new Func<bool>(() => GetFileList(downloadDirectory).Except(files).Any());

            fileDownLoadTrigger.Invoke();
            seleniumBase.WaitForThisCondition(waitFor, seleniumBase.MediumShortTimeout, new FileNotFoundException(errMsg));

            var fileName = GetFileList(downloadDirectory).Except(files).First();
            var filePath = Path.Combine(downloadDirectory, fileName);

            seleniumBase.WriteEvent(LogEventType.Debug, $"file \"{filePath}\" was downloaded.");
            return filePath;
        }

        private string DownloadFile(
            Action fileDownLoadTrigger,
            string fileName,
            ApplicationTimeouts delay,
            ApplicationTimeouts timeout)
        {
            try
            {
                var downloadDirectory = seleniumBase.DownloadDirectory;
                var filePath = Path.Combine(downloadDirectory, fileName);

                seleniumBase.DeleteFile(fileName, downloadDirectory);
                fileDownLoadTrigger.Invoke();
                WaitWhileFileDownloads(downloadDirectory, fileName, delay, timeout).AsTaskResultAsync();
                seleniumBase.WriteEvent(LogEventType.Debug, $"file \"{filePath}\" was downloaded.");
                return filePath;
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{ex}");
                throw;
            }
        }

        private string DownloadWithSaveAsDialog(Action fileDownLoadTrigger, string fileName)
        {
            const string dlgTitle = "Save As";
            var downloadPath = seleniumBase.DownloadDirectory;
            var filePath = Path.Combine(downloadPath, fileName);

            seleniumBase.DeleteFile(fileName, downloadPath);
            fileDownLoadTrigger.Invoke(); // Perform the action to open a new Window
            WaitForSaveAsDialog(dlgTitle, ApplicationTimeouts.MediumQuick, ApplicationTimeouts.SuperShort).AsTaskResultAsync();

            var saveAsPath = GetDownloadPath(WndDialog);
            var download = saveAsPath.HasValue(downloadPath) ? fileName : filePath;

            Win32Api.SetTextValue(WndDialog, download);
            Win32Api.ClickButtonByCaption(WndDialog, "&Save");
            Win32Api.ClickButtonByCaption(WndDialog, "&Save");
            WaitWhileFileDownloads(downloadPath, fileName, seleniumBase.MediumQuickTimeout, seleniumBase.MediumTimeout).AsTaskResultAsync();
            seleniumBase.WriteEvent(LogEventType.Debug, $"file \"{filePath}\" was downloaded.");
            return filePath;
        }
    }

    extension(Uri uri)
    {
        /// <summary>
        /// Aggregate <paramref name="xrefs"/> arguments into a new Uri 
        /// </summary>
        /// <param name="xrefs"></param>
        /// <returns><see cref="Uri"/></returns>
        public Uri Append(params string[] xrefs)
        {
            return new Uri(xrefs.Aggregate(uri.AbsoluteUri, (current, path) => $"{current.TrimEnd('/')}/{path.TrimStart('/')}"));
        }
    }

    /// <summary>
    /// Extension method to create a folder under the specified path unless the folder already exists.
    /// </summary>
    /// <param name="folder"></param>
    /// <returns></returns>
    public static DirectoryInfo AddFolder(this string folder) => Directory.Exists(folder) ? new DirectoryInfo(folder) : Directory.CreateDirectory(folder);

    /// <summary>
    /// Represent files as parallel sequences and return a collection of the differences
    /// obtains by using the Except extension
    /// </summary>
    /// <param name="sourceFilePath"></param>
    /// <param name="targetFilePath"></param>
    /// <returns></returns>
    public static IEnumerable<string> CompareFiles(string sourceFilePath, string targetFilePath)
    {
        var linesA = File.ReadAllLines(sourceFilePath);
        var linesB = File.ReadAllLines(targetFilePath);
        return linesB.AsParallel().Except(linesA.AsParallel());
    }

    /// <summary>
    /// Creates all directories and subdirectories in the specified path unless they already exist.
    /// </summary>
    /// <param name="folderPath"></param>
    public static void CreateNewFolder(string folderPath)
    {
        if (Directory.Exists(folderPath))
        {
            return;
        }

        Directory.CreateDirectory(folderPath);  // If directory does not exist, create it.
    }

    /// <summary>
    /// Iterates a collection of filenames, checks existence, then permanently deletes files
    /// from specified directory
    /// </summary>
    /// <param name="fileNames"></param>
    /// <param name="pathToFiles"></param>
    public static void DeleteFiles(this string[] fileNames, string pathToFiles)
    {
        if (fileNames.IsEmpty())
        {
            return;
        }

        fileNames.ForEach(fn => { new DirectoryInfo(pathToFiles).GetFiles(fn).ForEach(match => match.Delete()); });
    }

    private static nint WndDialog { get; set; }

    private static string GetDownloadPath(nint hWndParent)
    {
        Win32Api.ActivateWindow(hWndParent);

        const string addressBarText = "Address:";
        const string toolbarWindow32 = "ToolbarWindow32";
        var childHandles = Win32Api.GetAllChildHandles(hWndParent);
        var ctrlText = string.Empty;

        foreach (var handle in childHandles)
        {
            var lpszClassName = new StringBuilder(256);
            var result = NativeMethods.GetClassName(handle, lpszClassName, lpszClassName.Capacity);

            if (result == 0 || !lpszClassName.ToString().ToLower().HasValue(toolbarWindow32.ToLower()))
            {
                continue;
            }

            ctrlText = Win32Api.GetWindowText(handle);
            if (!ctrlText.HasValue(addressBarText))
            {
                continue;
            }

            break;
        }

        return ctrlText;
    }

    private static List<string> GetFileList(string folderPath) => [.. new DirectoryInfo(folderPath)
        .GetFiles()
        .OrderByDescending(f => f.LastWriteTime)
        .Select(f => f.Name)];

    private static void WaitForFileOpenDialog(
         SeleniumBase seleniumBase,
         string className,
         string dlgCaption,
         ApplicationTimeouts timeout,
         ApplicationTimeouts pollInterval)
    {
        var condition = new Func<IWebDriver, bool>(_ =>
        {
            WndDialog = Win32Api.FindWindow(className, dlgCaption);
            return WndDialog != IntPtr.Zero && Win32Api.GetAllChildWindowsByClass(WndDialog, "Button").Any();
        });

        seleniumBase.WaitFor(condition, timeout, pollInterval);
    }

    private static async Task WaitForSaveAsDialog(
        string title,
        ApplicationTimeouts delay,
        ApplicationTimeouts timeout)
    {
        await TaskEx.WaitFor(Task, delay.TimeoutToInt(), timeout.TimeoutToInt());
        return;
        bool Task()
        {
            WndDialog = Win32Api.FindWindowsWithText(title).FirstOrDefault();
            return WndDialog != nint.Zero;
        }
    }

    private static async Task WaitWhileFileDownloads(
        string downloadDirectory,
        string fileName,
        ApplicationTimeouts delay,
        ApplicationTimeouts timeout)
    {
        await TaskEx.WaitFor(Task, delay.TimeoutToInt(), timeout.TimeoutToInt());
        return;
        bool Task() => new DirectoryInfo(downloadDirectory).GetFiles().Any(f => f.Name.HasValue(fileName));
    }
}