using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class TestDataRequirementsTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestDataRequirementByKey_ReturnsReportingResponse()
    {
        var response = await TestDataRequirementsLibrary.GetTestDataRequirementByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestDataRequirements_ReturnsReportingResponse()
    {
        var response = await TestDataRequirementsLibrary.GetTestDataRequirements("RepoA", false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertTestDataRequirement_ReturnsReportingResponse()
    {
        var insertModel = new TestDataRequirementsInsert
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            QueryText = "SELECT * FROM TableA",
            DbUser = "userA",
            Server = "ServerA",
            DbName = "DbA",
            IsArchived = false
        };
        var response = await TestDataRequirementsLibrary.InsertTestDataRequirement(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteTestDataRequirementByKey_ReturnsReportingResponse()
    {
        var response = await TestDataRequirementsLibrary.DeleteTestDataRequirementByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateTestDataRequirement_ReturnsReportingResponse()
    {
        var updateModel = new TestDataRequirementsModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            Environment = "EnvA",
            QueryText = "SELECT * FROM TableA WHERE Id = 1",
            DbUser = "userA",
            Server = "ServerA",
            DbName = "DbA",
            CreatedDate = DateTime.Now.AddDays(-1),
            UpdatedDate = DateTime.Now,
            IsArchived = true
        };
        var response = await TestDataRequirementsLibrary.UpdateTestDataRequirement(updateModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchTestDataRequirement_ReturnsReportingResponse()
    {
        var searchRequest = new TestDataRequirementsSearchRequest
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            QueryText = "SELECT * FROM TableA"
        };
        var response = await TestDataRequirementsLibrary.SearchTestDataRequirement(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestDataRequirementDistinctRepositoryNames_ReturnsReportingResponse()
    {
        var response = await TestDataRequirementsLibrary.GetTestDataRequirementDistinctRepositoryNames(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestDataRequirementSnapshot_ReturnsReportingResponse()
    {
        var response = await TestDataRequirementsLibrary.GetTestDataRequirementSnapshot(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTestDataRequirementFromGet_DeserializesCorrectly()
    {
        var model = new TestDataRequirementsModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            Environment = "EnvA",
            QueryText = "SELECT * FROM TableA",
            DbUser = "userA",
            Server = "ServerA",
            DbName = "DbA",
            CreatedDate = DateTime.Now.AddDays(-1),
            UpdatedDate = DateTime.Now,
            IsArchived = false
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = TestDataRequirementsSharedSteps.GetTestDataRequirementFromGet(response);

        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.DbName.Should().Be("DbA");
        result.DbUser.Should().Be("userA");
        result.Environment.Should().Be("EnvA");
        result.IsArchived.Should().BeFalse();
        result.QueryText.Should().Be("SELECT * FROM TableA");
        result.RepositoryName.Should().Be("RepoA");
        result.Server.Should().Be("ServerA");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllTestDataRequirementFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new TestDataRequirementsModel
            {
                Key = 1,
                RepositoryName = "RepoA",
                Environment = "EnvA",
                QueryText = "SELECT * FROM TableA",
                DbUser = "userA",
                Server = "ServerA",
                DbName = "DbA",
                CreatedDate = DateTime.Now.AddDays(-1),
                UpdatedDate = DateTime.Now,
                IsArchived = false
            },
            new TestDataRequirementsModel
            {
                Key = 2,
                RepositoryName = "RepoB",
                Environment = "EnvB",
                QueryText = "SELECT * FROM TableB",
                DbUser = "userB",
                Server = "ServerB",
                DbName = "DbB",
                CreatedDate = DateTime.Now.AddDays(-2),
                UpdatedDate = DateTime.Now.AddDays(-1),
                IsArchived = true
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = TestDataRequirementsSharedSteps.GetAllTestDataRequirementFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTestDataRequirementsSnapshotFromGet_DeserializesCorrectly()
    {
        var snapshot = new TestDataRequirementsSnapshot
        {
            Count = 2,
            Count30Days = 1,
            Repositories = new List<TestDataRequirementsRepository> { new() { RepositoryName = "RepoA", Count = 1 } },
            Newest = new List<TestDataRequirementsModel>(),
            Oldest = new List<TestDataRequirementsModel>()
        };
        var serialized = JsonConvert.SerializeObject(snapshot);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = TestDataRequirementsSharedSteps.GetTestDataRequirementsSnapshotFromGet(response);

        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result.Count30Days.Should().Be(1);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTestDataRequirementDb_ReturnsFirstOrNull()
    {
        var result = TestDataRequirementsSharedSteps.GetTestDataRequirementDb();

        result?.Should().BeOfType<TestDataRequirementsModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllFilteredTestDataRequirementDb_ReturnsList()
    {
        var result = TestDataRequirementsSharedSteps.GetAllFilteredTestDataRequirementDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<TestDataRequirementsModel>>();

        if (result.Count > 0)
        {
            result[0].Should().BeOfType<TestDataRequirementsModel>();
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFilteredTestDataRequirementDbByRepoName_ReturnsFilteredList()
    {
        var result = TestDataRequirementsSharedSteps.GetFilteredTestDataRequirementDbByRepoName("RepoA");

        result.Should().NotBeNull();
        result.Should().BeOfType<List<TestDataRequirementsModel>>();

        if (result.Count > 0)
        {
            result[0].RepositoryName.Should().Be("RepoA");
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTestDataRequirementsSnapshotDb_ReturnsSnapshot()
    {
        var result = TestDataRequirementsSharedSteps.GetTestDataRequirementsSnapshotDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<TestDataRequirementsSnapshot>();
    }
}