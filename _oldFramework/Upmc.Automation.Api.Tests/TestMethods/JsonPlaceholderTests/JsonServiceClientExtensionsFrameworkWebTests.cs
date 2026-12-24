#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace Upmc.Automation.Api.Tests.TestMethods.JsonPlaceholderTests;

[TestClass]
[TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.JsonServiceClient, TestTrait.Api, TestTrait.PR)]
[DoNotParallelize]
public sealed class JsonServiceClientExtensionsTests : ApiBaseTest
{
    [TestMethod, Description("Can submit a GET request to verify if a Uri/Url is valid")]
    public async Task CheckLinkUri()
    {
        var source = FrameworkTestingSettings.SELENIUM_DEV_URL;
        var actual = await new Uri(source).CheckLinkUri();

        Verify(actual).IsTrue($"the url \"{source}\" should be valid");
    }

    [TestMethod, Description("Can initialize an HttpClient")]
    public async Task InitHttpClient()
    {
        var uri = new Uri(FrameworkTestingSettings.JSON_PLACEHOLDER_URL);
        using var request = new HttpRequestMessage(HttpMethod.Head, uri);
        using var response = await uri.InitHttpClient().SendAsync(request, TestContext.CancellationToken);

        Verify(response.IsSuccessStatusCode).IsTrue($"The url \"{uri}\" returned a {(int)response.StatusCode} {response.StatusCode}");
    }

    [TestMethod, Description("Can initialize an HttpClient")]
    public async Task InitHttpClientWithoutUrl()
    {
        var uri = new Uri(FrameworkTestingSettings.JSON_PLACEHOLDER_URL);
        using var request = new HttpRequestMessage(HttpMethod.Head, uri);
        using var response = await JsonServiceClientExtensions.InitHttpClient().SendAsync(request, TestContext.CancellationToken);

        Verify(response.IsSuccessStatusCode).IsTrue($"The url \"{uri}\" returned a {(int)response.StatusCode} {response.StatusCode}");
    }

    [TestMethod, Description("Can initialize a JsonApiClient")]
    public async Task InitJsonApiClient()
    {
        using var client = new Uri(FrameworkTestingSettings.JSON_PLACEHOLDER_URL).InitJsonApiClient();
        var posts = await client.SendAsync<List<PlaceholderPostResponse>>(new GetPostsRequest(), TestContext.CancellationToken);

        Verify(posts.Count > 0).IsTrue("Verify posts count is greater than 0");
    }

    [TestMethod, Description("Can initialize a JsonApiClient")]
    public async Task InitJsonServiceClient()
    {
        using var client = new Uri(FrameworkTestingSettings.JSON_PLACEHOLDER_URL).InitJsonServiceClient();
        var posts = await client.PostAsync(new GetPostsRequest(), TestContext.CancellationToken);

        Verify(posts.Count > 0).IsTrue("Verify posts count is greater than 0");
    }

    [TestMethod, Description("Can initialize a JsonApiClient")]
    public async Task InitJsonServiceClientFromUrl()
    {
        var body = RandomPhrases.GenerateLoremPhrase();
        var title = GeneralExtensions.GetNewGuidAsString();
        var userId = Randomization.GetRandomInt(1000, 9999);
        var request = new CreateNewPostRequest
        {
            Title = title,
            Body = body,
            UserId = userId
        };
        using var client = new Uri(FrameworkTestingSettings.JSON_PLACEHOLDER_URL).InitJsonServiceClient();
        var post = await client.PostAsync(request, TestContext.CancellationToken);

        Verify(post.Id >= 0).IsTrue("Verify ID");
        Verify(post.Body).Contains(body, "Verify body");
        Verify(post.Title).Equals(title, "Verify title");
        Verify(post.UserId).Equals(userId, "Verify user ID");
    }
}