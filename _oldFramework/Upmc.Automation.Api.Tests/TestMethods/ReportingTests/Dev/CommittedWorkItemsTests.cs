using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class CommittedWorkItemsTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetCommittedWorkItemsByKey_ReturnsReportingResponse()
    {
        var response = await CommittedWorkItemsLibrary.GetCommittedWorkItemsByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetCommittedWorkItemsFromGet_DeserializesCorrectly()
    {
        // Arrange
        var model = new CommittedWorkItemsModel
        {
            Key = 1,
            ReleaseDefinitionId = "RD1",
            ReleaseName = "ReleaseA",
            Url = "http://test.url",
            EnvironmentDefinitionId = "ED1",
            PreviousReleaseDefinitionId = "PRD1",
            ArtifactAlias = "AliasA",
            WorkItemId = "WI1",
            Type = "Bug",
            Title = "TitleA",
            State = "Active",
            AreaPath = "AreaA",
            IterationPath = "IterA",
            ScheduledRelease = "SR1",
            LastRunDate = System.DateTime.Now,
            IsArchived = false,
            ReleaseIdentifier = "RelId1"
        };
        var serialized = Newtonsoft.Json.JsonConvert.SerializeObject(model);
        var response = new ReportingResponse { DataSerialized = serialized };

        // Act
        var result = CommittedWorkItemsSharedSteps.GetCommittedWorkItemsFromGet(response);

        // Assert
        result.Should().NotBeNull();
        result.Key.Should().Be(1);
        result.AreaPath.Should().Be("AreaA");
        result.ArtifactAlias.Should().Be("AliasA");
        result.EnvironmentDefinitionId.Should().Be("ED1");
        result.IsArchived.Should().BeFalse();
        result.IterationPath.Should().Be("IterA");
        result.PreviousReleaseDefinitionId.Should().Be("PRD1");
        result.ReleaseDefinitionId.Should().Be("RD1");
        result.ReleaseIdentifier.Should().Be("RelId1");
        result.ReleaseName.Should().Be("ReleaseA");
        result.ScheduledRelease.Should().Be("SR1");
        result.State.Should().Be("Active");
        result.Title.Should().Be("TitleA");
        result.Type.Should().Be("Bug");
        result.Url.Should().Be("http://test.url");
        result.WorkItemId.Should().Be("WI1");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllCommittedWorkItemsFromGet_DeserializesCorrectly()
    {
        // Arrange
        var models = new[]
        {
            new CommittedWorkItemsModel
            {
                Key = 1,
                ReleaseDefinitionId = "RD1",
                ReleaseName = "ReleaseA",
                Url = "http://test.url",
                EnvironmentDefinitionId = "ED1",
                PreviousReleaseDefinitionId = "PRD1",
                ArtifactAlias = "AliasA",
                WorkItemId = "WI1",
                Type = "Bug",
                Title = "TitleA",
                State = "Active",
                AreaPath = "AreaA",
                IterationPath = "IterA",
                ScheduledRelease = "SR1",
                LastRunDate = System.DateTime.Now,
                IsArchived = false,
                ReleaseIdentifier = "RelId1"
            },
            new CommittedWorkItemsModel
            {
                Key = 2,
                ReleaseDefinitionId = "RD2",
                ReleaseName = "ReleaseB",
                Url = "http://test2.url",
                EnvironmentDefinitionId = "ED2",
                PreviousReleaseDefinitionId = "PRD2",
                ArtifactAlias = "AliasB",
                WorkItemId = "WI2",
                Type = "Task",
                Title = "TitleB",
                State = "Closed",
                AreaPath = "AreaB",
                IterationPath = "IterB",
                ScheduledRelease = "SR2",
                LastRunDate = System.DateTime.Now,
                IsArchived = true,
                ReleaseIdentifier = "RelId2"
            }
        };
        var serialized = Newtonsoft.Json.JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };

        // Act
        var result = CommittedWorkItemsSharedSteps.GetAllCommittedWorkItemsFromGet(response);

        // Assert
        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllCommittedWorkItemsDb_ReturnsListOfCommittedWorkItemsModel()
    {
        // Act
        var result = CommittedWorkItemsSharedSteps.GetAllCommittedWorkItemsDb();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<List<CommittedWorkItemsModel>>();
        result?[0].Should().BeOfType<CommittedWorkItemsModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllUnarchivedCommittedWorkItemsDb_ReturnsOnlyUnarchived()
    {
        // Act
        var results = CommittedWorkItemsSharedSteps.GetAllUnarchivedCommittedWorkItemsDb();

        // Assert
        results.Should().NotBeNull();
        results.Should().BeOfType<List<CommittedWorkItemsModel>>();
        results?[0].Should().BeOfType<CommittedWorkItemsModel>();
        results?.Should().AllSatisfy(x => x.IsArchived.Should().BeFalse());
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetCommittedWorkItemsDb_ReturnsFirstCommittedWorkItemsModelOrNull()
    {
        // Act
        var result = CommittedWorkItemsSharedSteps.GetCommittedWorkItemsDb();

        // Assert
        result?.Should().BeOfType<CommittedWorkItemsModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetCommittedWorkItems_ReturnsReportingResponse()
    {
        var response = await CommittedWorkItemsLibrary.GetCommittedWorkItems(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteCommittedWorkItemsByKey_ReturnsReportingResponse()
    {
        var response = await CommittedWorkItemsLibrary.DeleteCommittedWorkItemsByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetCommittedWorkItemsDistinctArtifactAlias_ReturnsReportingResponse()
    {
        var response = await CommittedWorkItemsLibrary.GetCommittedWorkItemsDistinctArtifactAlias(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetWorkItemsFromBuild_ReturnsReportingResponse()
    {
        var response = await CommittedWorkItemsLibrary.GetWorkItemsFromBuild(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetWorkItemsFromRelease_ReturnsReportingResponse()
    {
        var response = await CommittedWorkItemsLibrary.GetWorkItemsFromRelease(1, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }
}