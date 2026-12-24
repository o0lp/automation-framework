using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.AzureDevops.Areas.Build.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Build.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Items.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Items.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;
using Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Library;
using Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Search.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Search.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Wit.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.AzureDevopsTests;

[TestClass]
[DoNotParallelize]
public class AzureDevopsApiTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        _ = new AzureDevOpsSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetRepoItemsAsyncTests()
    {
        const string repo = "Upmc.Automation";
        var devOpsResponse = await ItemsLibrary.GetRepoItemsAsync(repo, displayUrlLogging: true);
        var repoItems = JsonConvert.DeserializeObject<RepoItemList>(devOpsResponse.Content);

        repoItems.Items.Should().NotBeNull();
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Domain", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Domain' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Domain.Tests", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Domain.Tests' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Api", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Api' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Api.Tests", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Api.Tests' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Playwright", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Playwright' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Playwright.Tests", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Playwright.Tests' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Selenium", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Selenium' folder exists in repo items");
        Verify(repoItems.Items.Any(n => string.Equals(n.Path, "/Upmc.Automation.Selenium.Tests", StringComparison.OrdinalIgnoreCase))).IsTrue("Verify that '/Upmc.Automation.Selenium.Tests' folder exists in repo items");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for repo items query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_CheckForActiveBugsTest()
    {
        var devOpsResponse = await WitLibrary.CheckForActiveBugs(1169164, displayUrlLogging: true);
        var workItemQueryLanguage = JsonConvert.DeserializeObject<Wiql>(devOpsResponse.Content);

        Verify(workItemQueryLanguage.queryResultType).Equals("workItemLink", "Verify that the WIQL query result type is 'workItemLink' for active bugs");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for active bugs query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_CheckForKnownIssuesTest()
    {
        var devOpsResponse = await WitLibrary.CheckForKnownIssues(189649, displayUrlLogging: true);
        var workItemQueryLanguage = JsonConvert.DeserializeObject<Wiql>(devOpsResponse.Content);

        Verify(workItemQueryLanguage.queryResultType).Equals("workItem", "Verify that the WIQL query result type is 'workItem' for known issues");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for known issues query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_WorkItemDetailsByWorkItemIdTest()
    {
        var devOpsResponse = await WitLibrary.GetWorkItemDetailsByWorkItemId(191336, displayUrlLogging: true);
        var workItemDetail = JsonConvert.DeserializeObject<WorkItemDetail>(devOpsResponse.Content);

        Verify(workItemDetail.id != 0).IsTrue("Verify that the returned work item ID is not zero");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for work item details query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetReleasesByReleaseDefinitionIdTest()
    {
        var releasesDevOpsResponse = await ReleaseLibrary.GetReleaseIds(560, 9238, displayUrlLogging: true, project: DevOpsProject.Apollo);

        Verify(releasesDevOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for release IDs query");

        var releases = JsonConvert.DeserializeObject<Releases>(releasesDevOpsResponse.Content);
        var currentReleaseId = releases.value[0].id;
        var previousReleaseId = releases.value[1].id;

        Verify(currentReleaseId != 0).IsTrue("Verify that the current release ID is not zero");
        Verify(previousReleaseId != 0).IsTrue("Verify that the previous/base release ID is not zero");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetArtifactsListByReleaseAndEnvironmentTest()
    {
        const int releaseDefinitionId = 560;
        const int environmentDefinitionId = 9238;

        var devOpsResponseReleases = await ReleaseLibrary.GetReleases(releaseDefinitionId, environmentDefinitionId, project: DevOpsProject.Apollo);
        var releases = JsonConvert.DeserializeObject<Releases>(devOpsResponseReleases.Content ?? throw new InvalidOperationException());
        var currentReleaseId = releases.value[0].id;
        var previousReleaseId = 0;

        if (releases.value.Length > 1)
        {
            previousReleaseId = releases.value[1].id;
        }

        var deploymentArtifactAlias = await ReleaseLibrary.GetDeploymentArtifactAlias(releaseDefinitionId, environmentDefinitionId, displayUrlLogging: true, project: DevOpsProject.Apollo);
        var deployments = JsonConvert.DeserializeObject<ReleaseDeployments>(deploymentArtifactAlias.Content ?? throw new InvalidOperationException());
        var committedWorkItemsDictionary = new Dictionary<string, List<int>>();

        foreach (var artifact in deployments.value[0].release.artifacts)
        {
            var artifactAlias = artifact.alias;

            if (artifactAlias.StartsWith("A-", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var workItemsDevOpsResponse = await ReleaseLibrary.GetCommittedWorkItemsByArtifact(currentReleaseId, previousReleaseId, artifactAlias, project: DevOpsProject.Apollo);
            var workItems = JsonConvert.DeserializeObject<ReleasesWorkItems>(workItemsDevOpsResponse.Content ?? throw new InvalidOperationException());

            if (workItems.count <= 0)
            {
                continue;
            }

            var workItemIds = new List<int>();

            for (var i = 0; i < workItems.count; i++)
            {
                workItemIds.Add(Convert.ToInt32(workItems.value[i].id));
            }

            committedWorkItemsDictionary.Add(artifactAlias, workItemIds);
        }

        Console.WriteLine(committedWorkItemsDictionary.Count);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetAllEnvironments()
    {
        var devOpsResponse = await PipelinesLibrary.GetAllEnvironments(50, displayUrlLogging: true);
        var allEnvironments = JsonConvert.DeserializeObject<GetAllEnvironments>(devOpsResponse.Content ?? throw new InvalidOperationException());

        Verify(allEnvironments.count > 0).IsTrue("Verify that the number of environments returned is greater than zero");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for get all environments query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    [TestCategory("Environment")]
    public async Task DevOps_GetEnvironmentByEnvironmentId()
    {
        var getAllEnvironmentsResponse = await PipelinesLibrary.GetAllEnvironments(50, displayUrlLogging: true);
        var allEnvironments = JsonConvert.DeserializeObject<GetAllEnvironments>(getAllEnvironmentsResponse.Content ?? throw new InvalidOperationException());
        var environmentId = allEnvironments.value.FirstOrDefault()!.id;
        var getEnvironmentResponse = await PipelinesLibrary.GetEnvironmentByEnvironmentId(environmentId);
        var environmentValue = JsonConvert.DeserializeObject<EnvironmentValue>(getEnvironmentResponse.Content ?? throw new InvalidOperationException());

        Verify(environmentValue.id == environmentId).IsTrue("Verify that the returned environment ID matches the requested environment ID");
        Verify(getEnvironmentResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for get environment by ID query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_AppSettings()
    {
        var pat = TestContext.Properties["DEV_OPS_PAT"]?.ToString();
        var patUpmcAppSvcs = TestContext.Properties["DEV_OPS_PAT_UPMC_APP_SVCS"]?.ToString();
        var patItPayerApplications = TestContext.Properties["DEV_OPS_PAT_IT_PAYER_APPLICATIONS"]?.ToString();
        var organization = TestContext.Properties["DEV_OPS_ORGANIZATION"]?.ToString();
        var project = TestContext.Properties["DEV_OPS_PROJECT"]?.ToString();
        _ = new AzureDevOpsSettings(organization, project, pat, patUpmcAppSvcs, patItPayerApplications);
        var devOpsResponse = await PipelinesLibrary.GetAllEnvironments(50, displayUrlLogging: true);
        var allEnvironments = JsonConvert.DeserializeObject<GetAllEnvironments>(devOpsResponse.Content ?? throw new InvalidOperationException());

        Verify(allEnvironments.count > 0).IsTrue("Verify that the number of environments returned is greater than zero after app settings initialization");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for get all environments query after app settings initialization");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetBuildByBuildIdTest()
    {
        const int buildDefinitionId = 8018; // The build definition ID for Upmc.QA.Automation - PR
        var response = await BuildLibrary.GetBuildInformationByDefinitionId(buildDefinitionId);
        var jObject = JObject.Parse(response.Content);
        var id = jObject.SelectToken("$.fps.dataProviders.data['ms.vss-build-web.runs-data-provider'].runs[0].run.id")?.ToString();
        var buildId = id.IsNullOrEmpty() ? 298140 : Convert.ToInt32(id);
        var devOpsResponse = await BuildLibrary.GetBuildByBuildId(buildId, displayUrlLogging: true);
        var build = JsonConvert.DeserializeObject<Build>(devOpsResponse.Content ?? throw new InvalidOperationException());

        Verify(build.id).Equals(buildId, "Verify that the returned build ID matches the requested build ID");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for get build by ID query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_GetCommittedWorkItemsByBuildIdTest()
    {
        const int buildDefinitionId = 8018; // The build definition ID for Upmc.Automation - PR
        var response = await BuildLibrary.GetBuildInformationByDefinitionId(buildDefinitionId);
        var jObject = JObject.Parse(response.Content);
        var id = jObject.SelectToken("$.fps.dataProviders.data['ms.vss-build-web.runs-data-provider'].runs[0].run.id")?.ToString();
        var buildId = id.IsNullOrEmpty() ? 298140 : Convert.ToInt32(id);
        var devOpsResponse = await BuildLibrary.GetCommittedWorkItemsByBuildId(buildId, displayUrlLogging: true);
        var buildWorkItems = JsonConvert.DeserializeObject<BuildWorkItems>(devOpsResponse.Content ?? throw new InvalidOperationException());

        Verify(buildWorkItems.count).DoesNotEqual(0, "Verify that the number of committed work items for the build is greater than zero");
        Verify(devOpsResponse.HttpStatusCode).Equals(HttpStatusCode.OK, "Verify that the REST response status code is 200 OK for get committed work items by build ID query");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.AzureDevops, TestTrait.PR)]
    [TestCategory("DevOps")]
    public async Task DevOps_Search_VerifyResults_Succeeds()
    {
        var project = AzureDevOpsSettings.DEV_OPS_PROJECT;
        var devOpsResponse = await SearchLibrary.Search(new SearchModel
        {
            searchText = "Test",
            skip = 0,
            top = 100,
            skipResults = 0,
            takeResults = 25,
            filters =
            [
                new Filter
                {
                    name = "ProjectFilters",
                    values =
                    [
                        project
                    ]
                }
            ],
            searchFilters = new Searchfilters
            {
                ProjectFilters =
                [
                    project
                ]
            },
            sortOptions = [],
            summarizedHitCountsNeeded = true,
            includeSuggestions = false,
            isInstantSearch = false
        });
        var searchResponse = JsonConvert.DeserializeObject<SearchResponseModel>(devOpsResponse.Content ?? throw new InvalidOperationException());

        Verify(searchResponse.results.Length > 0)
            .IsTrue("Verifies that the search results array contains at least one result.");
        Verify(devOpsResponse.HttpStatusCode)
            .Equals(HttpStatusCode.OK, "Verifies that the REST response status code is 200 OK for the search query.");
    }
}