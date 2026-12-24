using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class TestingPageTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTestingPageFromGet_DeserializesCorrectly()
    {
        var model = new TestingPageModel
        {
            Key = 1,
            IsArchived = false
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = TestingPageSharedSteps.GetTestingPageFromGet(response);

        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.IsArchived.Should().BeFalse();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllTestingPageFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new TestingPageModel
            {
                Key = 1,
                IsArchived = false
            },
            new TestingPageModel
            {
                Key = 2,
                IsArchived = true
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = TestingPageSharedSteps.GetAllTestingPageFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTestingPageDb_ReturnsFirstOrNull()
    {
        var result = TestingPageSharedSteps.GetTestingPageDb();

        result.Should().BeOfType<List<TestingPageModel>>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestingPageByKeyTest_ReturnsReportingResponse()
    {
        var response = await TestingPageLibrary.GetTestingPageByKeyTest(1);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestingPagesTest_ReturnsReportingResponse()
    {
        var response = await TestingPageLibrary.GetTestingPagesTest();

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertTestingPageTest_ReturnsReportingResponse()
    {
        var response = await TestingPageLibrary.InsertTestingPageTest();

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteTestingPageByKeyTest_ReturnsReportingResponse()
    {
        var response = await TestingPageLibrary.DeleteTestingPageByKeyTest(1);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateTestingPageTest_ReturnsReportingResponse()
    {
        var model = new TestingPageModel
        {
            Key = 1,
            Text = "Updated Text",
            Date = DateTime.Now,
            IsArchived = false
        };
        var response = await TestingPageLibrary.UpdateTestingPageTest(model, 1);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }
}