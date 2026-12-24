using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.AuthorizationTests.APIM;

[TestClass]
public class ApimUnitTests : ApiBaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Authorization, TestTrait.Api, TestTrait.PR)]
    [TestCategory("APIM")]
    [DataRow(ApimStrategy.None, DisplayName = "Direct (Service Fabric)")]
    [DataRow(ApimStrategy.ContactCenterDashboard, DisplayName = "APIM (Contact Center Dashboard)")]
    public async Task APIM_Direct_ApimStrategy(ApimStrategy apimStrategy)
    {
        //This test will run twice. Once for direct service fabric and once for APIM.
        //It will verify that the ping endpoint is reachable and returns a 200 OK status code.

        //This is all inline just to demonstrate the APIM strategy.
        //In a real test, you would split this out into their own methods.
        var request = new ServiceRequest
        {
            Route = "/api/public/ping",
            Method = Method.Get,
            BaseUrl = apimStrategy is ApimStrategy.None
                ? FrameworkTestingSettings.APP_NOTIFICATIONS_API_URL_SF
                : FrameworkTestingSettings.APP_NOTIFICATIONS_API_URL_APIM
        };

        // This would occur in your consumer repos service extension methods
        // Do not do this within the test methods themselves. This is just to demonstrate the APIM strategy.
        if (apimStrategy is not ApimStrategy.None)
        {
            var (apiKey, subKey) = apimStrategy switch
            {
                ApimStrategy.ContactCenterDashboard => (FrameworkTestingSettings.PRODUCT_CONTACT_CENTER_DASHBOARD_API_KEY, FrameworkTestingSettings.PRODUCT_CONTACT_CENTER_DASHBOARD_OCP_APIM_SUBSCRIPTION_KEY),
                _ => throw new InvalidOperationException($"Unknown APIM strategy: {apimStrategy}")
            };

            request.Headers.Add("api-key", apiKey);
            request.Headers.Add("Ocp-Apim-Subscription-Key", subKey);
        }

        var response = await request.Execute<string>();
        Verify(response.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify Ping Checks");
    }
}

/// <summary>
/// This is only used for this file and is not a general purpose enum.
/// It is used to determine which APIM strategy to use for a given test.
/// </summary>
public enum ApimStrategy
{
    /// <summary>
    /// Use for requests that bypass APIM and target the service directly.
    /// </summary>
    None,

    /// <summary>
    /// <c>api-key</c> and <c>Ocp-Apim-Subscription-Key</c> headers.
    /// </summary>
    ContactCenterDashboard
}