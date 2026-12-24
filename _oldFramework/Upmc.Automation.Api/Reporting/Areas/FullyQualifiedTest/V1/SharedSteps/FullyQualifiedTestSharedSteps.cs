using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Queries;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.SharedSteps;

/// <summary>
/// Provides static utility methods for handling Fully Qualified Test data, including deserialization from service responses and database retrieval.
/// </summary>
public static class FullyQualifiedTestSharedSteps
{
    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a <see cref="FullyQualifiedTestModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized fully qualified test data.</param>
    /// <returns>
    /// A <see cref="FullyQualifiedTestModel"/> object representing the deserialized test.
    /// </returns>
    public static FullyQualifiedTestModel GetFullyQualifiedTestFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<FullyQualifiedTestModel>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a list of <see cref="FullyQualifiedTestModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized fully qualified test data.</param>
    /// <returns>
    /// A list of <see cref="FullyQualifiedTestModel"/> objects representing the deserialized tests.
    /// </returns>
    public static List<FullyQualifiedTestModel> GetAllFullyQualifiedTestFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<FullyQualifiedTestModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Deserializes the <c>DataSerialized</c> property of a <see cref="ReportingResponse"/> into a <see cref="FullyQualifiedTestSnapshot"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized fully qualified test snapshot data.</param>
    /// <returns>
    /// A <see cref="FullyQualifiedTestSnapshot"/> object representing the deserialized snapshot.
    /// </returns>
    public static FullyQualifiedTestSnapshot GetFullyQualifiedTestSnapshotFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<FullyQualifiedTestSnapshot>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves all fully qualified tests from the database, including their owners and associated teams.
    /// </summary>
    /// <param name="includeArchived">If true, includes archived tests in the result.</param>
    /// <returns>
    /// A list of <see cref="FullyQualifiedTestModel"/> objects, each populated with owner and team information if available.
    /// </returns>
    private static List<FullyQualifiedTestModel> RetrieveAll(bool includeArchived = false)
    {
        var fullyQualifiedTests = FullyQualifiedTestQueries.GetFullyQualifiedTest().Rows.Select(row => new FullyQualifiedTestModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            TestTag = row.Field<string>("TestTag"),
            TestPath = row.Field<string>("TestPath"),
            CreatedDate = DateTime.SpecifyKind(row.Field<DateTime>("CreatedDate"), DateTimeKind.Local),
            UpdatedDate = DateTime.SpecifyKind(row.Field<DateTime>("UpdatedDate"), DateTimeKind.Local),
            IsArchived = row.Field<bool>("IsArchived"),
            TeamName = row.Field<string>("TeamName")
        }).ToList();

        var ownersList = FullyQualifiedTestOwnersQueries.GetFullyQualifiedTestOwners().Rows.Select(row => new FullyQualifiedTestOwners
        {
            Key = row.Field<int>("FullyQualifiedTestId"),
            OwnerId = row.Field<int>("OwnerId"),
            IsArchived = row.Field<bool>("IsArchived")
        }).Where(d => !d.IsArchived).ToList();

        if (ownersList.Count <= 0)
        {
            return !includeArchived
                ? fullyQualifiedTests.Where(d => !d.IsArchived).ToList()
                : fullyQualifiedTests.ToList();
        }

        var teams = TeamsSharedSteps.GetTeamsDb();
        foreach (var doc in fullyQualifiedTests)
        {
            var documentationOwnerDtos = ownersList
                .Where(o => o.Key == doc.Key)
                .Join(teams, o => o.OwnerId, t => t.Key, (_, t) => new FullyQualifiedTestOwnerDto
                {
                    OwnerId = t.Key,
                    TeamName = t.TeamName
                })
                .ToList();

            if (documentationOwnerDtos.Count > 0)
            {
                doc.Owners = documentationOwnerDtos;
            }
        }

        return !includeArchived
            ? fullyQualifiedTests.Where(d => !d.IsArchived).ToList()
            : fullyQualifiedTests.ToList();
    }

    /// <summary>
    /// Retrieves the first fully qualified test from the database.
    /// </summary>
    /// <returns>
    /// A <see cref="FullyQualifiedTestModel"/> object representing the first test found, or null if no records exist.
    /// </returns>
    public static FullyQualifiedTestModel GetFullyQualifiedTestDb()
    {
        return RetrieveAll().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves fully qualified tests filtered by repository name from the database.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter by.</param>
    /// <returns>
    /// A list of <see cref="FullyQualifiedTestModel"/> objects for the specified repository.
    /// </returns>
    public static List<FullyQualifiedTestModel> GetFilteredFullyQualifiedTestDbByRepoName(string repositoryName)
    {
        return RetrieveAll().Where(x => x.RepositoryName.Equals(repositoryName, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Retrieves a snapshot of fully qualified tests from the database, including counts and repository statistics.
    /// </summary>
    /// <returns>
    /// A <see cref="FullyQualifiedTestSnapshot"/> object representing a snapshot of test data.
    /// </returns>
    public static FullyQualifiedTestSnapshot GetFullyQualifiedTestSnapshotDb()
    {
        var allFiltered = RetrieveAll();
        var count = allFiltered.Count;
        var last30DaysCount = allFiltered.Count(x => x.UpdatedDate >= DateTime.Now.AddDays(-30));
        var topFiveRepos = allFiltered
            .GroupBy(x => x.RepositoryName)
            .Select(g => new FullyQualifiedTestRepository
            {
                RepositoryName = g.Key,
                Count = g.Select(l => l.Key).Distinct().Count()
            })
            .OrderByDescending(o => o.Count).Take(5);

        //Newest 5
        var newestFive = allFiltered.OrderByDescending(x => x.UpdatedDate).Take(5);

        //Oldest 5
        var oldestFive = allFiltered.OrderBy(x => x.UpdatedDate).Take(5);

        return new FullyQualifiedTestSnapshot
        {
            Count = count,
            Count30Days = last30DaysCount,
            Repositories = topFiveRepos,
            Newest = newestFive,
            Oldest = oldestFive
        };
    }
}