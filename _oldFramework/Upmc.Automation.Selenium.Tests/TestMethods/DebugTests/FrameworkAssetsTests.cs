#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.TestMethods.DebugTests;

[TestClass]
public sealed class FrameworkAssetsTests : SeleniumBaseTest
{
    [TestMethod, TestCategory<TestTrait>(TestTrait.Assets, TestTrait.Debug)]
    public void Debug_Identify_Broken_Links_In_Html_SourceFiles()
    {
        var collection = new List<string>();
        var excluded = new[]
        {
            AvailablePageLinks.AvailablePagesTable.RelativePath,
            AvailablePageLinks.CloseableWindow.RelativePath,
            AvailablePageLinks.Macbeth.RelativePath
        };

        try
        {
            AvailablePageLinks
                .GetAvailablePageLinks
                .ForEach(apl =>
                {
                    try
                    {
                        if (excluded.Any(ex => ex.Equals(apl.RelativePath)))
                        {
                            return;
                        }

                        FrameworkTestsView
                            .OpenAvailablePage(apl)
                            .FindWebElements<Hyperlink>(By.CssSelector("a:not([href^='#'])"))
                            .ForEach(l =>
                            {
                                l.ScrollIntoView().HighlightOrUnHighlightElement();

                                if (l.Href.IsNullOrEmpty() || l.Href.StartsWith("javascript:window.open"))
                                {
                                    return;
                                }

                                var path = l.Href.Replace("file:///", "").Replace("#", "");

                                if (path.IsNullOrEmpty() || File.Exists(path))
                                {
                                    return;
                                }

                                if (!collection.Any(c => c.HasValue(apl.RelativePath)))
                                {
                                    collection.Add($"Page: {apl.RelativePath}");
                                }

                                if (!collection.Any(c => c.HasValue(path)))
                                {
                                    collection.Add($"   Path: {path}");
                                }
                            });
                    } catch (UnhandledAlertException)
                    {
                        SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
                    }
                });
        } finally
        {
            collection.ForEach(Console.WriteLine);
        }
    }

    [TestMethod, TestCategory<TestTrait>(TestTrait.Assets, TestTrait.Debug)]
    public void Debug_Identify_Broken_Links_On_Page()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElements<Hyperlink>(By.CssSelector("a:not([href^='#'])"))
            .ForEach(l =>
            {
                if (l.Href.IsNullOrEmpty() || l.Href.StartsWith("javascript:window.open"))
                {
                    return;
                }

                l.ScrollIntoView().HighlightOrUnHighlightElement();
                var path = l.Href.Replace("file:///", "").Replace("#", "");

                if (path.IsNullOrEmpty() || File.Exists(path))
                {
                    return;
                }

                Console.WriteLine($"{l.LinkText}  Broken Link: {path}");
            });
    }

    [TestMethod, TestCategory<TestTrait>(TestTrait.Assets)]
    public void Debug_Output_Extraneous_Asset_Html_Source_Files()
    {
        var assemblyLocation = Assembly.GetExecutingAssembly().Location;
        var directoryName = Path.GetDirectoryName(assemblyLocation);
        var extensions = new[] { ".html", ".xhtml" };
        var linksList = AvailablePageLinks.GetAvailablePageLinks;
        var source = new DirectoryInfo($@"{directoryName}\Assets\Html").FullName;

        Directory
            .EnumerateFiles(source, "*.*", SearchOption.AllDirectories)
            .Where(s => extensions.Any(ext => ext == Path.GetExtension(s)))
            .OrderBy(f => f)
            .ForEach(file =>
            {
                var fName = file.Replace($"{source}\\", "").Replace("\\", "/");
                var value = linksList.FirstOrDefault(l => l.RelativePath.HasValue(fName))?.RelativePath;

                if (!value.IsNullOrEmpty())
                {
                    return;
                }

                Console.WriteLine($"{file}");
                //File.Delete(file);
            });
    }
}