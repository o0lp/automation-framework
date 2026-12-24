#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class TableElementsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get a collection of rows in the table header")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void ColumnHeaders()
    {
        var actual = new List<string>();
        var by = By.CssSelector("thead > tr > th");
        var table = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SortableTable)
            .FindWebElement<Table>(By.TagName("table"));
        var expected = table.WrappedElement.FindElements(by).Select(e => e.Text).ToList();

        Sa.ShouldNotThrowException(() => actual = table.ColumnHeaders);
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a collection of row in the header of a disabled table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void Disabled()
    {
        var by = By.TagName("table");
        var table = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SortableTable)
            .FindWebElement<Table>(by);

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            var expected = table.ColumnHeaders.ToList();

            table.ExecuteJavascriptOnElement("return arguments[0].disabled = true;");
            table.WaitUntilDisabled(SuperShortTimeout, UltraFastTimeout);

            var actual = FrameworkTestsView
                .FindWebElement<Table>(by)
                .ColumnHeaders;
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can find a table row by value")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void FindRowByValue()
    {
        TableRow? tableRow = null;
        var by = By.CssSelector("tr > td:nth-child(1)");
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SortableTable)
            .GetWebElement<Table>(out var table, By.TagName("table"))
            .FindWebElements<TableRow>(by)
            .PickRandom()
            .Text;

        Sa.ShouldNotThrowException(() => tableRow = table.FindRowByValue(expected));
        Sa.ShouldContainEquivalentOf(tableRow!.InnerText.EnumerateGridRowText(), expected);
    }

    [TestMethod, Description("Can get a TableCell collection representing the headers of the table under test")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void GetHeaders()
    {
        IList<TableCell>? headers = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SortableTable)
            .GetWebElement<Table>(out var table, By.TagName("table"));
        FluentActions.Invoking(() => headers = table.GetHeaders)
            .Should()
            .NotThrow();

        var actual = headers!.Select(e => e.TableCellValue).ToList();
        var expected = table.WrappedElement.FindElements(By.TagName("th")).Select(e => e.Text).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a random IWebElement representing a row in the table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void GetRandomRow()
    {
        IWebElement? row = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Tables)
            .GetWebElement<Table>(out var table, By.Id("table_1"));
        Sa.ShouldNotThrowException(() => row = table.GetRandomRow());

        var actual = table
            .WrappedElement
            .FindElements(By.CssSelector("tbody > tr"))
            .Select(e => e.Text).ToList();
        var expected = row!.Text;

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can get a random IWebElement representing a row in the table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void GetRandomTableRow()
    {
        TableRow? tableRow = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Tables)
            .GetWebElement<Table>(out var table, By.Id("table_1"));
        Sa.ShouldNotThrowException(() => tableRow = table.GetRandomTableRow());

        var actual = table.GetRows().Select(e => e.Text).ToList();
        var expected = tableRow!.Text;

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can get all rows in a table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void GetRows()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Tables)
            .FindWebElement<Table>(By.Id("table_1"))
            .GetRows()
            .Count;
        var expected = WebDriver.FindElements(By.CssSelector("#table_1 > tbody > tr")).Count;

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can convert table data to a list of objects")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void GetTableData()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SortableTable)
            .GetWebElement<Table>(out var table, By.Id("table_1"));

        var expected = table
            .GetRows()
            .PickRandom()
            .Cell(0).TableCellValue;
        var actual = table
            .GetTableData()
            .ToListOfObjects<SortableTableUiModel>()
            .FirstOrDefault(r => r.CompanyName.HasValue(expected));

        Sa.ShouldNotBeNull(actual!);
    }

    [TestMethod, Description("Can instantiate a reference for a hidden table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void Hidden()
    {
        Table? table = null;
        var by = By.TagName("table");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.HiddenTable);
        Sa.ShouldNotThrowException(() => table = FrameworkTestsView.FindHiddenWebElement<Table>(By.TagName("table")));
        Sa.ShouldNotBeNull(table!);
        Sa.ShouldBeTrue(table!.Hidden, $"because the element located by \"{by.Criteria}\" was expected to be hidden");
    }

    [TestMethod, Description("Can move to a row by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void MoveToRowByIndex()
    {
        var table = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TableWithFixedHeader)
            .FindWebElement<Table>(By.CssSelector("div > #table_1"));
        var rows = table.GetRows().ToList();
        var tableRow = rows.PickRandom();
        var index = rows.FindIndex(r => r.Equals(tableRow));

        Sa.ShouldNotThrowException(() => table.MoveToRowByIndex(index));
    }

    [TestMethod, Description("Can get count of rows in table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void TableRowCount()
    {
        var actual = 0;
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TableWithFixedHeader)
            .GetWebElement<Table>(out var table, By.Id("table_1"))
            .FindWebElements<TableRow>(By.CssSelector("#table_1 > tbody > tr"))
            .Count;

        Sa.ShouldNotThrowException(() => actual = table.TableRowCount);
        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can get a collection of tbody elements in the table (typically found in tables with multiple/with nested tbody")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void TbodyCollection()
    {
        IEnumerable<Tbody>? actual = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TableWithFixedHeader)
            .GetWebElement<Table>(out var table, By.Id("table_1"));
        Sa.ShouldNotThrowException(() => actual = table.TbodyCollection);
        Sa.ShouldBe(actual!.Count(), 1);
    }

    [TestMethod, Description("Can get a tbody element by index (typically for use in tables multiple/with nested tbody)")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Tables, TestTrait.Selenium, TestTrait.PR)]
    public void TbodyElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultipleTbodyTags)
            .GetWebElement<Table>(out var table, By.TagName("table"));
        Sa.ShouldNotThrowException(() => table.TbodyElement(2));
    }
}