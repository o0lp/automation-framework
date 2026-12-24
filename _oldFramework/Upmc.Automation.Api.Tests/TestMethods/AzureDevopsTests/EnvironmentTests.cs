using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.AzureDevopsTests;

[TestClass]
[DoNotParallelize]
public class EnvironmentTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        SetRunsettings(context);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetEnvironmentDetailsByEnvironmentName()
    {
        var expectedEnvironmentValue = new EnvironmentValue
        {
            resources =
            [
                new Resource
                {
                    tags = ["Gateway", "Primary"],
                    id = 5307,
                    name = "SWHTHPAP5059",
                    type = "virtualMachine"
                }
            ],
            id = 2828,
            name = "Gateway-Ephemeral",
            description = "Ephemeral environment for Gateway"
        };
        var actualEnvironmentValue = await EnvironmentServers.GetEnvironmentDetails("Gateway-Ephemeral");

        Verify(actualEnvironmentValue.resources).Equals(expectedEnvironmentValue.resources, "Verifies that the environment resources match the expected resources.");
        Verify(actualEnvironmentValue.id).Equals(expectedEnvironmentValue.id, "Verifies that the environment id matches the expected id.");
        Verify(actualEnvironmentValue.name).Equals(expectedEnvironmentValue.name, "Verifies that the environment name matches the expected name.");
        Verify(actualEnvironmentValue.description).Equals(expectedEnvironmentValue.description, "Verifies that the environment description matches the expected description.");
    }
}