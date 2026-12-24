using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ServiceTests;

[TestClass]
public class ParamTests : ApiBaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Get, TestTrait.Params, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public async Task GetComments_WithValidQueryParams_Returns200AndCorrectUrl()
    {
        Logging.Info("Verifies that a GET request with valid query parameters returns 200 OK and the correct response URL.");

        var queryParams = new Dictionary<string, string>
        {
            { "postId", "1" }
        };
        var serviceRequest = new ServiceRequest
        {
            Route = "/comments",
            QueryParams = queryParams,
            Method = Method.Get,
            BaseUrl = "https://jsonplaceholder.typicode.com"
        };
        var response = await serviceRequest.Execute<dynamic>();

        Verify(response.FinalUrl).Equals(
            "https://jsonplaceholder.typicode.com/comments?postId=1",
            "Verifies that the response URL matches the expected URL with query parameters applied."
        );
        Verify(response.HttpStatusCode).Equals(
            HttpStatusCode.OK,
            "Verifies that the HTTP status code returned is 200 OK for a valid posts query."
        );
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Get, TestTrait.Params, TestTrait.JsonPlaceholder, TestTrait.PR, TestTrait.Unit)]
    public async Task GetComments_WithValidQueryParams_ExpectNotFound_ShouldFail()
    {
        Logging.Info("Verifies that a GET request with valid query parameters returns 404 Not Found when expected to fail.");

        var queryParams = new Dictionary<string, string>
        {
            { "postId", "1" }
        };
        var serviceRequest = new ServiceRequest
        {
            Route = "/invalid",
            QueryParams = queryParams,
            Method = Method.Get,
            BaseUrl = "https://jsonplaceholder.typicode.com"
        };
        var response = await serviceRequest.Execute<dynamic>();

        Verify(response.HttpStatusCode).Equals(
            HttpStatusCode.NotFound,
            "Verifies that the HTTP status code returned is 404 Not Found for a posts query that should fail."
        );
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Get, TestTrait.JsonPlaceholder, TestTrait.Params, TestTrait.PR, TestTrait.Unit)]
    public async Task GetComments_WithQueryAndRequestParameters_Returns500AndAllParamsPresent()
    {
        Logging.Info("Verifies that a GET request with query and request parameters returns 200 OK and all parameters are present in the request and response URL.");

        var queryParams = new Dictionary<string, string>
        {
            { "postId", "1" }
        };
        var serviceRequest = new ServiceRequest
        {
            Route = "/comments",
            QueryParams = queryParams,
            Method = Method.Get,
            BaseUrl = "https://jsonplaceholder.typicode.com",
            RequestParameters =
            [
                new Parameter
                {
                    Name = "FakeName",
                    Value = "FakeValue",
                    ParameterType = ParameterType.QueryString
                },
                new Parameter
                {
                    Name = "FakeNameBody",
                    Value = "FakeValueBody",
                    ParameterType = ParameterType.RequestBody
                }
            ]
        };
        var response = await serviceRequest.Execute<dynamic>();

        Verify(response.FinalUrl).Equals(
            "https://jsonplaceholder.typicode.com/comments?postId=1&FakeName=FakeValue",
            "Verifies that the response URL includes all expected query parameters."
        );
        Verify(response.HttpStatusCode).Equals(
            HttpStatusCode.InternalServerError,
            "Verifies that the HTTP status code returned is 500 Internal Server Error when all parameters are present."
        );
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Get, TestTrait.JsonPlaceholder, TestTrait.Params, TestTrait.PR, TestTrait.Unit)]
    public async Task GetComments_AddParams_Returns500AndAllParamsPresent()
    {
        Logging.Info("Verifies that a GET request with query and request parameters returns 200 OK and all parameters are present in the request and response URL.");

        var queryParams = new Dictionary<string, string>
        {
            { "postId", "1" }
        };
        var serviceRequest = new ServiceRequest
        {
            Route = "/comments",
            QueryParams = queryParams,
            Method = Method.Get,
            BaseUrl = "https://jsonplaceholder.typicode.com",
        };

        serviceRequest.AddParameters([
            new Parameter
            {
                Name = "FakeName",
                Value = "FakeValue",
                ParameterType = ParameterType.QueryString
            },
            new Parameter
            {
                Name = "FakeNameBody",
                Value = "FakeValueBody",
                ParameterType = ParameterType.RequestBody
            }
        ]);

        var response = await serviceRequest.Execute<dynamic>();

        Verify(response.FinalUrl).Equals(
            "https://jsonplaceholder.typicode.com/comments?postId=1&FakeName=FakeValue",
            "Verifies that the response URL includes all expected query parameters."
        );
        Verify(response.HttpStatusCode).Equals(
            HttpStatusCode.InternalServerError,
            "Verifies that the HTTP status code returned is 500 Internal Server Error when all parameters are present."
        );
    }
}