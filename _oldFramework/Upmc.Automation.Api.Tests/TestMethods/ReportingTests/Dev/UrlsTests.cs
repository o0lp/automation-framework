using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.Urls.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class UrlsTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetUrls_ReturnsReportingResponse()
    {
        var response = await UrlsLibrary.GetUrls(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task DeleteUrlsByKey_ReturnsReportingResponse()
    {
        var response = await UrlsLibrary.DeleteUrlsByKey(1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task InsertUrls_ReturnsReportingResponse()
    {
        var insertModel = new UrlsInsert
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            ServiceUri = "http://service.url",
            Url = "http://test.url",
            TokenUri = "http://token.url",
            SwaggerUrl = "http://swagger.url",
            MonolithJsonLocation = "http://monolith.json",
            MonolithAdminJsonLocation = "http://monolithadmin.json"
        };
        var response = await UrlsLibrary.InsertUrls(insertModel, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task UpdateUrls_ReturnsReportingResponse()
    {
        var updateModel = new UrlsUpdate
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            ServiceUri = "http://service.url",
            Url = "http://test.url",
            TokenUri = "http://token.url",
            SwaggerUrl = "http://swagger.url",
            MonolithJsonLocation = "http://monolith.json",
            MonolithAdminJsonLocation = "http://monolithadmin.json",
            IsArchived = true
        };
        var response = await UrlsLibrary.UpdateUrls(updateModel, 1, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task SearchUrls_ReturnsReportingResponse()
    {
        var searchRequest = new UrlsSearchRequest
        {
            RepositoryName = "RepoA",
            Environment = "EnvA",
            Url = "http://test.url"
        };
        var response = await UrlsLibrary.SearchUrls(searchRequest, false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetUrlsFromGet_DeserializesCorrectly()
    {
        var models = new[]
        {
            new UrlsModel
            {
                Key = 1,
                RepositoryName = "RepoA",
                Environment = "EnvA",
                ServiceUri = "http://service.url",
                Url = "http://test.url",
                TokenUri = "http://token.url",
                SwaggerUrl = "http://swagger.url",
                MonolithJsonLocation = "http://monolith.json",
                MonolithAdminJsonLocation = "http://monolithadmin.json",
                IsArchived = false
            },
            new UrlsModel
            {
                Key = 2,
                RepositoryName = "RepoB",
                Environment = "EnvB",
                ServiceUri = "http://service2.url",
                Url = "http://test2.url",
                TokenUri = "http://token2.url",
                SwaggerUrl = "http://swagger2.url",
                MonolithJsonLocation = "http://monolith2.json",
                MonolithAdminJsonLocation = "http://monolithadmin2.json",
                IsArchived = true
            }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = UrlsSharedSteps.GetUrls(response);

        result.Should().HaveCount(2);
        result[0].Key.Should().Be(1);
        result[1].Key.Should().Be(2);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetUrlsDb_ReturnsList()
    {
        var result = UrlsSharedSteps.GetUrlsDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<UrlsModel>>();

        if (result.Count > 0)
        {
            result[0].Should().BeOfType<UrlsModel>();
        }
    }
}