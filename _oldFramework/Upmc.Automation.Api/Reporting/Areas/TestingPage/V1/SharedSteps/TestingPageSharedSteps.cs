using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.SharedSteps;

/// <summary>
/// Provides shared steps for TestingPage operations in version 1.
/// </summary>
public static class TestingPageSharedSteps
{
    /// <summary>
    /// Deserializes a ServiceResponse to a <see cref="TestingPageModel"/> object.
    /// </summary>
    /// <param name="response">The service response containing serialized TestingPage data.</param>
    /// <returns>A <see cref="TestingPageModel"/> object.</returns>
    public static TestingPageModel GetTestingPageFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<TestingPageModel>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes a ServiceResponse to a list of <see cref="TestingPageModel"/> objects.
    /// </summary>
    /// <param name="response">The service response containing serialized TestingPage data.</param>
    /// <returns>A list of <see cref="TestingPageModel"/> objects.</returns>
    public static List<TestingPageModel> GetAllTestingPageFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<TestingPageModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Gets all <see cref="TestingPageModel"/> objects from the database.
    /// </summary>
    /// <returns>A list of <see cref="TestingPageModel"/> objects from the database.</returns>
    public static List<TestingPageModel> GetTestingPageDb()
    {
        var result = TestingPageQueries.GetTestingPage();
        return result.Rows.Select(row => new TestingPageModel
        {
            Key = row.Field<int>("Id"),
            Text = row.Field<string>("Text"),
            Date = DateTime.SpecifyKind(row.Field<DateTime>("Date"), DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived")
        }).ToList();
    }

    /// <summary>
    /// Gets all unarchived <see cref="TestingPageModel"/> objects from the database.
    /// </summary>
    /// <returns>A list of unarchived <see cref="TestingPageModel"/> objects.</returns>
    public static List<TestingPageModel> GetUnarchivedTestingPageDb()
    {
        return (GetTestingPageDb()).Where(x => x.IsArchived == false).ToList();
    }

    /// <summary>
    /// Gets the first <see cref="TestingPageModel"/> object from the database.
    /// </summary>
    /// <returns>The first <see cref="TestingPageModel"/> object, or null if none exist.</returns>
    public static TestingPageModel GetFirstTestingPageDb()
    {
        return (GetTestingPageDb()).FirstOrDefault();
    }
}