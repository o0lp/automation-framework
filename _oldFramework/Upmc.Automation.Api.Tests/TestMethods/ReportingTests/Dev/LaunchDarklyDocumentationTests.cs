using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class LaunchDarklyDocumentationTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetLaunchDarklyDocumentationByKeyTest_ReturnsReportingResponse()
    {
        var response = await LaunchDarklyDocumentationLibrary.GetLaunchDarklyDocumentationByKeyTest(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetLaunchDarklyDocumentationsTest_ReturnsReportingResponse()
    {
        var response = await LaunchDarklyDocumentationLibrary.GetLaunchDarklyDocumentationsTest(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertLaunchDarklyDocumentationTest_ReturnsReportingResponse()
    {
        var insertModel = new LaunchDarklyDocumentationInsert
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            FlagName = "FlagA",
            OnOff = true,
            TestPath = "PathA"
        };
        var response = await LaunchDarklyDocumentationLibrary.InsertLaunchDarklyDocumentationTest(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteLaunchDarklyDocumentationByKeyTest_ReturnsReportingResponse()
    {
        var response = await LaunchDarklyDocumentationLibrary.DeleteLaunchDarklyDocumentationByKeyTest(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateLaunchDarklyDocumentationTest_ReturnsReportingResponse()
    {
        var updateModel = new LaunchDarklyDocumentationUpdate
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            FlagName = "FlagA",
            OnOff = false,
            IsRunning = false,
            TestPath = "PathA"
        };
        var response = await LaunchDarklyDocumentationLibrary.UpdateLaunchDarklyDocumentationTest(updateModel, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchLaunchDarklyDocumentationsTest_ReturnsReportingResponse()
    {
        var searchRequest = new LaunchDarklyDocumentationSearchRequest
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            FlagName = "FlagA"
        };
        var response = await LaunchDarklyDocumentationLibrary.SearchLaunchDarklyDocumentationsTest(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetLaunchDarklyDocumentationDistinctRepositoryNamesTest_ReturnsReportingResponse()
    {
        var response = await LaunchDarklyDocumentationLibrary.GetLaunchDarklyDocumentationDistinctRepositoryNamesTest(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetLaunchDarklyDocumentationFromGet_DeserializesCorrectly()
    {
        var model = new LaunchDarklyDocumentationModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            Environment = "EnvA",
            FlagName = "FlagA",
            OnOff = true,
            IsRunning = true,
            TestPath = "PathA",
            IsArchived = false,
            LastUpdated = DateTime.Now
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = LaunchDarklyDocumentationSharedSteps.GetLaunchDarklyDocumentationFromGet(response);

        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.RepositoryName.Should().Be("RepoA");
        result.Environment.Should().Be("EnvA");
        result.FlagName.Should().Be("FlagA");
        result.IsArchived.Should().BeFalse();
        result.IsRunning.Should().BeTrue();
        result.OnOff.Should().BeTrue();
        result.TestPath.Should().Be("PathA");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllLaunchDarklyDocumentationFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new LaunchDarklyDocumentationModel
            {
                Key = 1,
                RepositoryName = "RepoA",
                Environment = "EnvA",
                FlagName = "FlagA",
                OnOff = true,
                IsRunning = true,
                TestPath = "PathA",
                IsArchived = false,
                LastUpdated = DateTime.Now
            },
            new LaunchDarklyDocumentationModel
            {
                Key = 2,
                RepositoryName = "RepoB",
                Environment = "EnvB",
                FlagName = "FlagB",
                OnOff = false,
                IsRunning = false,
                TestPath = "PathB",
                IsArchived = true,
                LastUpdated = DateTime.Now.AddDays(-1)
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = LaunchDarklyDocumentationSharedSteps.GetAllLaunchDarklyDocumentationFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetLaunchDarklyDocumentationDb_ReturnsLatestOrNull()
    {
        var result = LaunchDarklyDocumentationSharedSteps.GetLaunchDarklyDocumentationDb();

        result?.Should().BeOfType<LaunchDarklyDocumentationModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetLaunchDarklyDocumentationUpdateDb_ReturnsLatestOrNull()
    {
        var result = LaunchDarklyDocumentationSharedSteps.GetLaunchDarklyDocumentationUpdateDb();

        result?.Should().BeOfType<LaunchDarklyDocumentationModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllLaunchDarklyDocumentationDb_ReturnsList()
    {
        var result = LaunchDarklyDocumentationSharedSteps.GetAllLaunchDarklyDocumentationDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<LaunchDarklyDocumentationModel>>();

        if (result.Count > 0)
        {
            result.First().Should().BeOfType<LaunchDarklyDocumentationModel>();
        }
    }
}