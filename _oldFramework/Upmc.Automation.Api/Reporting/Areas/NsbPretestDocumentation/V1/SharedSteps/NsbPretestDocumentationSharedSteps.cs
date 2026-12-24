using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Queries;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for NSB Pretest Documentation operations,
/// including deserialization from service responses and database queries for version 1.
/// </summary>
public static class NsbPretestDocumentationSharedSteps
{
    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a <see cref="NsbPretestDocumentationModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized NSB Pretest Documentation data.</param>
    /// <returns>
    /// A <see cref="NsbPretestDocumentationModel"/> object representing the deserialized documentation.
    /// </returns>
    public static NsbPretestDocumentationModel GetNsbPretestDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<NsbPretestDocumentationModel>(response.DataSerialized);
    }

    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a list of <see cref="NsbPretestDocumentationModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized NSB Pretest Documentation data.</param>
    /// <returns>
    /// A list of <see cref="NsbPretestDocumentationModel"/> objects representing the deserialized documentation.
    /// </returns>
    public static List<NsbPretestDocumentationModel> GetAllNsbPretestDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<NsbPretestDocumentationModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a <see cref="NsbPretestDocumentationSnapshot"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized NSB Pretest Documentation snapshot data.</param>
    /// <returns>
    /// A <see cref="NsbPretestDocumentationSnapshot"/> object representing the deserialized snapshot.
    /// </returns>
    public static NsbPretestDocumentationSnapshot GetNsbPretestDocumentationSnapshotFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<NsbPretestDocumentationSnapshot>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves all NSB Pretest Documentation records from the database, optionally including archived records.
    /// Populates the <see cref="NsbPretestDocumentationModel.Owners"/> property for each documentation record with associated owner information.
    /// </summary>
    /// <param name="includeArchived">If <c>true</c>, includes archived records; otherwise, only active records are returned.</param>
    /// <returns>
    /// A list of <see cref="NsbPretestDocumentationModel"/> objects representing NSB Pretest Documentation records.
    /// Each record may include a list of associated owners in the <see cref="NsbPretestDocumentationModel.Owners"/> property.
    /// </returns>
    private static List<NsbPretestDocumentationModel> RetrieveAll(bool includeArchived = false)
    {
        var nsbPretestDocumentations = NsbPretestDocumentationQueries.GetNsbPretestDocumentation().Rows.Select(row => new NsbPretestDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            TokenName = row.Field<string>("TokenName"),
            PortNumber = row.Field<string>("PortNumber"),
            Server = row.Field<string>("Server"),
            Tags = row.Field<string>("Tags"),
            HealthCheckUrl = row.Field<string>("HealthCheckUrl"),
            VersionCheckUrl = row.Field<string>("VersionCheckUrl"),
            DefaultCheckUrl = row.Field<string>("DefaultCheckUrl"),
            InfoCheckUrl = row.Field<string>("InfoCheckUrl"),
            Reason = row.Field<string>("Reason"),
            LastRunDate = DateTime.SpecifyKind(row.Field<DateTime>("LastRunDate"), DateTimeKind.Local),
            IsRunningHealth = row.Field<bool>("IsRunningHealth"),
            IsRunningVersion = row.Field<bool>("IsRunningVersion"),
            IsRunningDefault = row.Field<bool>("IsRunningDefault"),
            IsRunningInfo = row.Field<bool>("IsRunningInfo"),
            IsArchived = row.Field<bool>("IsArchived"),
            ExpectedStatusCodeHealth = row.Field<string>("ExpectedStatusCodeHealth"),
            ExpectedStatusCodeVersion = row.Field<string>("ExpectedStatusCodeVersion"),
            ExpectedStatusCodeDefault = row.Field<string>("ExpectedStatusCodeDefault"),
            ExpectedStatusCodeInfo = row.Field<string>("ExpectedStatusCodeInfo"),
            Name = row.Field<string>("Name"),
            IsDrMode = row.Field<bool>("IsDrMode"),
            IsDarkDeployed = row.Field<bool>("IsDarkDeployed"),
            TeamName = row.Field<string>("TeamName")
        }).ToList();

        var ownersList = NsbPretestDocumentationOwnersQueries.GetNsbPretestDocumentationOwners().Rows.Select(row => new NsbPretestDocumentationOwners
        {
            Key = row.Field<int>("NsbPretestDocumentationId"),
            OwnerId = row.Field<int>("OwnerId"),
            IsArchived = row.Field<bool>("IsArchived")
        }).Where(d => !d.IsArchived).ToList();

        if (ownersList.Count <= 0)
        {
            return !includeArchived
                ? nsbPretestDocumentations.Where(d => !d.IsArchived).ToList()
                : nsbPretestDocumentations.ToList();
        }

        var teams = TeamsSharedSteps.GetTeamsDb();
        foreach (var doc in nsbPretestDocumentations)
        {
            var documentationOwnerDtos = ownersList
                .Where(o => o.Key == doc.Key)
                .Join(teams, o => o.OwnerId, t => t.Key, (_, t) => new NsbPretestDocumentationOwnerDto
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
            ? nsbPretestDocumentations.Where(d => !d.IsArchived).ToList()
            : nsbPretestDocumentations.ToList();
    }

    /// <summary>
    /// Gets the first <see cref="NsbPretestDocumentationModel"/> object from the database, or <c>null</c> if none exist.
    /// </summary>
    /// <returns>The first <see cref="NsbPretestDocumentationModel"/> object from the database, or <c>null</c> if not found.</returns>
    public static NsbPretestDocumentationModel GetNsbPretestDocumentationDb()
    {
        return RetrieveAll().FirstOrDefault();
    }

    /// <summary>
    /// Gets all <see cref="NsbPretestDocumentationModel"/> objects from the database filtered by repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter by.</param>
    /// <returns>A list of <see cref="NsbPretestDocumentationModel"/> objects filtered by repository name.</returns>
    public static List<NsbPretestDocumentationModel> GetFilteredNsbPretestDocumentationDbByRepoName(string repositoryName)
    {
        return RetrieveAll().Where(x => x.RepositoryName.Equals(repositoryName, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Gets token information for NSB Pretest Documentation records by repository name from the database.
    /// </summary>
    /// <param name="repoName">The name of the repository to filter by.</param>
    /// <returns>A list of <see cref="TokenInformation"/> objects containing token name and port number.</returns>
    public static List<TokenInformation> GetNsbPretestDocumentationTokenInformationDbByRepoName(string repoName)
    {
        var nsbPretestDocumentationDb = RetrieveAll().ToList().Where(o => o.RepositoryName.Equals(repoName));
        return nsbPretestDocumentationDb.Select(nsbTokenInfo => new TokenInformation { TokenName = nsbTokenInfo.TokenName, PortNumber = nsbTokenInfo.PortNumber }).ToList();
    }

    /// <summary>
    /// Gets a <see cref="NsbPretestDocumentationSnapshot"/> object containing summary data for NSB Pretest Documentation records from the database.
    /// </summary>
    /// <returns>A <see cref="NsbPretestDocumentationSnapshot"/> object containing counts, repositories, and newest/oldest records.</returns>
    public static NsbPretestDocumentationSnapshot GetNsbPretestDocumentationSnapshotDb()
    {
        var allFiltered = RetrieveAll();
        var outstandingErrors = allFiltered.Where(x => x.IsRunningHealth == false || x.IsRunningVersion == false).ToList();

        var count = outstandingErrors.Count;
        var last30DaysCount = outstandingErrors.Count(x => x.LastRunDate >= DateTime.Now.AddDays(-30));
        var topFiveRepos = outstandingErrors
            .GroupBy(x => x.RepositoryName)
            .Select(g => new NsbPretestDocumentationRepository
            {
                RepositoryName = g.Key,
                Count = g.Select(l => l.Key).Distinct().Count()
            })
            .OrderByDescending(o => o.Count).Take(5);

        //Newest 5
        var newestFive = outstandingErrors.OrderByDescending(x => x.LastRunDate).Take(5);

        //Oldest 5
        var oldestFive = outstandingErrors.OrderBy(x => x.LastRunDate).Take(5);

        return new NsbPretestDocumentationSnapshot
        {
            Count = count,
            Count30Days = last30DaysCount,
            Repositories = topFiveRepos,
            Newest = newestFive,
            Oldest = oldestFive
        };
    }
}