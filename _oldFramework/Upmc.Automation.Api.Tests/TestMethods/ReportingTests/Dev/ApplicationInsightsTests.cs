using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.ApplicationInsights.V1.Library;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class ApplicationInsightsTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task RunApplicationInsights_ReturnsExpectedReportingResponse()
    {
        // Arrange
        const string correlationId = "test-correlation-id";
        const string application = "test-app";

        // Act
        var result = await ApplicationInsightsLibrary.RunApplicationInsights(correlationId, application, false);

        // Assert
        result.Should().NotBeNull("Result should not be null");
        result.Should().BeOfType<ReportingResponse>("Result should be of type ReportingResponse");
    }
}