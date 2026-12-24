using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Queries;
using Upmc.Automation.Api.Reporting.Areas.Teams.V1.SharedSteps;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for Service Documentation operations in version 1,
/// including deserialization from service responses and database queries.
/// </summary>
public static class ServiceDocumentationSharedSteps
{
    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a <see cref="ServiceDocumentationModel"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized service documentation data.</param>
    /// <returns>
    /// A <see cref="ServiceDocumentationModel"/> object representing the deserialized documentation.
    /// </returns>
    public static ServiceDocumentationModel GetServiceDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<ServiceDocumentationModel>(response.DataSerialized);
    }

    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a list of <see cref="ServiceDocumentationModel"/> objects.
    /// </summary>
    /// <param name="response">The reporting response containing serialized service documentation data.</param>
    /// <returns>
    /// A list of <see cref="ServiceDocumentationModel"/> objects representing the deserialized documentation.
    /// </returns>
    public static List<ServiceDocumentationModel> GetAllServiceDocumentationFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<ServiceDocumentationModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Converts the serialized data in a <see cref="ReportingResponse"/> to a <see cref="ServiceDocumentationSnapshot"/> object.
    /// </summary>
    /// <param name="response">The reporting response containing serialized service documentation snapshot data.</param>
    /// <returns>
    /// A <see cref="ServiceDocumentationSnapshot"/> object representing the deserialized snapshot.
    /// </returns>
    public static ServiceDocumentationSnapshot GetServiceDocumentationSnapshotFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<ServiceDocumentationSnapshot>(response.DataSerialized);
    }

    private static List<ServiceDocumentationModel> RetrieveAll(bool includeArchived = false)
    {
        var serviceDocumentations = ServiceDocumentationQueries.GetServiceDocumentation().Rows.Select(row => new ServiceDocumentationModel
        {
            Key = row.Field<int>("Id"),
            RepositoryName = row.Field<string>("RepositoryName"),
            Environment = row.Field<string>("Environment"),
            ApiDocumentation = row.Field<string>("ApiDocumentation"),
            Method = row.Field<string>("Method"),
            ApiAutomation = row.Field<string>("ApiAutomation"),
            Reason = row.Field<string>("Reason"),
            LastRunDate = DateTime.SpecifyKind(row.Field<DateTime>("LastRunDate"), DateTimeKind.Local),
            IsRunning = row.Field<bool>("IsRunning"),
            IsArchived = row.Field<bool>("IsArchived"),
            TeamName = row.Field<string>("TeamName")
        }).ToList();

        var ownersList = ServiceDocumentationOwnersQueries.GetServiceDocumentationOwners().Rows.Select(row => new ServiceDocumentationOwners
        {
            Key = row.Field<int>("ServiceDocumentationId"),
            OwnerId = row.Field<int>("OwnerId"),
            IsArchived = row.Field<bool>("IsArchived")
        }).Where(d => !d.IsArchived).ToList();

        if (ownersList.Count <= 0)
        {
            return !includeArchived
                ? serviceDocumentations.Where(d => !d.IsArchived).ToList()
                : serviceDocumentations.ToList();
        }

        var teams = TeamsSharedSteps.GetTeamsDb();
        foreach (var doc in serviceDocumentations)
        {
            var documentationOwnerDtos = ownersList
                .Where(o => o.Key == doc.Key)
                .Join(teams, o => o.OwnerId, t => t.Key, (_, t) => new ServiceDocumentationOwnerDto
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
            ? serviceDocumentations.Where(d => !d.IsArchived).ToList()
            : serviceDocumentations.ToList();
    }

    /// <summary>
    /// Gets a <see cref="ServiceDocumentationModel"/> object from the database.
    /// </summary>
    /// <returns>A <see cref="ServiceDocumentationModel"/> object from the database, or null if not found.</returns>
    public static ServiceDocumentationModel GetServiceDocumentationDb()
    {
        return RetrieveAll().FirstOrDefault();
    }

    /// <summary>
    /// Gets all <see cref="ServiceDocumentationModel"/> objects from the database filtered by repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter by.</param>
    /// <returns>A list of <see cref="ServiceDocumentationModel"/> objects filtered by repository name.</returns>
    public static List<ServiceDocumentationModel> GetFilteredServiceDocumentationDbByRepoName(string repositoryName)
    {
        return RetrieveAll().Where(x => x.RepositoryName.Equals(repositoryName, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Gets <see cref="ServiceDocumentationModel"/> objects for cleanup from the database, filtered by specific repository names and not archived.
    /// </summary>
    /// <returns>A list of <see cref="ServiceDocumentationModel"/> objects for cleanup.</returns>
    public static List<ServiceDocumentationModel> GetServiceDocumentationDbForCleanup()
    {
        return RetrieveAll()
            .Where(x => x.RepositoryName is "Microservice-Test"
                or "Automation-UI-HP"
                or "Automation-UI-ClassicAdmin"
                or "PC-LaunchDarkly"
                or "Upmc.QA.Automation.Utilities"
                or "Upmc.QA.Automation.DataAccess"
                or "Automation-Tests")
            .ToList().Where(x => !x.IsArchived).ToList();
    }

    /// <summary>
    /// Gets a <see cref="ServiceDocumentationSnapshot"/> object containing summary data for service documentation records from the database.
    /// </summary>
    /// <returns>A <see cref="ServiceDocumentationSnapshot"/> object containing counts, repositories, and newest/oldest records.</returns>
    public static ServiceDocumentationSnapshot GetServiceDocumentationSnapshotDb()
    {
        var allFiltered = RetrieveAll().Where(o => o.IsArchived == false).ToList();
        var outstandingErrors = allFiltered.Where(x => x.IsRunning == false && x.Reason.IsNullOrEmpty()).ToList();

        var count = outstandingErrors.Count;
        var last30DaysCount = outstandingErrors.Count(x => x.LastRunDate >= DateTime.Now.AddDays(-30));
        var topFiveRepos = outstandingErrors
            .GroupBy(x => x.RepositoryName)
            .Select(g => new ServiceDocumentationRepository
            {
                RepositoryName = g.Key,
                Count = g.Select(l => l.Key).Distinct().Count()
            })
            .OrderByDescending(o => o.Count).Take(5);

        //Newest 5
        var newestFive = outstandingErrors.OrderByDescending(x => x.LastRunDate).Take(5);

        //Oldest 5
        var oldestFive = outstandingErrors.OrderBy(x => x.LastRunDate).Take(5);

        return new ServiceDocumentationSnapshot
        {
            Count = count,
            Count30Days = last30DaysCount,
            Repositories = topFiveRepos,
            Newest = newestFive,
            Oldest = oldestFive
        };
    }

    /// <summary>
    /// Gets <see cref="ServiceDocumentationModel"/> objects from the database filtered by the specified search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>A list of <see cref="ServiceDocumentationModel"/> objects matching the search criteria.</returns>
    public static List<ServiceDocumentationModel> GetServiceDocumentationDbByRepoName(ServiceDocumentationSearchRequest searchRequest)
    {
        var serviceDocumentations = RetrieveAll(true);
        var repositoryNameFilter = searchRequest.RepositoryName.IsNullOrEmpty() ? null : $"{searchRequest.RepositoryName}";
        var environmentFilter = searchRequest.Environment.IsNullOrEmpty() ? null : $"{searchRequest.Environment}";
        var apiDocumentationFilter = searchRequest.ApiDocumentation.IsNullOrEmpty() ? null : $"{searchRequest.ApiDocumentation}";
        var methodFilter = searchRequest.Method.IsNullOrEmpty() ? null : $"{searchRequest.Method}";

        if (!repositoryNameFilter.IsNullOrEmpty())
        {
            serviceDocumentations = serviceDocumentations.Where(x => x.RepositoryName.Equals(repositoryNameFilter)).ToList();
        }
        if (!environmentFilter.IsNullOrEmpty())
        {
            serviceDocumentations = serviceDocumentations.Where(x => x.Environment.Equals(environmentFilter)).ToList();
        }
        if (!apiDocumentationFilter.IsNullOrEmpty())
        {
            serviceDocumentations = serviceDocumentations.Where(x => x.ApiDocumentation.Contains(apiDocumentationFilter!, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!methodFilter.IsNullOrEmpty())
        {
            serviceDocumentations = serviceDocumentations.Where(x => x.Method.Equals(methodFilter)).ToList();
        }
        return serviceDocumentations;
    }
}