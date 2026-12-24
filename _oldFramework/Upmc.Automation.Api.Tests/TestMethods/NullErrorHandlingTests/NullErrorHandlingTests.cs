#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MsAssert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.NullErrorHandlingTests;

[TestClass]
public class NullErrorHandlingTests : ApiBaseTest
{
    [TestInitialize]
    public void TestInitialize()
    {
        // Intentionally initializing all settings with an empty dictionary to simulate a null/missing
        // runsettings configuration. This class exists solely to verify that the framework produces
        // clear, descriptive error messages when expected settings are absent, rather than surfacing
        // a generic NullReferenceException or an unrelated runtime crash.
        var empty = new Dictionary<string, object?>();

        // Each call below mimics what [AssemblyInitialize] does in a real consumer project,
        // but with no values populated — ensuring every downstream settings property defaults to null.
        DomainSettings.SetDomainSettings(empty);
        ApiSettings.SetSharedSettings(empty, settings: ApiSettingsToApply.All);
        FrameworkTestingSettings.SetFrameworkTestingSettings(empty);
    }

    [TestCleanup]
    public void TestCleanupSettings()
    {
        DomainSettings.SetDomainSettings(TestContext.Properties);
        ApiSettings.SetSharedSettings(TestContext.Properties, settings: ApiSettingsToApply.All);
        FrameworkTestingSettings.SetFrameworkTestingSettings(TestContext.Properties);
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Null, TestTrait.PR, TestTrait.Unit, TestTrait.Error)]
    public async Task ExecuteRequest_WithNullBaseUrl_ThrowsTestException()
    {
        var postsExpected = new Posts
        {
            userId = 1,
            id = 101,
            title = "Test Title",
            body = "Test Body"
        };
        var request = new ServiceRequest
        {
            Route = "/posts",
            DataObject = postsExpected,
            Method = Method.Post,
            BaseUrl = string.Empty
        };

        // MsAssert alias is used to call ThrowsExactlyAsync because global using AwesomeAssertions
        // shadows the unqualified Assert type in this project.
        var exception = await MsAssert.ThrowsExactlyAsync<TestException>(async () => await request.Execute<Posts>());

        Verify(exception.Message).Contains("ServiceRequest.AbsoluteUrl and BaseUrl are null or empty.", "Verify expected error for when runsettings is null");
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR, TestTrait.Null, TestTrait.Error)]
    public async Task GetAccessTokenROPC_WithNullOAuthSettings_ThrowsTestException()
    {
        // With null runsettings, GetAccessTokenROPC should throw a TestException describing
        // which OAuth query parameters are null and which runsettings need to be set.
        var exception = await MsAssert.ThrowsExactlyAsync<TestException>(async () =>
            await OAuthToken.GetAccessTokenB2C());

        Verify(exception.Message).Contains("The following OAuth query parameter(s) have null values:", "Verify null OAuth params are reported");
        Verify(exception.Message).Contains("Please double-check your .runsettings file and ensure the following parameters are properly set:", "Verify runsettings guidance is included");
    }
}