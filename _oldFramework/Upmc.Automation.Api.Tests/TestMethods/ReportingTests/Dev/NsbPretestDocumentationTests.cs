using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class NsbPretestDocumentationTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetNsbPretestDocumentationByKey_ReturnsReportingResponse()
    {
        var response = await NsbPretestDocumentationLibrary.GetNsbPretestDocumentationByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetNsbPretestDocumentations_ReturnsReportingResponse()
    {
        var response = await NsbPretestDocumentationLibrary.GetNsbPretestDocumentations("RepoA", false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertNsbPretestDocumentation_ReturnsReportingResponse()
    {
        var insertModel = new NsbPretestDocumentationInsert
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            TokenName = "TokenA",
            PortNumber = "8080"
        };
        var response = await NsbPretestDocumentationLibrary.InsertNsbPretestDocumentation(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteNsbPretestDocumentationByKey_ReturnsReportingResponse()
    {
        var response = await NsbPretestDocumentationLibrary.DeleteNsbPretestDocumentationByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateNsbPretestDocumentation_ReturnsReportingResponse()
    {
        var updateModel = new NsbPretestDocumentationUpdate
        {
            RepositoryName = "RepoA",
            Server = "ServerA",
            Tags = "TagA",
            HealthCheckUrl = "http://health.url",
            VersionCheckUrl = "http://version.url",
            DefaultCheckUrl = "http://default.url",
            InfoCheckUrl = "http://info.url",
            Reason = "ReasonA",
            ExpectedStatusCodeHealth = "500",
            ExpectedStatusCodeVersion = "500",
            ExpectedStatusCodeDefault = "500",
            ExpectedStatusCodeInfo = "500",
            Name = "NameA",
            IsDrMode = true,
            IsDarkDeployed = true,
            TeamName = "TeamA"
        };
        var response = await NsbPretestDocumentationLibrary.UpdateNsbPretestDocumentation(updateModel, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchNsbPretestDocumentations_ReturnsReportingResponse()
    {
        var searchRequest = new NsbPretestDocumentationSearchRequest
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            TokenName = "TokenA"
        };
        var response = await NsbPretestDocumentationLibrary.SearchNsbPretestDocumentations(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetNsbPretestDocumentationDistinctRepositoryNames_ReturnsReportingResponse()
    {
        var response = await NsbPretestDocumentationLibrary.GetNsbPretestDocumentationDistinctRepositoryNames(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetNsbPretestDocumentationSnapshot_ReturnsReportingResponse()
    {
        var response = await NsbPretestDocumentationLibrary.GetNsbPretestDocumentationSnapshot(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task RunNsbPretestDocumentationRefreshData_ReturnsReportingResponse()
    {
        var syncModel = new DocumentationSync
        {
            RepositoryName = "RepoA",
            Environment = "EnvA"
        };
        var response = await NsbPretestDocumentationLibrary.RunNsbPretestDocumentationRefreshData(syncModel, true, true, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetNsbPretestDocumentationFromGet_DeserializesCorrectly()
    {
        var model = new NsbPretestDocumentationModel
        {
            Key = 1,
            RepositoryName = "RepoA",
            Environment = "EnvA",
            TokenName = "TokenA",
            PortNumber = "8080",
            Server = "ServerA",
            Tags = "TagA",
            HealthCheckUrl = "http://health.url",
            VersionCheckUrl = "http://version.url",
            DefaultCheckUrl = "http://default.url",
            InfoCheckUrl = "http://info.url",
            Reason = "ReasonA",
            LastRunDate = DateTime.Now,
            IsRunningHealth = true,
            IsRunningVersion = true,
            IsRunningDefault = true,
            IsRunningInfo = true,
            IsArchived = false,
            ExpectedStatusCodeHealth = "200",
            ExpectedStatusCodeVersion = "200",
            ExpectedStatusCodeDefault = "200",
            ExpectedStatusCodeInfo = "200",
            Name = "NameA",
            IsDrMode = false,
            IsDarkDeployed = false,
            TeamName = "TeamA",
            Owners = [new NsbPretestDocumentationOwnerDto { OwnerId = 1, TeamName = "TeamA" }]
        };
        var serialized = JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = NsbPretestDocumentationSharedSteps.GetNsbPretestDocumentationFromGet(response);

        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.RepositoryName.Should().Be("RepoA");
        result.Environment.Should().Be("EnvA");
        result.TokenName.Should().Be("TokenA");
        result.PortNumber.Should().Be("8080");
        result.Server.Should().Be("ServerA");
        result.Tags.Should().Be("TagA");
        result.HealthCheckUrl.Should().Be("http://health.url");
        result.VersionCheckUrl.Should().Be("http://version.url");
        result.DefaultCheckUrl.Should().Be("http://default.url");
        result.InfoCheckUrl.Should().Be("http://info.url");
        result.Reason.Should().Be("ReasonA");
        result.IsArchived.Should().BeFalse();
        result.TeamName.Should().Be("TeamA");
        result.Owners.Should().NotBeNull();
        result.Owners[0].OwnerId.Should().Be(1);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllNsbPretestDocumentationFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new NsbPretestDocumentationModel
            {
                Key = 1,
                RepositoryName = "RepoA",
                Environment = "EnvA",
                TokenName = "TokenA",
                PortNumber = "8080",
                Server = "ServerA",
                Tags = "TagA",
                HealthCheckUrl = "http://health.url",
                VersionCheckUrl = "http://version.url",
                DefaultCheckUrl = "http://default.url",
                InfoCheckUrl = "http://info.url",
                Reason = "ReasonA",
                LastRunDate = DateTime.Now,
                IsRunningHealth = true,
                IsRunningVersion = true,
                IsRunningDefault = true,
                IsRunningInfo = true,
                IsArchived = false,
                ExpectedStatusCodeHealth = "200",
                ExpectedStatusCodeVersion = "200",
                ExpectedStatusCodeDefault = "200",
                ExpectedStatusCodeInfo = "200",
                Name = "NameA",
                IsDrMode = false,
                IsDarkDeployed = false,
                TeamName = "TeamA",
                Owners = [new NsbPretestDocumentationOwnerDto {OwnerId = 1, TeamName = "TeamA"}]
            },
            new NsbPretestDocumentationModel
            {
                Key = 2,
                RepositoryName = "RepoB",
                Environment = "EnvB",
                TokenName = "TokenB",
                PortNumber = "8081",
                Server = "ServerB",
                Tags = "TagB",
                HealthCheckUrl = "http://health2.url",
                VersionCheckUrl = "http://version2.url",
                DefaultCheckUrl = "http://default2.url",
                InfoCheckUrl = "http://info2.url",
                Reason = "ReasonB",
                LastRunDate = DateTime.Now.AddDays(-1),
                IsRunningHealth = false,
                IsRunningVersion = false,
                IsRunningDefault = false,
                IsRunningInfo = false,
                IsArchived = true,
                ExpectedStatusCodeHealth = "500",
                ExpectedStatusCodeVersion = "500",
                ExpectedStatusCodeDefault = "500",
                ExpectedStatusCodeInfo = "500",
                Name = "NameB",
                IsDrMode = true,
                IsDarkDeployed = true,
                TeamName = "TeamB",
                Owners = [new NsbPretestDocumentationOwnerDto {OwnerId = 2, TeamName = "TeamB"}]
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = NsbPretestDocumentationSharedSteps.GetAllNsbPretestDocumentationFromGet(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetNsbPretestDocumentationSnapshotFromGet_DeserializesCorrectly()
    {
        var snapshot = new NsbPretestDocumentationSnapshot
        {
            Count = 2,
            Count30Days = 1,
            Repositories = [new NsbPretestDocumentationRepository { RepositoryName = "RepoA", Count = 1 }],
            Newest = [],
            Oldest = []
        };
        var serialized = JsonConvert.SerializeObject(snapshot);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = NsbPretestDocumentationSharedSteps.GetNsbPretestDocumentationSnapshotFromGet(response);

        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result.Count30Days.Should().Be(1);
        result.Repositories.First().RepositoryName.Should().Be("RepoA");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetNsbPretestDocumentationDb_ReturnsFirstOrNull()
    {
        var result = NsbPretestDocumentationSharedSteps.GetNsbPretestDocumentationDb();

        result?.Should().BeOfType<NsbPretestDocumentationModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetFilteredNsbPretestDocumentationDbByRepoName_ReturnsFilteredList()
    {
        var result = NsbPretestDocumentationSharedSteps.GetFilteredNsbPretestDocumentationDbByRepoName("RepoA");

        result.Should().NotBeNull();
        result.Should().BeOfType<List<NsbPretestDocumentationModel>>();

        if (result.Count > 0)
        {
            result[0].RepositoryName.Should().Be("RepoA");
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetNsbPretestDocumentationTokenInformationDbByRepoName_ReturnsTokenInfoList()
    {
        var result = NsbPretestDocumentationSharedSteps.GetNsbPretestDocumentationTokenInformationDbByRepoName("RepoA");

        result.Should().NotBeNull();
        result.Should().BeOfType<List<TokenInformation>>();

        if (result.Count > 0)
        {
            result[0].Should().BeOfType<TokenInformation>();
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetNsbPretestDocumentationSnapshotDb_ReturnsSnapshot()
    {
        var result = NsbPretestDocumentationSharedSteps.GetNsbPretestDocumentationSnapshotDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<NsbPretestDocumentationSnapshot>();
    }
}