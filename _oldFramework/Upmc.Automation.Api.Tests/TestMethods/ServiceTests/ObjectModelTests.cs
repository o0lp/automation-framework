using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ServiceTests;

[TestClass]
public class ObjectModelTests : ApiBaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Get, TestTrait.PR, TestTrait.Unit)]
    public async Task GenericResponseModel()
    {
        Logging.Info("Verifies that we can get generic response model");
        var queryParams = new Dictionary<string, string>
        {
            { "includeArchived", false.ToString() }
        };
        var serviceRequest = new ServiceRequest
        {
            Route = "/api/v1/testingPage",
            QueryParams = queryParams,
            Method = Method.Get,
            BaseUrl = "https://hp-tools.upmchp.com/AutomationService/"
        };
        var response = await serviceRequest.RunGenericResponseService(suppressLogging: false, formatting: Formatting.None);
        var model = response.DataSerialized.GetModelFromJson<List<Model>>();

        Verify(model.Count > 0).IsTrue("Verify Model Has Values");
        Verify(model.FirstOrDefault()?.Key > 0).IsTrue("Verify Model Key Has Value");
        Verify(!model.FirstOrDefault()!.Text.IsNullOrEmpty()).IsTrue("Verify Model Text Is Not Null Or Empty");
        Verify(!model.FirstOrDefault()!.Date.ToString(CultureInfo.InvariantCulture).IsNullOrEmpty()).IsTrue("Verify Model Text Is Not Null Or Empty");
        Verify(model.FirstOrDefault()!.IsArchived).IsFalse("Verify Model Is Not Archived");
        Verify(response.ErrorMessages.Count).Equals(0, "Verify there are no error messages in the response");
        Verify(response.WarningMessages.Count).Equals(0, "Verify there are no warning messages in the response");
        Verify(response.InformationMessages.Count).Equals(0, "Verify there are no information messages in the response");
        Verify(response.SuccessMessages.Count).Equals(0, "Verify there are no success messages in the response");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Get, TestTrait.PR, TestTrait.Unit)]
    public async Task GenericResponseModel_Null()
    {
        Logging.Info("Verifies that we can get generic response model");
        var queryParams = new Dictionary<string, string>
        {
            { "includeArchived", false.ToString() }
        };
        var serviceRequest = new ServiceRequest
        {
            Route = "/api/v1/NULL",
            QueryParams = queryParams,
            Method = Method.Get,
            BaseUrl = "https://hp-tools.upmchp.com/AutomationService/"
        };
        var response = await serviceRequest.RunGenericResponseService(suppressLogging: false, formatting: Formatting.None);
        var model = response.DataSerialized.GetModelFromJson<List<Model>>();

        Verify(response.Response.HttpStatusCode).Equals(HttpStatusCode.NotFound, "Verify Status Code Is Not Found");
        Verify(model).IsNull("Verify Model Is Null");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Helper, TestTrait.PR, TestTrait.Unit)]
    public void GetJsonFromModel_ValidObject_ReturnsValidJsonString()
    {
        Logging.Info("Verifies JSON serialization and validation for a model object.");
        var posts = new Posts
        {
            userId = 1,
            id = 1,
            title = "Sample Title",
            body = "Sample Body"
        };
        var json = posts.GetJsonFromModel();

        Verify(json).IsNotNullOrEmpty("Verifies that the JSON string generated from the model is not null or empty.");

        var isValidJson = json.IsValidJson();

        Verify(isValidJson).IsTrue("Verifies that the generated JSON string is valid.");

        var isJsonParsable = json.IsJsonParsable();

        Verify(isJsonParsable).IsTrue("Verifies that the generated JSON string is parsable.");

        const string badJson = "hf()--030";
        var isValidJsonFalse = badJson.IsValidJson();

        Verify(isValidJsonFalse).IsFalse("Verifies that an invalid JSON string is correctly identified as not valid.");

        var isJsonParsableFalse = badJson.IsJsonParsable();

        Verify(isJsonParsableFalse).IsFalse("Verifies that an invalid JSON string is correctly identified as not parsable.");
    }

    private class Model
    {
        public int Key { get; set; }

        public string Text { get; set; }

        public DateTime Date { get; set; }

        public bool IsArchived { get; set; }
    }
}