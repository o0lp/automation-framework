using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ServiceTests;

/// <summary>
/// ⚠️ LOCAL DEBUGGING ONLY ⚠️
/// This test class is intended exclusively for local, ad-hoc API debugging during development.
/// 
/// BEFORE SUBMITTING A PULL REQUEST:
///   - Remove ALL URLs, routes, base URLs, and environment-specific values
///   - Remove ALL authentication tokens, API keys, and subscription keys
///   - Remove ALL request bodies, JSON payloads, and test data
///   - Reset the test method body to an empty placeholder (see below)
///
/// DO NOT commit real credentials, tokens, or environment-specific data to source control.
/// </summary>
[TestClass]
public class AdhocServiceTests : ApiBaseTest
{
    [TestInitialize]
    public void TestInitialize()
    {
        // Skip all tests in this class when running in CI/CD pipelines
        if (DomainSettings.IS_AGENT)
        {
            Assert.Inconclusive();
        }
    }

    /// <summary>
    /// ⚠️ LOCAL DEBUGGING ONLY - DO NOT COMMIT WITH API DETAILS ⚠️
    /// 
    /// Use this method to temporarily test and debug API calls locally.
    /// Replace the placeholder comment below with your debug request, run the test,
    /// then clear it out and restore the placeholder before creating a pull request.
    ///
    /// Example usage:
    ///   var request = new ServiceRequest
    ///   {
    ///       Route    = "/api/YourRoute",
    ///       Method   = Method.Get,
    ///       BaseUrl  = "https://your-api-base-url"
    ///   };
    ///   request.Headers.Add("Authorization", "Bearer YOUR_TOKEN");
    ///   var response = await request.Execute&lt;dynamic&gt;();
    ///   Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.OK, "...");
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Adhoc)]
    public async Task Adhoc_Service_Test()
    {
        var request = new ServiceRequest
        {
            Route = "",
            Method = Method.Get,
            BaseUrl = ""
        };

        if (string.IsNullOrEmpty(request.BaseUrl) && string.IsNullOrEmpty(request.Route))
        {
            Assert.Inconclusive();
        }
        request.Headers.Add("Authorization", "Bearer YOUR_TOKEN");
        var response = await request.Execute();
        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.OK, "...");
    }
}