using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.SharedSteps;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests;

[TestClass]
public class ReportingUnitTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetTestDataRequirements()
    {
        var response = await TestDataRequirementsLibrary.GetTestDataRequirements("", false);

        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Expected HTTP 200 OK for GetTestDataRequirements API call.");

        var testDataRequirements = TestDataRequirementsSharedSteps.GetAllTestDataRequirementFromGet(response);

        Verify(testDataRequirements[0].RepositoryName).IsNotNullOrEmpty("RepositoryName should not be null or empty in first TestDataRequirement result.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetServiceDocumentations()
    {
        var response = await ServiceDocumentationLibrary.GetServiceDocumentations("", false);

        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Expected HTTP 200 OK for GetServiceDocumentations API call.");

        var serviceDocumentationFromGet = ServiceDocumentationSharedSteps.GetAllServiceDocumentationFromGet(response);

        Verify(serviceDocumentationFromGet[0].RepositoryName).IsNotNullOrEmpty("RepositoryName should not be null or empty in first ServiceDocumentation result.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetNsbPretestDocumentations()
    {
        var response = await NsbPretestDocumentationLibrary.GetNsbPretestDocumentations("", false);

        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Expected HTTP 200 OK for GetNsbPretestDocumentations API call.");

        var allNsbPretestDocumentationFromGet = NsbPretestDocumentationSharedSteps.GetAllNsbPretestDocumentationFromGet(response);

        Verify(allNsbPretestDocumentationFromGet[0].RepositoryName).IsNotNullOrEmpty("RepositoryName should not be null or empty in first NsbPretestDocumentation result.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUiPerformances()
    {
        var response = await UiPerformanceLibrary.GetUiPerformances("", false);

        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Expected HTTP 200 OK for GetUiPerformances API call.");

        var allUiPerformanceFromGet = UiPerformanceSharedSteps.GetAllUiPerformanceFromGet(response);

        Verify(allUiPerformanceFromGet[0].RepositoryName).IsNotNullOrEmpty("RepositoryName should not be null or empty in first UiPerformance result.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUiPerformances_SuppressLogging()
    {
        var response = await UiPerformanceLibrary.GetUiPerformances("");

        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Expected HTTP 200 OK for GetUiPerformances (SuppressLogging) API call.");

        var allUiPerformanceFromGet = UiPerformanceSharedSteps.GetAllUiPerformanceFromGet(response);

        Verify(allUiPerformanceFromGet[0].RepositoryName).IsNotNullOrEmpty("RepositoryName should not be null or empty in first UiPerformance result (SuppressLogging).");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetLaunchDarklyDocumentations()
    {
        var response = await LaunchDarklyDocumentationLibrary.GetLaunchDarklyDocumentationsTest(false);

        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Expected HTTP 200 OK for GetLaunchDarklyDocumentations API call.");

        var allLaunchDarklyDocumentationFromGet = LaunchDarklyDocumentationSharedSteps.GetAllLaunchDarklyDocumentationFromGet(response);

        Verify(allLaunchDarklyDocumentationFromGet[0].RepositoryName).IsNotNullOrEmpty("RepositoryName should not be null or empty in first LaunchDarklyDocumentation result.");
    }
}