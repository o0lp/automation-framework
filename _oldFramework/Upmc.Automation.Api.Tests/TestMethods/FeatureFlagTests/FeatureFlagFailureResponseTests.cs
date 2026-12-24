using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Sockets;
using System.Text;
using Upmc.Automation.Api.LaunchDarkly;
using Upmc.Automation.Api.LaunchDarkly.Extensions;
using Upmc.Automation.Domain.Logging;

namespace Upmc.Automation.Api.Tests.TestMethods.FeatureFlagTests;

[TestClass]
[DoNotParallelize]
[TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Unit, TestTrait.LaunchDarkly, TestTrait.FeatureFlags)]
public sealed class FeatureFlagFailureResponseTests
{
    private const string ErrorBody = "{\"code\":\"unauthorized\",\"message\":\"Invalid key\"}";
    private const string FlagBody = "{\"key\":\"flag\",\"variations\":[{\"value\":true},{\"value\":false}],\"environments\":{\"env\":{\"on\":true,\"fallthrough\":{\"variation\":0},\"offVariation\":1,\"prerequisites\":[{\"key\":\"prereq\",\"variation\":0}]}}}";

    [TestMethod]
    [DataRow(401, true, true)]
    [DataRow(404, true, false)]
    [DataRow(500, false, true)]
    public async Task GetFeatureFlag_FailedHttpResponse_ReturnsSafeResponse(int status, bool filterEnvironment, bool useDefaultEnvironment)
    {
        await WithServer([(status, ErrorBody)], async flag =>
        {
            flag.Environment = useDefaultEnvironment ? "env" : "other";
            var response = await flag.GetFeatureFlag(filterEnvironment: filterEnvironment);

            response.Should().NotBeNull();
            response.IsSuccessStatusCode.Should().BeFalse();
            response.HttpStatusCode.Should().Be((HttpStatusCode)status);
            response.Content.Should().Be(ErrorBody);
            response.key.Should().Be("flag");
            response.temporary.Should().BeFalse();
            response.archived.Should().BeFalse();
            response.deprecated.Should().BeFalse();
            response.includeInSnippet.Should().BeFalse();
            response.environments.Should().BeEmpty();
            response.variations.Should().BeEmpty();
            response.tags.Should().BeEmpty();
            response.goalIds.Should().BeEmpty();
            TestLogs.Log.LogEntries.Should().Contain(entry => entry.Message.Contains($"HTTP Status: {status}"));
        });
    }

    [TestMethod]
    public async Task FlagHelpers_FailedHttpResponse_HonorCallerDefaults()
    {
        await WithServer([(401, ErrorBody), (401, ErrorBody), (401, ErrorBody), (401, ErrorBody)], async flag =>
        {
            (await flag.IsFlagOn()).Should().BeFalse();
            (await flag.IsFlagOn(defaultValue: true)).Should().BeTrue();
            (await flag.GetBoolValue(defaultValue: true)).Should().BeTrue();
            (await flag.GetIntValue(defaultValue: 42)).Should().Be(42);
        });
    }

    [TestMethod]
    public async Task GetBoolValue_FailedPrerequisite_DoesNotMatchVariationZero()
    {
        await WithServer([(200, FlagBody), (401, ErrorBody)], async flag =>
        {
            (await flag.GetBoolValue(defaultValue: true)).Should().BeFalse();
        });
    }

    [TestMethod]
    public async Task GetFeatureFlag_Success_ReportsActualHttpStatus()
    {
        await WithServer([(200, FlagBody)], async flag =>
        {
            var response = await flag.GetFeatureFlag();
            response.IsSuccessStatusCode.Should().BeTrue();
            response.HttpStatusCode.Should().Be(HttpStatusCode.OK);
            response.environments["env"].on.Should().BeTrue();
        });
    }

    private static async Task WithServer((int Status, string Body)[] responses, Func<FeatureFlag, Task> action)
    {
        var previousUrl = LaunchDarklySettings.LAUNCH_DARKLY_API_URL;
        var previousKey = LaunchDarklySettings.LAUNCH_DARKLY_API_KEY;
        var previousEnvironment = LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY;
        var previousLog = TestLogs.Log;
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            LaunchDarklySettings.LAUNCH_DARKLY_API_URL = $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/api/v2/";
            LaunchDarklySettings.LAUNCH_DARKLY_API_KEY = "local-test-key";
            LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY = "env";
            TestLogs.Log = new BaseLog([]);
            var server = Serve(listener, responses);
            await action(new FeatureFlag { ProjectKey = "project", FlagKey = "flag", Environment = "env" }).WaitAsync(TimeSpan.FromSeconds(15));
            await server.WaitAsync(TimeSpan.FromSeconds(15));
        } finally
        {
            listener.Stop();
            LaunchDarklySettings.LAUNCH_DARKLY_API_URL = previousUrl;
            LaunchDarklySettings.LAUNCH_DARKLY_API_KEY = previousKey;
            LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY = previousEnvironment;
            TestLogs.Log = previousLog;
        }
    }

    private static async Task Serve(TcpListener listener, (int Status, string Body)[] responses)
    {
        foreach (var response in responses)
        {
            using var client = await listener.AcceptTcpClientAsync();
            await using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
            while (!string.IsNullOrEmpty(await reader.ReadLineAsync())) { }
            var content = Encoding.UTF8.GetBytes(response.Body);
            var headers = Encoding.ASCII.GetBytes($"HTTP/1.1 {response.Status} Test\r\nContent-Type: application/json\r\nContent-Length: {content.Length}\r\nConnection: close\r\n\r\n");
            await stream.WriteAsync(headers);
            await stream.WriteAsync(content);
        }
    }
}
