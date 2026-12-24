using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for Test Data Requirements operations in version 1,
/// including deserialization from service responses and database queries.
/// </summary>
public static class TestDataRequirementsSharedSteps
{
    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a <see cref="TestDataRequirementsModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized test data requirement data.</param>
    /// <returns>
    /// A <see cref="TestDataRequirementsModel"/> object representing the deserialized test data requirement.
    /// </returns>
    public static TestDataRequirementsModel GetTestDataRequirementFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<TestDataRequirementsModel>(response.DataSerialized);
    }

    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a list of <see cref="TestDataRequirementsModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized test data requirement data.</param>
    /// <returns>
    /// A list of <see cref="TestDataRequirementsModel"/> objects representing the deserialized test data requirements.
    /// </returns>
    public static List<TestDataRequirementsModel> GetAllTestDataRequirementFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<TestDataRequirementsModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a <see cref="TestDataRequirementsSnapshot"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized test data requirements snapshot data.</param>
    /// <returns>
    /// A <see cref="TestDataRequirementsSnapshot"/> object representing the deserialized snapshot.
    /// </returns>
    public static TestDataRequirementsSnapshot GetTestDataRequirementsSnapshotFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<TestDataRequirementsSnapshot>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves the first Test Data Requirement record from the database, or <c>null</c> if no records exist.
    /// </summary>
    /// <returns>
    /// A <see cref="TestDataRequirementsModel"/> object from the database, or <c>null</c> if no records exist.
    /// </returns>
    public static TestDataRequirementsModel GetTestDataRequirementDb()
    {
        var result = TestDataRequirementsQueries.GetTestDataRequirement();
        return result.Rows.Select(row => new TestDataRequirementsModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            QueryText = row.Field<string>("QueryText"),
            DbUser = row.Field<string>("DbUser"),
            Server = row.Field<string>("Server"),
            DbName = row.Field<string>("DbName"),
            CreatedDate = new DateTime(row.Field<DateTime>("CreatedDate").Ticks, DateTimeKind.Local),
            UpdatedDate = new DateTime(row.Field<DateTime>("UpdatedDate").Ticks, DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived")
        }).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all non-archived Test Data Requirement records from the database,
    /// excluding entries from filtered repository names.
    /// </summary>
    /// <returns>
    /// A list of <see cref="TestDataRequirementsModel"/> objects that are not archived and do not belong to filtered repositories.
    /// </returns>
    public static List<TestDataRequirementsModel> GetAllFilteredTestDataRequirementDb()
    {
        var filteredRepoNames = new List<string>
        {
            "PC-Automation",
            "PC_Automation",
            "BC-PipelinePOC",
            "UPMC.QA.Automation.DataAccess",
            "UPMC.QA.Automation.Utilities"
        };
        var result = TestDataRequirementsQueries.GetTestDataRequirement();

        return result
            .Rows
            .Select(row => new TestDataRequirementsModel
            {
                Key = row.Field<int>("Id"),
                RepositoryName = row.Field<string>("RepositoryName"),
                Environment = row.Field<string>("Environment"),
                QueryText = row.Field<string>("QueryText"),
                DbUser = row.Field<string>("DbUser"),
                Server = row.Field<string>("Server"),
                DbName = row.Field<string>("DbName"),
                CreatedDate = new DateTime(row.Field<DateTime>("CreatedDate").Ticks, DateTimeKind.Local),
                UpdatedDate = new DateTime(row.Field<DateTime>("UpdatedDate").Ticks, DateTimeKind.Local),
                IsArchived = row.Field<bool>("IsArchived")
            })
            .Where(o => !filteredRepoNames.Contains(o.RepositoryName, StringComparer.InvariantCultureIgnoreCase))
            .Where(o => !o.IsArchived)
            .ToList();
    }

    /// <summary>
    /// Retrieves Test Data Requirement records from the database filtered by repository name.
    /// </summary>
    /// <param name="repositoryName">The repository name to filter by.</param>
    /// <returns>
    /// A list of <see cref="TestDataRequirementsModel"/> objects matching the specified repository name.
    /// </returns>
    public static List<TestDataRequirementsModel> GetFilteredTestDataRequirementDbByRepoName(string repositoryName)
    {
        return (GetAllFilteredTestDataRequirementDb()).Where(x => x.RepositoryName.Equals(repositoryName, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Retrieves a snapshot of Test Data Requirement records from the database,
    /// including counts, top repositories, and lists of newest and oldest requirements.
    /// </summary>
    /// <returns>
    /// A <see cref="TestDataRequirementsSnapshot"/> object containing aggregated snapshot data, including counts, repositories, and newest/oldest requirements.
    /// </returns>
    public static TestDataRequirementsSnapshot GetTestDataRequirementsSnapshotDb()
    {
        var result = TestDataRequirementsQueries.GetTestDataRequirement();
        var allFiltered = result.Rows.Select(row => new TestDataRequirementsModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            QueryText = row.Field<string>("QueryText"),
            DbUser = row.Field<string>("DbUser"),
            Server = row.Field<string>("Server"),
            DbName = row.Field<string>("DbName"),
            CreatedDate = new DateTime(row.Field<DateTime>("CreatedDate").Ticks, DateTimeKind.Local),
            UpdatedDate = new DateTime(row.Field<DateTime>("UpdatedDate").Ticks, DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived")
        }).Where(o => o.IsArchived == false).ToList();

        var count = allFiltered.Count;
        var last30DaysCount = allFiltered.Count(x => x.UpdatedDate >= DateTime.Now.AddDays(-30));
        var topFiveRepos = allFiltered
            .GroupBy(x => x.RepositoryName)
            .Select(g => new TestDataRequirementsRepository
            {
                RepositoryName = g.Key,
                Count = g.Select(l => l.Key).Distinct().Count()
            })
            .OrderByDescending(o => o.Count).Where(x => x.RepositoryName != "QA-Tools").Take(5);

        //Newest 5
        var newestFive = allFiltered.Where(x => x.RepositoryName != "QA-Tools").OrderByDescending(x => x.UpdatedDate).Take(5);

        //Oldest 5
        var oldestFive = allFiltered.Where(x => x.RepositoryName != "QA-Tools").OrderBy(x => x.UpdatedDate).Take(5);

        return new TestDataRequirementsSnapshot
        {
            Count = count,
            Count30Days = last30DaysCount,
            Repositories = topFiveRepos,
            Newest = newestFive,
            Oldest = oldestFive
        };
    }
}