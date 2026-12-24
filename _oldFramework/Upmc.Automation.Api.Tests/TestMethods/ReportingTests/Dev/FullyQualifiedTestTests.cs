using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class FullyQualifiedTestTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetFullyQualifiedTestByKey_ReturnsReportingResponse()
    {
        var response = await FullyQualifiedTestLibrary.GetFullyQualifiedTestByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetFullyQualifiedTests_ReturnsReportingResponse()
    {
        var response = await FullyQualifiedTestLibrary.GetFullyQualifiedTests("RepoA", false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertFullyQualifiedTest_ReturnsReportingResponse()
    {
        var insertModel = new FullyQualifiedTestInsert
        {
            Key = 1,
            RepositoryName = "RepoA",
            TestTag = "TagA",
            TestPath = "PathA",
            IsArchived = false,
            TeamName = "TeamA"
        };
        var response = await FullyQualifiedTestLibrary.InsertFullyQualifiedTest(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteFullyQualifiedTestByKey_ReturnsReportingResponse()
    {
        var response = await FullyQualifiedTestLibrary.DeleteFullyQualifiedTestByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateFullyQualifiedTest_ReturnsReportingResponse()
    {
        var updateModel = new FullyQualifiedTestModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            TestTag = "TagA",
            TestPath = "PathA",
            CreatedDate = DateTime.Now.AddDays(-10),
            UpdatedDate = DateTime.Now,
            IsArchived = false,
            TeamName = "TeamA",
            Owners = [new FullyQualifiedTestOwnerDto { OwnerId = 1, TeamName = "TeamA" }]
        };
        var response = await FullyQualifiedTestLibrary.UpdateFullyQualifiedTest(updateModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchFullyQualifiedTests_ReturnsReportingResponse()
    {
        var searchRequest = new FullyQualifiedTestSearchRequest
        {
            RepositoryName = "RepoA",
            TestTag = "TagA",
            TestPath = "PathA",
            TeamName = "TeamA"
        };
        var response = await FullyQualifiedTestLibrary.SearchFullyQualifiedTests(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetFullyQualifiedTestDistinctRepositoryNames_ReturnsReportingResponse()
    {
        var response = await FullyQualifiedTestLibrary.GetFullyQualifiedTestDistinctRepositoryNames(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetFullyQualifiedTestSnapshot_ReturnsReportingResponse()
    {
        var response = await FullyQualifiedTestLibrary.GetFullyQualifiedTestSnapshot(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SyncFullyQualifiedTest_ReturnsReportingResponse()
    {
        var response = await FullyQualifiedTestLibrary.SyncFullyQualifiedTest(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFullyQualifiedTestFromGet_DeserializesCorrectly()
    {
        var model = new FullyQualifiedTestModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            TestTag = "TagA",
            TestPath = "PathA",
            CreatedDate = DateTime.Now.AddDays(-10),
            UpdatedDate = DateTime.Now,
            IsArchived = false,
            TeamName = "TeamA",
            Owners = [new FullyQualifiedTestOwnerDto { OwnerId = 1, TeamName = "TeamA" }]
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = FullyQualifiedTestSharedSteps.GetFullyQualifiedTestFromGet(response);

        result.Should().NotBeNull();
        result.IsArchived.Should().BeFalse();
        result.Key.Should().Be(1);
        result.Owners.Should().NotBeNull();
        result.RepositoryName.Should().Be("RepoA");
        result.TeamName.Should().Be("TeamA");
        result.TestPath.Should().Be("PathA");
        result.TestTag.Should().Be("TagA");
        result.Owners[0].OwnerId.Should().Be(1);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllFullyQualifiedTestFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new FullyQualifiedTestModel
            {
                Key = 1,
                RepositoryName = "RepoA",
                TestTag = "TagA",
                TestPath = "PathA",
                CreatedDate = DateTime.Now.AddDays(-10),
                UpdatedDate = DateTime.Now,
                IsArchived = false,
                TeamName = "TeamA",
                Owners = [new FullyQualifiedTestOwnerDto {OwnerId = 1, TeamName = "TeamA"}]
            },
            new FullyQualifiedTestModel
            {
                Key = 2,
                RepositoryName = "RepoB",
                TestTag = "TagB",
                TestPath = "PathB",
                CreatedDate = DateTime.Now.AddDays(-20),
                UpdatedDate = DateTime.Now.AddDays(-1),
                IsArchived = true,
                TeamName = "TeamB",
                Owners = [new FullyQualifiedTestOwnerDto {OwnerId = 2, TeamName = "TeamB"}]
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = FullyQualifiedTestSharedSteps.GetAllFullyQualifiedTestFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFullyQualifiedTestSnapshotFromGet_DeserializesCorrectly()
    {
        var snapshot = new FullyQualifiedTestSnapshot
        {
            Count = 2,
            Count30Days = 1,
            Repositories = [new FullyQualifiedTestRepository { RepositoryName = "RepoA", Count = 1 }],
            Newest = [],
            Oldest = []
        };
        var serialized = JsonConvert.SerializeObject(snapshot);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = FullyQualifiedTestSharedSteps.GetFullyQualifiedTestSnapshotFromGet(response);

        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result.Count30Days.Should().Be(1);
        result.Repositories.First().RepositoryName.Should().Be("RepoA");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFullyQualifiedTestDb_ReturnsFirstOrNull()
    {
        var result = FullyQualifiedTestSharedSteps.GetFullyQualifiedTestDb();

        result?.Should().BeOfType<FullyQualifiedTestModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFilteredFullyQualifiedTestDbByRepoName_ReturnsFilteredList()
    {
        var result = FullyQualifiedTestSharedSteps.GetFilteredFullyQualifiedTestDbByRepoName("RepoA");

        result.Should().NotBeNull();
        result.Should().BeOfType<List<FullyQualifiedTestModel>>();

        if (result.Count > 0)
        {
            result[0].RepositoryName.Should().Be("RepoA");
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFullyQualifiedTestSnapshotDb_ReturnsSnapshot()
    {
        var result = FullyQualifiedTestSharedSteps.GetFullyQualifiedTestSnapshotDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<FullyQualifiedTestSnapshot>();
    }
}