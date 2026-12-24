using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.AgentSettings.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class AgentSettingsTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetAgentSettingsTest_ReturnsReportingResponse()
    {
        // Act
        var response = await AgentSettingsLibrary.GetAgentSettingsTest(false);

        // Assert
        response.Should().NotBeNull("Response should not be null");
        response.Should().BeOfType<ReportingResponse>("Response should be of type ReportingResponse");
        response.DataResponse.Should().NotBeNull("DataResponse should not be null");
        response.Request.Should().NotBeNull("Request should not be null");
        response.RequestUrl.Should().NotBeNull("RequestUrl should not be null");
        response.DataSerialized.Should().NotBeNull("DataSerialized should not be null");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllAgentSettingsValuesFromGet_DeserializesCorrectly()
    {
        // Arrange
        var models = new[]
        {
            new AgentSettingsModel
            {
                Key = 1,
                DropLocation = "DropA",
                SettingsDeployLocation = "DeployA",
                MachineName = "MachineA",
                ScreenshotsSharedFolder = "ScreenshotsA",
                TestUserEmail = "userA@test.com"
            },
            new AgentSettingsModel
            {
                Key = 2,
                DropLocation = "DropB",
                SettingsDeployLocation = "DeployB",
                MachineName = "MachineB",
                ScreenshotsSharedFolder = "ScreenshotsB",
                TestUserEmail = "userB@test.com"
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };

        // Act
        var result = AgentSettingsSharedSteps.GetAllAgentSettingsValuesFromGet(response);

        // Assert
        result.Should().HaveCount(2, "Should deserialize two AgentSettingsModel objects");
        result[0].Key.Should().Be(1);
        result[0].DropLocation.Should().Be("DropA");
        result[0].MachineName.Should().Be("MachineA");
        result[0].ScreenshotsSharedFolder.Should().Be("ScreenshotsA");
        result[0].SettingsDeployLocation.Should().Be("DeployA");
        result[0].TestUserEmail.Should().Be("userA@test.com");
        result[1].Key.Should().Be(2);
        result[1].DropLocation.Should().Be("DropB");
        result[1].MachineName.Should().Be("MachineB");
        result[1].ScreenshotsSharedFolder.Should().Be("ScreenshotsB");
        result[1].SettingsDeployLocation.Should().Be("DeployB");
        result[1].TestUserEmail.Should().Be("userB@test.com");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAgentSettingsDb_ReturnsFirstAgentSettingsModelOrNull()
    {
        // Act
        var result = AgentSettingsSharedSteps.GetAgentSettingsDb();

        // Assert
        // The result may be null if no DB records exist, but if not, validate type
        result?.Should().BeOfType<AgentSettingsModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllAgentSettingsDb_ReturnsListOfAgentSettingsModel()
    {
        // Act
        var result = AgentSettingsSharedSteps.GetAllAgentSettingsDb();

        // Assert
        result.Should().NotBeNull("Result should not be null");
        result?.Should().BeOfType<List<AgentSettingsModel>>();
        result?[0].Should().BeOfType<AgentSettingsModel>();
    }
}