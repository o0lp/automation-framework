using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.SharedSteps;

/// <summary>
/// Provides shared steps for UI performance operations in version 1.
/// </summary>
public static class UiPerformanceSharedSteps
{
    /// <summary>
    /// Deserializes a ServiceResponse to a UiPerformanceV1 object.
    /// </summary>
    /// <param name="response">The service response containing serialized UI performance data.</param>
    /// <returns>A <see cref="UiPerformanceModel"/> object.</returns>
    public static UiPerformanceModel GetUiPerformanceFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<UiPerformanceModel>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes a ServiceResponse to a list of UiPerformanceV1 objects.
    /// </summary>
    /// <param name="response">The service response containing serialized UI performance data.</param>
    /// <returns>A list of <see cref="UiPerformanceModel"/> objects.</returns>
    public static List<UiPerformanceModel> GetAllUiPerformanceFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<UiPerformanceModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes a ServiceResponse to a UiPerformanceSnapshotV1 object.
    /// </summary>
    /// <param name="response">The service response containing serialized UI performance snapshot data.</param>
    /// <returns>A <see cref="UiPerformanceSnapshot"/> object.</returns>
    public static UiPerformanceSnapshot GetUiPerformanceSnapshotFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<UiPerformanceSnapshot>(response.DataSerialized);
    }

    /// <summary>
    /// Gets a UiPerformanceV1 object from the database.
    /// </summary>
    /// <returns>A <see cref="UiPerformanceModel"/> object from the database, or null if not found.</returns>
    public static UiPerformanceModel GetUiPerformanceDb()
    {
        var result = UiPerformanceQueries.GetUiPerformance();
        return result.Rows.Select(row => new UiPerformanceModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            Url = row.Field<string>("Url"),
            UsedJSHeapSize = row.Field<long>("UsedJSHeapSize"),
            TotalJSHeapSize = row.Field<long>("TotalJSHeapSize"),
            JsHeapSizeLimit = row.Field<long>("JsHeapSizeLimit"),
            CreatedDate = DateTime.SpecifyKind(row.Field<DateTime>("CreatedDate"), DateTimeKind.Local),
            UpdatedDate = DateTime.SpecifyKind(row.Field<DateTime>("UpdatedDate"), DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived"),
            UsedJSHeapSize2 = row.Field<long>("UsedJSHeapSize2"),
            UsedJSHeapSizePercentage = row.Field<double>("UsedJSHeapSizePercentage")
        }).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Gets all filtered UiPerformanceV1 objects from the database.
    /// </summary>
    /// <returns>A list of filtered <see cref="UiPerformanceModel"/> objects from the database.</returns>
    public static List<UiPerformanceModel> GetAllFilteredUiPerformanceDb()
    {
        var filteredRepoNames = new List<string>
        {
            "PC-Automation",
            "PC_Automation",
            "BC-PipelinePOC",
            "UPMC.QA.Automation.DataAccess",
            "UPMC.QA.Automation.Utilities"
        };
        var result = UiPerformanceQueries.GetUiPerformance();
        return result.Rows.Select(row => new UiPerformanceModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            Url = row.Field<string>("Url"),
            UsedJSHeapSize = row.Field<long>("UsedJSHeapSize"),
            TotalJSHeapSize = row.Field<long>("TotalJSHeapSize"),
            JsHeapSizeLimit = row.Field<long>("JsHeapSizeLimit"),
            CreatedDate = DateTime.SpecifyKind(row.Field<DateTime>("CreatedDate"), DateTimeKind.Local),
            UpdatedDate = DateTime.SpecifyKind(row.Field<DateTime>("UpdatedDate"), DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived"),
            UsedJSHeapSize2 = row.Field<long>("UsedJSHeapSize2"),
            UsedJSHeapSizePercentage = row.Field<double>("UsedJSHeapSizePercentage")
        }).Where(o => !filteredRepoNames.Contains(o.RepositoryName, StringComparer.InvariantCultureIgnoreCase)).Where(o => o.IsArchived == false).ToList();
    }

    /// <summary>
    /// Gets filtered UiPerformanceV1 objects by repository name from the database.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter by.</param>
    /// <returns>A list of <see cref="UiPerformanceModel"/> objects filtered by repository name.</returns>
    public static List<UiPerformanceModel> GetFilteredUiPerformanceDbByRepoName(string repositoryName)
    {
        return (GetAllFilteredUiPerformanceDb()).Where(x => x.RepositoryName.Equals(repositoryName, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Gets a UiPerformanceSnapshotV1 object from the database.
    /// </summary>
    /// <returns>A <see cref="UiPerformanceSnapshot"/> object containing snapshot data from the database.</returns>
    public static UiPerformanceSnapshot GetUiPerformanceSnapshotDb()
    {
        var result = UiPerformanceQueries.GetUiPerformance();
        var allFiltered = result.Rows.Select(row => new UiPerformanceModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            Url = row.Field<string>("Url"),
            UsedJSHeapSize = row.Field<long>("UsedJSHeapSize"),
            TotalJSHeapSize = row.Field<long>("TotalJSHeapSize"),
            JsHeapSizeLimit = row.Field<long>("JsHeapSizeLimit"),
            CreatedDate = DateTime.SpecifyKind(row.Field<DateTime>("CreatedDate"), DateTimeKind.Local),
            UpdatedDate = DateTime.SpecifyKind(row.Field<DateTime>("UpdatedDate"), DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived"),
            UsedJSHeapSize2 = row.Field<long>("UsedJSHeapSize2"),
            UsedJSHeapSizePercentage = row.Field<double>("UsedJSHeapSizePercentage")
        }).Where(o => o.IsArchived == false).ToList();

        var count = allFiltered.Count;
        var last30DaysCount = allFiltered.Count(x => x.UpdatedDate >= DateTime.Now.AddDays(-30));
        var topFiveRepos = allFiltered
            .GroupBy(x => x.RepositoryName)
            .Select(g => new UiPerformanceRepository
            {
                RepositoryName = g.Key,
                Count = g.Select(l => l.Key).Distinct().Count()
            })
            .OrderByDescending(o => o.Count).Where(x => x.RepositoryName != "QA-Tools").Take(5);

        //Newest 5
        var newestFive = allFiltered.Where(x => x.RepositoryName != "QA-Tools").OrderByDescending(x => x.UpdatedDate).Take(5);

        //Oldest 5
        var oldestFive = allFiltered.Where(x => x.RepositoryName != "QA-Tools").OrderBy(x => x.UpdatedDate).Take(5);

        return new UiPerformanceSnapshot
        {
            Count = count,
            Count30Days = last30DaysCount,
            Repositories = topFiveRepos,
            Newest = newestFive,
            Oldest = oldestFive
        };
    }
}