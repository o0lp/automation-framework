using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Library;
using Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

[TestClass]
public class DataAccessTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        context.SetDev();
        _ = new ReportingSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public async Task GetDataAccess_ReturnsReportingResponse()
    {
        var response = await DataAccessLibrary.GetDataAccess(false);

        response.Should().NotBeNull();
        response.Should().BeOfType<ReportingResponse>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllDataAccessValuesFromGet_DeserializesCorrectly()
    {
        var models = new List<DataAccessModel>
        {
            new() { Key = 1, Resource = "ResourceA", Value = "ValueA" },
            new() { Key = 2, Resource = "ResourceB", Value = "ValueB" }
        };
        var serialized = JsonConvert.SerializeObject(models);
        var response = new ReportingResponse { DataSerialized = serialized };
        var result = DataAccessSharedSteps.GetAllDataAccessValuesFromGet(response);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.First().Key.Should().Be(1);
        result.First().Resource.Should().Be("ResourceA");
        result.First().Value.Should().Be("ValueA");
        result.Last().Key.Should().Be(2);
        result.Last().Resource.Should().Be("ResourceB");
        result.Last().Value.Should().Be("ValueB");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetDataAccessDb_ReturnsFirstDataAccessModelOrNull()
    {
        var result = DataAccessSharedSteps.GetDataAccessDb();

        result?.Should().BeOfType<DataAccessModel>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Reporting)]
    public void GetAllDataAccessDb_ReturnsListOfDataAccessModel()
    {
        var result = DataAccessSharedSteps.GetAllDataAccessDb();

        result.Should().NotBeNull();
        result.Should().BeOfType<List<DataAccessModel>>();
        result?.First().Should().BeOfType<DataAccessModel>();
    }
}