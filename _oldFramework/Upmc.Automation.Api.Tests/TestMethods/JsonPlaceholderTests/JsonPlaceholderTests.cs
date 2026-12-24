using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.JsonPlaceholderTests;

[TestClass]
public sealed class JsonPlaceholderTests : ApiBaseTest
{
    [TestMethod, Description("Can submit a GET request")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Get_Request()
    {
        var id = Randomization.GetRandomInt(2, 10);
        var result = ApiBaseUri
            .GetPlaceholderPost(id)
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult();

        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");

        var actual = result.Data!;

        Verify(actual.Id).Equals(id, "Verify ID");
    }

    [TestMethod, Description("Can submit a GET request to list all resources")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Get_Request_To_List_All_Resources()
    {
        var id = Randomization.GetRandomInt(2, 10);
        var expected = ApiBaseUri
            .GetPlaceholderPost(id)
            .GetAwaiter()
            .GetResult()
            .Data!;
        var result = ApiBaseUri
            .GetPlaceholderPosts()
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult();

        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");

        var actual = result.Data!.ToList();

        Verify(actual).Equals(expected, "Verify list contains expected item");
    }

    [TestMethod, Description("Can submit a PATCH request to update an existing resource")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Patch_Request_To_Update_An_Existing_Resource()
    {
        var body = RandomPhrases.GenerateLoremPhrase();
        var expected = DefaultUri
            .GetPlaceholderPosts()
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult()
            .Data!
            .PickRandom();
        var patchDoc = new JsonPatchDocument<PlaceholderPostWritable>().Add(p => p.Body, body);
        var request = new PatchPostRequest
        {
            Id = expected.Id
        };
        var result = ApiBaseUri
            .PatchPlaceholderPost(patchDoc, request)
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult();

        // ** response is faked as the resource was not really be updated on the server
        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");
    }

    [TestMethod, Description("Can submit a POST request to create a new resource")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Post_Request_To_Create_A_New_Resource()
    {
        var body = RandomPhrases.GenerateLoremPhrase();
        var title = GeneralExtensions.GetNewGuidAsString();
        var userId = Randomization.GetRandomInt(1000, 9999);
        var result = ApiBaseUri
            .AddPlaceholderPost(userId, title, body)
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult();

        Verify(result.Response.StatusCode).Equals(HttpStatusCode.Created, "Verify status code");

        var actual = result.Data!;

        Verify(actual.Id >= 0).IsTrue("Verify ID");
        Verify(actual.Body).Equals(body, "Verify body");
        Verify(actual.Title).Equals(title, "Verify title");
        Verify(actual.UserId).Equals(userId, "Verify user ID");
    }

    [TestMethod, Description("Can submit a POST request to update an existing resource")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Put_Request_To_Update_An_Existing_Resource()
    {
        var expected = DefaultUri
            .GetPlaceholderPosts()
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult()
            .Data!
            .PickRandom();
        var id = expected.Id;
        var title = expected.Title;
        var body = RandomPhrases.GenerateLoremPhrase();
        var userId = expected.UserId;
        var result = ApiBaseUri.UpdatePlaceholderPost(id, userId, title, body).GetAwaiter().GetResult();

        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");

        var actual = result.Data!;

        Verify(actual.Id).Equals(id, "Verify ID");
        Verify(actual.Body).Equals(body, "Verify body");
        Verify(actual.Title).Equals(title, "Verify title");
        Verify(actual.UserId).Equals(userId, "Verify user ID");
    }

    [TestMethod, Description("Can submit a request to DELETE an existing resource")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Request_To_Delete_An_Existing_Resource()
    {
        var id = DefaultUri.GetPlaceholderPosts()
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult()
            .Data!
            .PickRandom()
            .Id;
        var result = ApiBaseUri.DeletePlaceholderPost(id).GetAwaiter().GetResult();

        // ** response is faked as the resource was not really be updated on the server
        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");
    }

    [TestMethod, Description("Can submit a request to DELETE an existing resource")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Request_To_Filter_List_Of_Resources()
    {
        var expected = DefaultUri
            .GetPlaceholderPosts()
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult()
            .Data!
            .PickRandom()
            .UserId;
        var result = DefaultUri.FilterPlaceholderPosts(expected).GetAwaiter().GetResult();

        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");

        var actual = result.Data!;

        Verify(actual.Count > 0).IsTrue("Verify expected value");
    }

    [TestMethod, Description("Can submit a request to DELETE an existing resource")]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public void Submit_Request_To_List_Nested_Resources()
    {
        var expected = DefaultUri.GetPlaceholderPosts()
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult()
            .Data!
            .PickRandom()
            .Id;
        var result = ApiBaseUri.GetComments(expected).GetAwaiter().GetResult();

        Verify(result.Response.StatusCode).Equals(HttpStatusCode.OK, "Verify status code");

        var actual = result.Data!;

        Verify(actual.Count > 0).IsTrue("Verify expected value");
    }
}
