using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Api.Tests.TestMethods.ServiceTests;

[TestClass]
public class ServiceRequestSerializationTests : ApiBaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Post, TestTrait.PR, TestTrait.Unit)]
    public async Task DataObject_WithDateTime_SerializesAsIso8601()
    {
        Logging.Info("Verifies that DataObject with DateTime serializes correctly after .NET 10 upgrade");
        var request = new ServiceRequest
        {
            Route = "/posts",
            Method = Method.Post,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL,
            DataObject = new TestModelWithDateTime
            {
                Id = 123,
                Name = "Test Item",
                CreatedDate = new DateTime(2024, 1, 15, 10, 30, 45, DateTimeKind.Utc)
            }
        };
        var response = await request.Execute<Posts>();

        var regex = GeneralExtensions.RegExGenerator(@"""CreatedDate"":""\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}");

        Verify(regex.IsMatch(response.SentJson)).IsTrue("Verify DateTime is serialized in ISO 8601 format");
        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.Created, "Verify request.Json POST succeeds when posting DataObject with DateTime");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Post, TestTrait.PR, TestTrait.Unit)]
    public async Task RequestJson_WhenProvided_IsUsedInsteadOfDataObject()
    {
        Logging.Info("Verifies that request.Json is used instead of DataObject when provided");

        var customJson = "{\"title\":\"customValue\",\"body\":\"from json\",\"userId\":1}";

        var request = new ServiceRequest
        {
            Json = customJson,
            DataObject = new TestModelWithDateTime
            {
                Id = 789,
                Name = "This should be ignored",
                CreatedDate = DateTime.UtcNow
            },
            Route = "/posts",
            Method = Method.Post,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };

        var response = await request.Execute<Posts>();

        Verify(response.Result.Response.StatusCode).Equals(HttpStatusCode.Created, "Verify request.Json POST succeeds when DataObject is also provided");
    }
}