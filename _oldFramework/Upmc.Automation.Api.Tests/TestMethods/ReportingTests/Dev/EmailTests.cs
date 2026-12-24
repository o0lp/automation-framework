using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.Email.V1.Library;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class EmailTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetSendSnapShotEmail_ReturnsReportingResponse()
    {
        var response = await EmailLibrary.GetSendSnapShotEmail(false, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetSendCommittedWorkItemsEmail_ReturnsReportingResponse()
    {
        var response = await EmailLibrary.GetSendCommittedWorkItemsEmail(false, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }
}