using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class UiPerformanceTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUiPerformanceByKey_ReturnsReportingResponse()
    {
        var response = await UiPerformanceLibrary.GetUiPerformanceByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUiPerformances_ReturnsReportingResponse()
    {
        var response = await UiPerformanceLibrary.GetUiPerformances("RepoA", false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertUiPerformance_ReturnsReportingResponse()
    {
        var insertModel = new UiPerformanceInsert
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            Url = "http://test.url",
            UsedJSHeapSize = 1000,
            TotalJSHeapSize = 2000,
            JsHeapSizeLimit = 3000,
            UsedJSHeapSize2 = 1100,
            UsedJSHeapSizePercentage = 50.0
        };
        var response = await UiPerformanceLibrary.InsertUiPerformance(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteUiPerformanceByKey_ReturnsReportingResponse()
    {
        var response = await UiPerformanceLibrary.DeleteUiPerformanceByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateUiPerformance_ReturnsReportingResponse()
    {
        var updateModel = new UiPerformanceModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            Environment = "EnvA",
            Url = "http://test.url",
            UsedJSHeapSize = 1200,
            TotalJSHeapSize = 2200,
            JsHeapSizeLimit = 3200,
            UsedJSHeapSize2 = 1300,
            UsedJSHeapSizePercentage = 60.0,
            CreatedDate = DateTime.Now.AddDays(-1),
            UpdatedDate = DateTime.Now,
            IsArchived = true
        };
        var response = await UiPerformanceLibrary.UpdateUiPerformance(updateModel, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchUiPerformances_ReturnsReportingResponse()
    {
        var searchRequest = new UiPerformanceSearchRequest
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            Url = "http://test.url"
        };
        var response = await UiPerformanceLibrary.SearchUiPerformances(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUiPerformanceDistinctRepositoryNames_ReturnsReportingResponse()
    {
        var response = await UiPerformanceLibrary.GetUiPerformanceDistinctRepositoryNames(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUiPerformanceSnapshot_ReturnsReportingResponse()
    {
        var response = await UiPerformanceLibrary.GetUiPerformanceSnapshot(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetUiPerformanceFromGet_DeserializesCorrectly()
    {
        var model = new UiPerformanceModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            Environment = "EnvA",
            Url = "http://test.url",
            UsedJSHeapSize = 1000,
            TotalJSHeapSize = 2000,
            JsHeapSizeLimit = 3000,
            UsedJSHeapSize2 = 1100,
            UsedJSHeapSizePercentage = 50.0,
            CreatedDate = DateTime.Now.AddDays(-1),
            UpdatedDate = DateTime.Now,
            IsArchived = false
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = UiPerformanceSharedSteps.GetUiPerformanceFromGet(response);

        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.Environment.Should().Be("EnvA");
        result.IsArchived.Should().BeFalse();
        result.RepositoryName.Should().Be("RepoA");
        result.Url.Should().Be("http://test.url");
        result.UsedJSHeapSize.Should().Be(1000);
        result.TotalJSHeapSize.Should().Be(2000);
        result.JsHeapSizeLimit.Should().Be(3000);
        result.UsedJSHeapSize2.Should().Be(1100);
        result.UsedJSHeapSizePercentage.Should().Be(50.0);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllUiPerformanceFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new UiPerformanceModel
            {
                Key = 1,
                RepositoryName = "RepoA",
                Environment = "EnvA",
                Url = "http://test.url",
                UsedJSHeapSize = 1000,
                TotalJSHeapSize = 2000,
                JsHeapSizeLimit = 3000,
                UsedJSHeapSize2 = 1100,
                UsedJSHeapSizePercentage = 50.0,
                CreatedDate = DateTime.Now.AddDays(-1),
                UpdatedDate = DateTime.Now,
                IsArchived = false
            },
            new UiPerformanceModel
            {
                Key = 2,
                RepositoryName = "RepoB",
                Environment = "EnvB",
                Url = "http://test2.url",
                UsedJSHeapSize = 2000,
                TotalJSHeapSize = 4000,
                JsHeapSizeLimit = 6000,
                UsedJSHeapSize2 = 2100,
                UsedJSHeapSizePercentage = 75.0,
                CreatedDate = DateTime.Now.AddDays(-2),
                UpdatedDate = DateTime.Now.AddDays(-1),
                IsArchived = true
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = UiPerformanceSharedSteps.GetAllUiPerformanceFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetUiPerformanceSnapshotFromGet_DeserializesCorrectly()
    {
        var snapshot = new UiPerformanceSnapshot
        {
            Count = 2,
            Count30Days = 1,
            Repositories = new List<UiPerformanceRepository> { new() { RepositoryName = "RepoA", Count = 1 } },
            Newest = new List<UiPerformanceModel>(),
            Oldest = new List<UiPerformanceModel>()
        };
        var serialized = JsonConvert.SerializeObject(snapshot);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = UiPerformanceSharedSteps.GetUiPerformanceSnapshotFromGet(response);

        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result.Count30Days.Should().Be(1);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetUiPerformanceDb_ReturnsFirstOrNull()
    {
        var result = UiPerformanceSharedSteps.GetUiPerformanceDb();

        result?.Should().BeOfType<UiPerformanceModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllFilteredUiPerformanceDb_ReturnsList()
    {
        var result = UiPerformanceSharedSteps.GetAllFilteredUiPerformanceDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<UiPerformanceModel>>();

        if (result.Count > 0)
        {
            result[0].Should().BeOfType<UiPerformanceModel>();
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFilteredUiPerformanceDbByRepoName_ReturnsFilteredList()
    {
        var result = UiPerformanceSharedSteps.GetFilteredUiPerformanceDbByRepoName("RepoA");

        result.Should().NotBeNull();
        result.Should().BeOfType<List<UiPerformanceModel>>();

        if (result.Count > 0)
        {
            result[0].RepositoryName.Should().Be("RepoA");
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetUiPerformanceSnapshotDb_ReturnsSnapshot()
    {
        var result = UiPerformanceSharedSteps.GetUiPerformanceSnapshotDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<UiPerformanceSnapshot>();
    }
}