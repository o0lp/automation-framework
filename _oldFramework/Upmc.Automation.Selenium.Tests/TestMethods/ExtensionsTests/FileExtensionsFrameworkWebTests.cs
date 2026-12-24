using Microsoft.VisualStudio.TestTools.UnitTesting;
using FileExtensions = Upmc.Automation.Selenium.Extensions.FileExtensions;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class FileExtensionsTests : SeleniumBaseTest
{
    // On a pipeline agent the test results deploy folder is created fresh and contains no
    // subdirectories, so GetDirectories().First() throws. Fall back to the root results dir.
    private DirectoryInfo TestResultsSubDirectoryInfo =>
        TestResultsDirectoryInfo.GetDirectories().FirstOrDefault() ?? TestResultsDirectoryInfo;

    [TestMethod, Description("Can add a new folder to the specified path")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AddFolder()
    {
        var guid = GeneralExtensions.GetNewGuidAsString();
        var path = TestContext.TestRunDirectory;
        var folderPath = Path.Combine(path!, guid);
        var actual = folderPath.AddFolder();

        Sa.ShouldBeTrue(actual.Exists, $"because the folder \"{actual}\" was expected to exist");
        actual.Delete();
    }

    [TestMethod, Description("Can append strings tp form a new Uri")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void Append()
    {
        var uri = new Uri(FrameworkTestingSettings.SELENIUM_DEV_URL);
        var path = $"https://{uri.Host}{uri.AbsolutePath}";
        var args = $"{GeneralExtensions.GetNewGuidAsString()}.html";
        var result = new Uri(path).Append(args).AbsoluteUri;
        var actual = Uri.IsWellFormedUriString(result, UriKind.Absolute);
        var testStep = $"because  attempting to construct the Uri \"{result}\" was expected to ensure the string does not require further escaping";

        Sa.ShouldBeTrue(actual, testStep);
    }

    [TestMethod, Description("Can compare string file content for differences")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CompareFiles()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var source = SeleniumBaseInstance.CreateNewFile(FileSize.FiftyKb, FileExtensionTypes.Txt, dirPath);
        var fileName = Path.GetFileName(source);
        var target = Path.Combine(dirPath, $"copy_{fileName}");

        TaskEx.WaitFor(WaitForSource, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResultAsync();
        File.Copy(source, target);
        TaskEx.WaitFor(WaitForTarget, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResultAsync();

        var except = FileExtensions.CompareFiles(source, target).ToList();

        Sa.ShouldBeEmpty(except);
        return;
        bool WaitForSource() => File.Exists(source);
        bool WaitForTarget() => File.Exists(source);
    }

    [TestMethod, Description("Can create files for use in test activities")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CreateNewFile()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var actual = SeleniumBaseInstance.CreateNewFile(FileSize.FiftyKb, FileExtensionTypes.Txt, dirPath);
        var fileName = Path.GetFileName(actual);

        TaskEx.WaitFor(WaitForSource, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResultAsync();

        Sa.ShouldBeTrue(File.Exists(actual), $"because the file \"{actual}\" was expected to exist");
        Sa.ShouldBeGreaterThanOrEqualTo(dirInfo.GetMatchingFiles(fileName).First().Length, 50);
        return;
        bool WaitForSource() => File.Exists(actual);
    }

    [TestMethod, Description("Can create files that are of the specified size")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CreateNewFileSeventyFiveKilobytes()
    {
        const int fileSize = (int)FileSize.SeventyFiveKb;
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var fileExtension = new[]
        {
            FileExtensionTypes.Doc,
            FileExtensionTypes.Jpg,
            FileExtensionTypes.Jpeg,
            FileExtensionTypes.Pdf,
            FileExtensionTypes.Png,
            FileExtensionTypes.Rtf,
            FileExtensionTypes.Txt
        }.PickRandom();
        var actual = SeleniumBaseInstance.CreateNewFile(fileSize, fileExtension, dirPath);
        var fileName = Path.GetFileName(actual);

        TaskEx.WaitFor(WaitForSource, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResult();

        Sa.ShouldBeTrue(File.Exists(actual), $"because the file \"{actual}\" was expected to exist");
        Sa.ShouldBeGreaterThanOrEqualTo(dirInfo.GetMatchingFiles(fileName).First().Length, fileSize);
        return;
        bool WaitForSource() => File.Exists(actual);
    }

    [TestMethod, Description("Can create files that are 0 Kb in size")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CreateNewFileZeroKilobytes()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var fileExtension = new[]
        {
            FileExtensionTypes.Doc,
            FileExtensionTypes.Jpg,
            FileExtensionTypes.Jpeg,
            FileExtensionTypes.Pdf,
            FileExtensionTypes.Png,
            FileExtensionTypes.Rtf,
            FileExtensionTypes.Txt
        }.PickRandom();

        var actual = SeleniumBaseInstance.CreateNewFile(FileSize.ZeroKb, fileExtension, dirPath);
        var fileName = Path.GetFileName(actual);

        TaskEx.WaitFor(WaitForSource, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResult();

        Sa.ShouldBeTrue(File.Exists(actual), $"because the file \"{actual}\" was expected to exist");
        Sa.ShouldBeGreaterThanOrEqualTo(dirInfo.GetMatchingFiles(fileName).First().Length, 50);
        return;
        bool WaitForSource() => File.Exists(actual);
    }

    [TestMethod, Description("Can create new folders for use in test activities")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CreateNewFolder()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var folderName = GeneralExtensions.GetNewGuidAsString();
        var dirPath = Path.Combine(dirInfo.FullName, folderName);

        if (!Path.Exists(dirPath))
        {
            FileExtensions.CreateNewFolder(dirPath);
        }

        Sa.ShouldBeTrue(Path.Exists(dirPath));
    }

    [TestMethod, Description("Can delete a file created during testing activities")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void DeleteFile()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var actual = SeleniumBaseInstance.CreateNewFile(FileSize.FiftyKb, FileExtensionTypes.Txt, dirPath);
        var fileName = Path.GetFileName(actual);

        TaskEx.WaitFor(WaitForSource, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResult();
        SeleniumBaseInstance.DeleteFile(fileName, dirPath);
        Sa.ShouldBeFalse(File.Exists(actual));
        return;
        bool WaitForSource() => File.Exists(actual);

    }

    [TestMethod, Description("Can delete files created during testing activities")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void DeleteFiles()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var fileList = new List<string>();

        for (var i = 0; i < 3; i++)
        {
            var actual = SeleniumBaseInstance.CreateNewFile(FileSize.FiftyKb, FileExtensionTypes.Txt, dirPath);
            var fileName = Path.GetFileName(actual);

            fileList.Add(fileName);
        }

        FluentActions.Invoking(() => fileList.ToArray().DeleteFiles(dirPath))
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Can download files to specified location")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void DownloadFiles()
    {
        var url = $"{FrameworkTestingSettings.SELENIUM_DEV_URL}/selenium/web/downloads/file_1.txt";
        var dirInfo = TestResultsSubDirectoryInfo;
        var downloadPath = dirInfo.FullName;
        var target = Path.Combine(downloadPath, "file_1.txt");

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException("URI is invalid.");
        }

        var client = JsonServiceClientExtensions.InitHttpClient();
        var fileBytes = client.GetByteArrayAsync(uri, TestContext.CancellationToken).Result;

        File.WriteAllBytes(target, fileBytes);
        TaskEx.WaitFor(WaitForFile, FastTimeout.TimeoutToInt(), MediumQuickTimeout.TimeoutToInt()).AsTaskResult();
        Sa.ShouldBeTrue(File.Exists(target));
        return;
        bool WaitForFile() => File.Exists(target);
    }

    [TestMethod, Description("Can upload a document from Open dialog")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.FileExtensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void UploadDocument()
    {
        var dirInfo = TestResultsSubDirectoryInfo;
        var dirPath = dirInfo.FullName;
        var file = SeleniumBaseInstance.CreateNewFile(FileSize.OneKb, FileExtensionTypes.Txt, dirPath);
        var expected = Path.GetFileName(file);
        var handleToClose = string.Empty;

        try
        {
            var button = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out handleToClose)
                .GetWebElementWhenVisible<Button>(out var btnChooseFile, By.Id("upload"))
                .FindWebElement<Button>(By.Id("btn1"));
            var trigger = new Action(TriggerAction);

            FluentActions.Invoking(() => SeleniumBaseInstance.UploadDocumentWithOpenDialog(trigger, file))
                .Should()
                .NotThrow("because selecting a file for upload was not expected to cause an exception to be thrown");
            button.ClickButton(true);

            var actual = FrameworkTestsView
                .FindWebElement<Divider>(By.CssSelector("div.w3-container.w3-large.w3-border"))
                .Text;

            Sa.ShouldContainEquivalentOf(actual, expected);
            return;
            void TriggerAction() => btnChooseFile.ClickByOffsetFromWrappedElement(2, 2);
        } finally
        {
            WebDriver.CloseWindowHandle(handleToClose);
            SeleniumBaseInstance.DeleteFile(expected, dirPath);
        }
    }
}