using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ServiceTests;

[TestClass]
public class StatusMethodTests : ApiBaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.Post, TestTrait.PR, TestTrait.Unit)]
    public async Task PostPosts_WithJsonStringData_ReturnsCreatedAndMatchesModel()
    {
        Logging.Info("Verifies that posting a post with a JSON string data object returns 201 Created and matches the expected model.");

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
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var response = await request.Execute<Posts>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.Created, "Verifies that the HTTP status code is 201 Created when posting a post with a JSON string data object.");
        Verify(response.Result.Data).Equals(postsExpected, "Verifies that the returned post model matches the expected model after creation.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.Post, TestTrait.PR, TestTrait.Unit)]
    public async Task PostPosts_WithObjectData_ReturnsCreatedAndMatchesModel()
    {
        Logging.Info("Verifies that posting a post with an object data object returns 201 Created and matches the expected model.");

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
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var response = await request.Execute<Posts>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.Created, "Verifies that the HTTP status code is 201 Created when posting a post with an object data object.");
        Verify(response.Result.Data).Equals(postsExpected, "Verifies that the returned post model matches the expected model after creation.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.Post, TestTrait.PR, TestTrait.Unit)]
    public async Task PostPosts_WithInvalidEndpoint_ReturnsNotFoundAndNull()
    {
        Logging.Info("Verifies that posting a post with an object data object returns 201 Created and matches the expected model.");

        var postsExpected = new Posts
        {
            userId = 1,
            id = 1,
            title = "Test Title",
            body = "Test Body"
        };
        var request = new ServiceRequest
        {
            Route = "/invalid",
            DataObject = postsExpected,
            Method = Method.Post,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var response = await request.Execute<Posts>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.NotFound, "Verifies that the HTTP status code is 404 Not Found.");
        Verify(response.Result.Data).IsNull("Verifies that the returned post model is Null");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.Get, TestTrait.PR, TestTrait.Unit)]
    public async Task Html_WithInvalidEndpoint_ReturnsHtmlResponse()
    {
        Logging.Info("Verifies that requesting endpoint returns an HTML response.");

        var request = new ServiceRequest
        {
            Route = "",
            Method = Method.Get,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var response = await request.Execute<dynamic>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verifies that the HTTP status code is 200 OK.");
        Verify(response.Result.Content).Contains("html", "Verify Html Response");
    }

    [TestMethod, Description("Verifies that putting a post with a valid endpoint returns 200 OK and matches the expected model.")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.Put, TestTrait.PR, TestTrait.Unit)]
    public async Task PutPosts_DataObject_WithValidEndpoint_ReturnsOkAndMatchesExpectedModel()
    {
        Logging.Info("Verifies that putting a post with a valid endpoint returns 200 OK and matches the expected model.");

        var postsExpected = new Posts
        {
            userId = 1,
            id = 1,
            title = "Test Title",
            body = "Test Body"
        };
        var request = new ServiceRequest
        {
            Route = "/posts/1",
            DataObject = postsExpected,
            Method = Method.Put,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var response = await request.Execute<Posts>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verifies that the HTTP status code is 200 OK.");
        Verify(response.Result.Data).Equals(postsExpected, "Verifies that the returned post model matches the expected model after creation.");
    }

    [TestMethod, Description("Verifies that putting a post with a valid endpoint returns 200 OK and matches the expected model.")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.Put, TestTrait.PR, TestTrait.Unit)]
    public async Task PutPosts_Json_WithValidEndpoint_ReturnsOkAndMatchesExpectedModel()
    {
        Logging.Info("Verifies that putting a post with a valid endpoint returns 200 OK and matches the expected model.");

        var postsExpected = new Posts
        {
            userId = 1,
            id = 1,
            title = "Test Title",
            body = "Test Body"
        };
        var request = new ServiceRequest
        {
            Route = "/posts/1",
            Json = postsExpected.GetJsonFromModel(),
            Method = Method.Put,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var response = await request.Execute<Posts>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verifies that the HTTP status code is 200 OK.");
        Verify(response.Result.Data).Equals(postsExpected, "Verifies that the returned post model matches the expected model after creation.");
    }
}