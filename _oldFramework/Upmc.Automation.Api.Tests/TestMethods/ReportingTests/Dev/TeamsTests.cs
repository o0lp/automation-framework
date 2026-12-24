using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class TeamsTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTeams_ReturnsReportingResponse()
    {
        var response = await TeamsLibrary.GetTeams(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteTeamByKey_ReturnsReportingResponse()
    {
        var response = await TeamsLibrary.DeleteTeamByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertTeam_ReturnsReportingResponse()
    {
        var insertModel = new TeamsInsert
        {
            TeamName = "TeamA",
            Email = "teama@example.com"
        };
        var response = await TeamsLibrary.InsertTeam(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateTeam_ReturnsReportingResponse()
    {
        var updateModel = new TeamsUpdate
        {
            TeamName = "TeamA",
            Email = "teama_updated@example.com",
            IsArchived = true
        };
        var response = await TeamsLibrary.UpdateTeam(updateModel, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTeamsFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new TeamsModel
            {
                Key = 1,
                TeamName = "TeamA",
                Email = "teama@example.com",
                IsArchived = false
            },
            new TeamsModel
            {
                Key = 2,
                TeamName = "TeamB",
                Email = "teamb@example.com",
                IsArchived = true
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = TeamsSharedSteps.GetTeams(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetTeamsDb_ReturnsList()
    {
        var result = TeamsSharedSteps.GetTeamsDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<TeamsModel>>();

        if (result.Count <= 0)
        {
            return;
        }

        result[0].Should().BeOfType<TeamsModel>();
    }
}