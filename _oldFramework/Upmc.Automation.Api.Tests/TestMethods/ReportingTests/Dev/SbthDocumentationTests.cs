using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class SbthDocumentationTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetSbthDocumentationByKeyTest_ReturnsReportingResponse()
    {
        var response = await SbthDocumentationLibrary.GetSbthDocumentationByKeyTest(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetSbthDocumentationsTest_ReturnsReportingResponse()
    {
        var response = await SbthDocumentationLibrary.GetSbthDocumentationsTest(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertSbthDocumentationTest_ReturnsReportingResponse()
    {
        var insertModel = new SbthDocumentationInsert
        {
            RepoName = "RepoA",
            Environment = "EnvA",
            EndpointName = "EndpointA",
            CommandType = "CommandA",
            TestPath = "PathA"
        };
        var response = await SbthDocumentationLibrary.InsertSbthDocumentationTest(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteSbthDocumentationByKeyTest_ReturnsReportingResponse()
    {
        var response = await SbthDocumentationLibrary.DeleteSbthDocumentationByKeyTest(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateSbthDocumentationTest_ReturnsReportingResponse()
    {
        var updateModel = new SbthDocumentationUpdate
        {
            RepoName = "RepoA",
            Environment = "EnvA",
            EndpointName = "EndpointA",
            CommandType = "CommandA",
            IsRunning = false,
            TestPath = "PathA"
        };
        var response = await SbthDocumentationLibrary.UpdateSbthDocumentationTest(updateModel, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchSbthDocumentationsTest_ReturnsReportingResponse()
    {
        var searchRequest = new SbthDocumentationSearchRequest
        {
            RepoName = "RepoA",
            Environment = "EnvA",
            EndpointName = "EndpointA"
        };
        var response = await SbthDocumentationLibrary.SearchSbthDocumentationsTest(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetSbthDocumentationDistinctRepositoryNamesTest_ReturnsReportingResponse()
    {
        var response = await SbthDocumentationLibrary.GetSbthDocumentationDistinctRepositoryNamesTest(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetSbthDocumentationFromGet_DeserializesCorrectly()
    {
        var model = new SbthDocumentationModel
        {
            Key = 1,
            RepoName = "RepoA",
            Environment = "EnvA",
            EndpointName = "EndpointA",
            CommandType = "CommandA",
            IsRunning = true,
            TestPath = "PathA",
            IsArchived = false,
            LastUpdated = DateTime.Now
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = SbthDocumentationSharedSteps.GetSbthDocumentationFromGet(response);

        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.CommandType.Should().Be("CommandA");
        result.Environment.Should().Be("EnvA");
        result.EndpointName.Should().Be("EndpointA");
        result.IsArchived.Should().BeFalse();
        result.IsRunning.Should().BeTrue();
        result.RepoName.Should().Be("RepoA");
        result.TestPath.Should().Be("PathA");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllSbthDocumentationFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new SbthDocumentationModel
            {
                Key = 1,
                RepoName = "RepoA",
                Environment = "EnvA",
                EndpointName = "EndpointA",
                CommandType = "CommandA",
                IsRunning = true,
                TestPath = "PathA",
                IsArchived = false,
                LastUpdated = DateTime.Now
            },
            new SbthDocumentationModel
            {
                Key = 2,
                RepoName = "RepoB",
                Environment = "EnvB",
                EndpointName = "EndpointB",
                CommandType = "CommandB",
                IsRunning = false,
                TestPath = "PathB",
                IsArchived = true,
                LastUpdated = DateTime.Now.AddDays(-1)
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = SbthDocumentationSharedSteps.GetAllSbthDocumentationFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetSbthDocumentationDb_ReturnsLatestOrNull()
    {
        var result = SbthDocumentationSharedSteps.GetSbthDocumentationDb();

        result?.Should().BeOfType<SbthDocumentationModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetSbthDocumentationUpdateDb_ReturnsLatestOrNull()
    {
        var result = SbthDocumentationSharedSteps.GetSbthDocumentationUpdateDb();

        result?.Should().BeOfType<SbthDocumentationModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllSbthDocumentationDb_ReturnsList()
    {
        var result = SbthDocumentationSharedSteps.GetAllSbthDocumentationDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<SbthDocumentationModel>>();

        if (result.Count > 0)
        {
            result[0].Should().BeOfType<SbthDocumentationModel>();
        }
    }
}