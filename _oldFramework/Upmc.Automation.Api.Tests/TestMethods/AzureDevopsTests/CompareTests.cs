using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.AzureDevops.Areas.Build.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;
using Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Library;
using Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Git.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Git.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Graph.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;
using Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Library;
using Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Packaging.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Policy.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Projects.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;
using Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Library;
using Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Wit.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.AzureDevopsTests;

[TestClass]
[DoNotParallelize]
public class CompareTests : ApiBaseTest
{
    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        _ = new AzureDevOpsSettings(context.Properties);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Repos_Commits_Policies_Compare()
    {
        //Getting Apollo Policy Types and Policies
        var apolloPolicyTypesResponse = await PolicyLibrary.GetPolicyTypes(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloPolicyTypes = JsonConvert.DeserializeObject<PolicyTypes>(apolloPolicyTypesResponse.Content);
        var apolloPolicyTypeReviewers = apolloPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Minimum number of reviewers"));
        var apolloPolicyTypeBuild = apolloPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Build"));
        var apolloPolicyTypeRequiredReviewers = apolloPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Required reviewers"));
        var apolloPolicyConfigurationsReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(apolloPolicyTypeReviewers.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloPolicyConfigurationsReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(apolloPolicyConfigurationsReviewersResponse.Content);
        var apolloPolicyConfigurationsBuildResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(apolloPolicyTypeBuild.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloPolicyConfigurationsBuild = JsonConvert.DeserializeObject<PolicyConfigurations>(apolloPolicyConfigurationsBuildResponse.Content);
        var apolloPolicyConfigurationsRequiredReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(apolloPolicyTypeRequiredReviewers.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloPolicyConfigurationsRequiredReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(apolloPolicyConfigurationsRequiredReviewersResponse.Content);

        //Getting Apollo Repos
        var apolloRepositoryResponse = await GitLibrary.GetRepositories(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloRepositories = JsonConvert.DeserializeObject<RepositoryList>(apolloRepositoryResponse.Content);
        var apolloPolicyList = new List<string>();
        var itPayerApplicationsPolicyList = new List<string>();

        foreach (var repository in apolloRepositories.Value)
        {
            if (repository.defaultBranch.IsNullOrEmpty())
            {
                continue;
            }

            if (repository.name.StartsWith("zz", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (GeneralExtensions.RegExGenerator("-R[0-9]").IsMatch(repository.name))
            {
                continue;
            }

            //Adding Apollo Commits for Default Branch
            var defaultBranch = repository.defaultBranch.Replace("refs/heads/", "");
            var commitsResponse = await GitLibrary.GetRepositoryCommits(repository.id, defaultBranch, 1, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo);

            if (commitsResponse.IsSuccessStatusCode)
            {
                var commits = JsonConvert.DeserializeObject<Commits>(commitsResponse.Content);
                repository.defaultBranchCommits = commits;
            }

            //Adding Apollo Reviewer Policies
            foreach (var configurations in apolloPolicyConfigurationsReviewers.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                apolloPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }

            //Adding Apollo Build Policies
            foreach (var configurations in apolloPolicyConfigurationsBuild.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                apolloPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }

            //Adding Apollo Required Reviewers Policies
            foreach (var configurations in apolloPolicyConfigurationsRequiredReviewers.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                apolloPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }
        }

        //Getting HPUI Policy Types and Policies
        var hpUiPolicyTypesResponse = await PolicyLibrary.GetPolicyTypes(DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiPolicyTypes = JsonConvert.DeserializeObject<PolicyTypes>(hpUiPolicyTypesResponse.Content);
        var hpUiPolicyTypeReviewers = hpUiPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Minimum number of reviewers"));
        var hpUiPolicyTypeBuild = hpUiPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Build"));
        var hpUiPolicyTypeRequiredReviewers = hpUiPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Required reviewers"));
        var hpUiPolicyConfigurationsReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(hpUiPolicyTypeReviewers.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiPolicyConfigurationsReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(hpUiPolicyConfigurationsReviewersResponse.Content);
        var hpUiPolicyConfigurationsBuildResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(hpUiPolicyTypeBuild.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiPolicyConfigurationsBuild = JsonConvert.DeserializeObject<PolicyConfigurations>(hpUiPolicyConfigurationsBuildResponse.Content);
        var hpUiPolicyConfigurationsRequiredReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(hpUiPolicyTypeRequiredReviewers.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiPolicyConfigurationsRequiredReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(hpUiPolicyConfigurationsRequiredReviewersResponse.Content);

        //Getting HPUI Repos
        var hpUiRepositoryResponse = await GitLibrary.GetRepositories(DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiRepositories = JsonConvert.DeserializeObject<RepositoryList>(hpUiRepositoryResponse.Content);

        foreach (var repository in hpUiRepositories.Value)
        {
            if (repository.defaultBranch.IsNullOrEmpty())
            {
                continue;
            }

            if (repository.name.ToLower().StartsWith("zz", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            //Adding HPUI Commits for Default Branch
            var defaultBranch = repository.defaultBranch.Replace("refs/heads/", "");
            var commitsResponse = await GitLibrary.GetRepositoryCommits(repository.id, defaultBranch, 1, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI);
            if (commitsResponse.IsSuccessStatusCode)
            {
                var commits = JsonConvert.DeserializeObject<Commits>(commitsResponse.Content);
                repository.defaultBranchCommits = commits;
            }

            //Adding HPUI Reviewer Policies
            foreach (var configurations in hpUiPolicyConfigurationsReviewers.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                apolloPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }

            //Adding HPUI Build Policies
            foreach (var configurations in hpUiPolicyConfigurationsBuild.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                apolloPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }

            //Adding HPUI Required Reviewers Policies
            foreach (var configurations in hpUiPolicyConfigurationsRequiredReviewers.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                apolloPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }
        }

        //Getting ITPayerApplications Policy Types and Policies
        var itPayerApplicationsPolicyTypesResponse = await PolicyLibrary.GetPolicyTypes(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsPolicyTypes = JsonConvert.DeserializeObject<PolicyTypes>(itPayerApplicationsPolicyTypesResponse.Content);
        var itPayerApplicationsPolicyTypeReviewers = itPayerApplicationsPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Minimum number of reviewers"));
        var itPayerApplicationsPolicyTypeBuild = itPayerApplicationsPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Build"));
        var itPayerApplicationsPolicyTypeRequiredReviewers = itPayerApplicationsPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Required reviewers"));
        var itPayerApplicationsPolicyConfigurationsReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(itPayerApplicationsPolicyTypeReviewers.id, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsPolicyConfigurationsReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(itPayerApplicationsPolicyConfigurationsReviewersResponse.Content);
        var itPayerApplicationsPolicyConfigurationsBuildResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(itPayerApplicationsPolicyTypeBuild.id, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsPolicyConfigurationsBuild = JsonConvert.DeserializeObject<PolicyConfigurations>(itPayerApplicationsPolicyConfigurationsBuildResponse.Content);
        var itPayerApplicationsPolicyConfigurationsRequiredReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(itPayerApplicationsPolicyTypeRequiredReviewers.id, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsPolicyConfigurationsRequiredReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(itPayerApplicationsPolicyConfigurationsRequiredReviewersResponse.Content);
        //Getting ITPayerApplications Repos
        var itPayerApplicationsRepositoryResponse = await GitLibrary.GetRepositories(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsRepositories = JsonConvert.DeserializeObject<RepositoryList>(itPayerApplicationsRepositoryResponse.Content);

        foreach (var repository in itPayerApplicationsRepositories.Value)
        {
            if (repository.defaultBranch.IsNullOrEmpty())
            {
                continue;
            }

            if (repository.name.ToLower().StartsWith("zz", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            //Adding ITPayerApplications Commits for Default Branch
            var defaultBranch = repository.defaultBranch.Replace("refs/heads/", "");
            var commitsResponse = await GitLibrary.GetRepositoryCommits(repository.id, defaultBranch, 1, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo);

            if (commitsResponse.IsSuccessStatusCode)
            {
                var commits = JsonConvert.DeserializeObject<Commits>(commitsResponse.Content);
                repository.defaultBranchCommits = commits;
            }

            //Adding ITPayerApplications Reviewer Policies
            foreach (var configurations in itPayerApplicationsPolicyConfigurationsReviewers.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                itPayerApplicationsPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }

            //Adding ITPayerApplications Build Policies
            foreach (var configurations in itPayerApplicationsPolicyConfigurationsBuild.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                itPayerApplicationsPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }

            //Adding ITPayerApplications Required Reviewers Policies
            foreach (var configurations in itPayerApplicationsPolicyConfigurationsRequiredReviewers.value)
            {
                if (configurations.settings == null || !configurations.settings.scope.Any(scope => scope.repositoryId != null && scope.repositoryId.Equals(repository.id)))
                {
                    continue;
                }

                repository.hasPolicies = true;
                itPayerApplicationsPolicyList.AddRange(configurations.settings.scope.Select(scope => $"{repository.name} || {scope.refName} || {configurations.type.displayName}"));
                repository.policyConfigurationsValueList.Add(configurations);
            }
        }

        var upmcappsvcsRepositoryModel = apolloRepositories.Value.Select(repository => repository.defaultBranchCommits.value != null
            ? new RepositoryCompareModel
            {
                name = repository.name,
                defaultBranch = repository.defaultBranch,
                isFork = repository.isFork,
                isDisabled = repository.isDisabled,
                LastDefaultBranchCommitsDatetime = repository.defaultBranchCommits.value.FirstOrDefault()!.committer.date,
                hasPolicies = repository.hasPolicies,
                policyConfigurationsValueList = repository.policyConfigurationsValueList
            }
            : new RepositoryCompareModel
            {
                name = repository.name,
                defaultBranch = repository.defaultBranch,
                isFork = repository.isFork,
                isDisabled = repository.isDisabled,
                LastDefaultBranchCommitsDatetime = Convert.ToDateTime(DateTime.Now.ToShortDateString()),
                hasPolicies = repository.hasPolicies,
                policyConfigurationsValueList = repository.policyConfigurationsValueList
            }).ToList();

        upmcappsvcsRepositoryModel.AddRange([.. hpUiRepositories.Value.Select(repository => repository.defaultBranchCommits.value != null
            ? new RepositoryCompareModel
            {
                name = repository.name,
                defaultBranch = repository.defaultBranch,
                isFork = repository.isFork,
                isDisabled = repository.isDisabled,
                LastDefaultBranchCommitsDatetime = repository.defaultBranchCommits.value.FirstOrDefault()!.committer.date,
                hasPolicies = repository.hasPolicies,
                policyConfigurationsValueList = repository.policyConfigurationsValueList
            }
            : new RepositoryCompareModel
            {
                name = repository.name,
                defaultBranch = repository.defaultBranch,
                isFork = repository.isFork,
                isDisabled = repository.isDisabled,
                LastDefaultBranchCommitsDatetime = Convert.ToDateTime(DateTime.Now.ToShortDateString()),
                hasPolicies = repository.hasPolicies,
                policyConfigurationsValueList = repository.policyConfigurationsValueList
            })]);

        var regEx = GeneralExtensions.RegExGenerator("-R[0-9]");

        upmcappsvcsRepositoryModel = [.. upmcappsvcsRepositoryModel
            .Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase) && !regEx.IsMatch(x.name))
            .OrderBy(x => x.name)];

        var itPayerApplicationRepositoryModel = itPayerApplicationsRepositories
            .Value
            .Select(repository => repository.defaultBranchCommits.value != null
                ? new RepositoryCompareModel
                {
                    name = repository.name,
                    defaultBranch = repository.defaultBranch,
                    isFork = repository.isFork,
                    isDisabled = repository.isDisabled,
                    LastDefaultBranchCommitsDatetime = repository.defaultBranchCommits.value.FirstOrDefault()!.committer.date,
                    hasPolicies = repository.hasPolicies,
                    policyConfigurationsValueList = repository.policyConfigurationsValueList
                }
                : new RepositoryCompareModel
                {
                    name = repository.name,
                    defaultBranch = repository.defaultBranch,
                    isFork = repository.isFork,
                    isDisabled = repository.isDisabled,
                    LastDefaultBranchCommitsDatetime = Convert.ToDateTime(DateTime.Now.ToShortDateString()),
                    hasPolicies = repository.hasPolicies,
                    policyConfigurationsValueList = repository.policyConfigurationsValueList
                })
            .ToList()
            .Where(x => !x.name.StartsWith("zz", StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.name)
            .ToList();

        //Clearing out the repo id for compare as they will be different across orgs
        foreach (var scope in from repositoryCompareModel in upmcappsvcsRepositoryModel
                              from policy in repositoryCompareModel.policyConfigurationsValueList
                              from scope in policy.settings.scope
                              select scope)
        {
            scope.repositoryId = "";
        }

        //Clearing out the repo id for compare as they will be different across orgs
        foreach (var scope in from repositoryCompareModel in itPayerApplicationRepositoryModel from policy in repositoryCompareModel.policyConfigurationsValueList from scope in policy.settings.scope select scope)
        {
            scope.repositoryId = "";
        }

        //Flat upmcappsvcs Compare
        var upmcappsvcsRepositoryBranchPoliciesFlatCompareList = new List<RepositoryBranchPoliciesFlatCompare>();

        foreach (var repo in upmcappsvcsRepositoryModel)
        {
            if (repo.policyConfigurationsValueList.Count > 0)
            {
                foreach (var policy in repo.policyConfigurationsValueList)
                {
                    if (policy.settings.scope.Length > 0)
                    {
                        upmcappsvcsRepositoryBranchPoliciesFlatCompareList.AddRange(policy.settings.scope.Select(scope => new RepositoryBranchPoliciesFlatCompare
                        {
                            RepoName = repo.name,
                            BranchPolicyDisplayName = policy.type.displayName,
                            BranchPolicyBranchName = scope.refName,
                            BranchPolicyMinimumApproverCount = policy.settings.minimumApproverCount
                        }));
                    } else
                    {
                        upmcappsvcsRepositoryBranchPoliciesFlatCompareList.Add(new RepositoryBranchPoliciesFlatCompare
                        {
                            RepoName = repo.name,
                            BranchPolicyDisplayName = policy.type.displayName,
                            BranchPolicyMinimumApproverCount = policy.settings.minimumApproverCount
                        });
                    }
                }
            } else
            {
                upmcappsvcsRepositoryBranchPoliciesFlatCompareList.Add(new RepositoryBranchPoliciesFlatCompare
                {
                    RepoName = repo.name
                });
            }
        }

        //Flat itPayerApplications Compare
        var itPayerApplicationsRepositoryBranchPoliciesFlatCompareList = new List<RepositoryBranchPoliciesFlatCompare>();

        foreach (var repo in itPayerApplicationRepositoryModel)
        {
            if (repo.policyConfigurationsValueList.Count > 0)
            {
                foreach (var policy in repo.policyConfigurationsValueList)
                {
                    if (policy.settings.scope.Length > 0)
                    {
                        itPayerApplicationsRepositoryBranchPoliciesFlatCompareList.AddRange(policy.settings.scope.Select(scope => new RepositoryBranchPoliciesFlatCompare
                        {
                            RepoName = repo.name,
                            BranchPolicyDisplayName = policy.type.displayName,
                            BranchPolicyBranchName = scope.refName,
                            BranchPolicyMinimumApproverCount = policy.settings.minimumApproverCount
                        }));
                    } else
                    {
                        itPayerApplicationsRepositoryBranchPoliciesFlatCompareList.Add(new RepositoryBranchPoliciesFlatCompare
                        {
                            RepoName = repo.name,
                            BranchPolicyDisplayName = policy.type.displayName,
                            BranchPolicyMinimumApproverCount = policy.settings.minimumApproverCount
                        });
                    }
                }
            } else
            {
                itPayerApplicationsRepositoryBranchPoliciesFlatCompareList.Add(new RepositoryBranchPoliciesFlatCompare
                {
                    RepoName = repo.name
                });
            }
        }

        //Flat Compare Branch Policies
        upmcappsvcsRepositoryBranchPoliciesFlatCompareList = [.. upmcappsvcsRepositoryBranchPoliciesFlatCompareList.OrderBy(x => x.RepoName)];

        var upmcappsvcsBranchPolicyList = upmcappsvcsRepositoryBranchPoliciesFlatCompareList
            .Select(item => $"{item.RepoName.Trim()} || PolicyName:{item.BranchPolicyDisplayName?.Trim() ?? "NONE"} || PolicyBranch:{item.BranchPolicyBranchName?.Trim() ?? "NONE"} || MinimumApprover:{item.BranchPolicyMinimumApproverCount}")
            .OrderBy(x => x)
            .ToList();

        itPayerApplicationsRepositoryBranchPoliciesFlatCompareList = [.. itPayerApplicationsRepositoryBranchPoliciesFlatCompareList.OrderBy(x => x.RepoName)];

        var itPayerApplicationsBranchPolicyList = itPayerApplicationsRepositoryBranchPoliciesFlatCompareList
            .Select(item => $"{item.RepoName.Trim()} || PolicyName:{item.BranchPolicyDisplayName?.Trim() ?? "NONE"} || PolicyBranch:{item.BranchPolicyBranchName?.Trim() ?? "NONE"} || MinimumApprover:{item.BranchPolicyMinimumApproverCount}")
            .OrderBy(x => x)
            .ToList();

        //Missing Branch Policies
        var missingBranchPolicies = upmcappsvcsBranchPolicyList
            .Where(item => itPayerApplicationsBranchPolicyList.All(item2 => item2 != item))
            .OrderBy(x => x)
            .ToList();

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("upmcappsvcs RepositoryBranchPoliciesFlat:");
        Console.WriteLine(upmcappsvcsBranchPolicyList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("upmcappsvcs", "RepositoryBranchPoliciesFlat", upmcappsvcsBranchPolicyList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("ITPayerApplications RepositoryBranchPoliciesFlat:");
        Console.WriteLine(itPayerApplicationsBranchPolicyList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("itPayerApplications", "RepositoryBranchPoliciesFlat", itPayerApplicationsBranchPolicyList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Missing BranchPolicies: Count {missingBranchPolicies.Count}");
        Console.WriteLine(missingBranchPolicies.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("missing", "RepositoryBranchPoliciesFlat", missingBranchPolicies);

        //Branch Policies
        apolloPolicyList = [.. apolloPolicyList.OrderBy(x => x)];
        itPayerApplicationsPolicyList = [.. itPayerApplicationsPolicyList.OrderBy(x => x)];

        //Missing  Policies
        var missingPolicies = apolloPolicyList.Where(item => itPayerApplicationsPolicyList.All(item2 => item2 != item)).OrderBy(x => x).ToList();

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("upmcappsvcs RepositoryPoliciesFlat:");
        Console.WriteLine(apolloPolicyList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("upmcappsvcs", "RepositoryPoliciesFlat", apolloPolicyList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("ITPayerApplications RepositoryPoliciesFlat:");
        Console.WriteLine(itPayerApplicationsPolicyList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("itPayerApplications", "RepositoryPoliciesFlat", itPayerApplicationsPolicyList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Missing Policies: Count {missingPolicies.Count}");
        Console.WriteLine(missingPolicies.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("missing", "RepositoryPoliciesFlat", missingPolicies);

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsRepositoryModel.Where(item => itPayerApplicationRepositoryModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationRepositoryModel.Where(item => upmcappsvcsRepositoryModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsRepositoryModel.Where(item => itPayerApplicationRepositoryModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationRepositoryModel.Where(item => upmcappsvcsRepositoryModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        var upmcappsvcsNotInItPayerApplicationRepoNames = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsRepoNames = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("Repos", upmcappsvcsNotInItPayerApplicationRepoNames, itPayerApplicationNotInUpmcappsvcsRepoNames, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Environments_Compare()
    {
        var upmcappsvcsEnvironmentsResponse = await PipelinesLibrary.GetAllEnvironments(1000, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var upmcappsvcsEnvironments = JsonConvert.DeserializeObject<GetAllEnvironments>(upmcappsvcsEnvironmentsResponse.Content);
        var itPayerApplicationEnvironmentsResponse = await PipelinesLibrary.GetAllEnvironments(1000, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationEnvironments = JsonConvert.DeserializeObject<GetAllEnvironments>(itPayerApplicationEnvironmentsResponse.Content);
        var upmcappsvcsEnvironmentsModel = upmcappsvcsEnvironments.value.Select(environment => new EnvironmentCompareModel
        {
            name = environment.name
        }).ToList();

        upmcappsvcsEnvironmentsModel = [.. upmcappsvcsEnvironmentsModel.Where(x => !x.name.EndsWith("releaselab", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        var itPayerApplicationEnvironmentsModel = itPayerApplicationEnvironments.value.Select(environment => new EnvironmentCompareModel
        {
            name = environment.name
        }).ToList();
        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsEnvironmentsModel.Where(item => itPayerApplicationEnvironmentsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationEnvironmentsModel.Where(item => upmcappsvcsEnvironmentsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsEnvironmentsModel.Where(item => itPayerApplicationEnvironmentsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationEnvironmentsModel.Where(item => upmcappsvcsEnvironmentsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        var upmcappsvcsNotInItPayerApplicationEnvironments = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsEnvironments = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("Environments", upmcappsvcsNotInItPayerApplicationEnvironments, itPayerApplicationNotInUpmcappsvcsEnvironments, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_AgentPool_Compare()
    {
        var apolloPoolsResponse = await DistributedTaskLibrary.GetAgentPools(DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var apolloPools = JsonConvert.DeserializeObject<Pools>(apolloPoolsResponse.Content);

        var itPayerApplicationPoolsResponse = await DistributedTaskLibrary.GetAgentPools(DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationPools = JsonConvert.DeserializeObject<Pools>(itPayerApplicationPoolsResponse.Content);

        var upmcappsvcsPoolModel = apolloPools.value.Select(pool => new PoolsCompareModel
        {
            name = pool.name
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsPoolModel = [.. upmcappsvcsPoolModel.Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        var itPayerApplicationPoolModel = itPayerApplicationPools.value.Select(pool => new PoolsCompareModel
        {
            name = pool.name
        })
            .ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsPoolModel.Where(item => itPayerApplicationPoolModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationPoolModel.Where(item => upmcappsvcsPoolModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsPoolModel.Where(item => itPayerApplicationPoolModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationPoolModel.Where(item => upmcappsvcsPoolModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        var upmcappsvcsNotInItPayerApplicationPools = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsPools = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("Pools", upmcappsvcsNotInItPayerApplicationPools, itPayerApplicationNotInUpmcappsvcsPools, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_VariableGroup_Compare()
    {
        var apolloVariableGroupsResponse = await DistributedTaskLibrary.GetVariableGroups(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloVariableGroups = JsonConvert.DeserializeObject<VariableGroups>(apolloVariableGroupsResponse.Content);
        var itPayerApplicationVariableGroupsResponse = await DistributedTaskLibrary.GetVariableGroups(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationVariableGroups = JsonConvert.DeserializeObject<VariableGroups>(itPayerApplicationVariableGroupsResponse.Content);

        var upmcappsvcsVariableGroupsModel = apolloVariableGroups.value.Select(variableGroup => new VariableGroupsCompareModel
        {
            name = variableGroup.name,
            variables = variableGroup.variables
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsVariableGroupsModel = [.. upmcappsvcsVariableGroupsModel.Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        var itPayerApplicationVariableGroupsModel = itPayerApplicationVariableGroups.value.Select(variableGroup => new VariableGroupsCompareModel
        {
            name = variableGroup.name,
            variables = variableGroup.variables
        })
            .ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsVariableGroupsModel.Where(item => itPayerApplicationVariableGroupsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationVariableGroupsModel.Where(item => upmcappsvcsVariableGroupsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsVariableGroupsModel.Where(item => itPayerApplicationVariableGroupsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationVariableGroupsModel.Where(item => upmcappsvcsVariableGroupsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        var upmcappsvcsNotInItPayerApplicationVariables = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsVariables = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("Variable-Groups", upmcappsvcsNotInItPayerApplicationVariables, itPayerApplicationNotInUpmcappsvcsVariables, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_TaskGroups_Compare()
    {
        var apolloTaskGroupsResponse = await DistributedTaskLibrary.GetTaskGroups(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloTaskGroups = JsonConvert.DeserializeObject<TaskGroups>(apolloTaskGroupsResponse.Content);

        var itPayerApplicationTaskGroupsResponse = await DistributedTaskLibrary.GetTaskGroups(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationTaskGroups = JsonConvert.DeserializeObject<TaskGroups>(itPayerApplicationTaskGroupsResponse.Content);

        var upmcappsvcsTaskGroupsModel = apolloTaskGroups.value.Select(taskGroup => new TaskGroupsCompareModel
        {
            name = taskGroup.name
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsTaskGroupsModel = [.. upmcappsvcsTaskGroupsModel.Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        var itPayerApplicationVariableGroupsModel = itPayerApplicationTaskGroups.value.Select(taskGroup => new TaskGroupsCompareModel
        {
            name = taskGroup.name
        })
            .ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsTaskGroupsModel.Where(item => itPayerApplicationVariableGroupsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationVariableGroupsModel.Where(item => upmcappsvcsTaskGroupsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsTaskGroupsModel.Where(item => itPayerApplicationVariableGroupsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationVariableGroupsModel.Where(item => upmcappsvcsTaskGroupsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        var upmcappsvcsNotInItPayerApplicationTaskGroups = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsTaskGroups = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("TaskGroups", upmcappsvcsNotInItPayerApplicationTaskGroups, itPayerApplicationNotInUpmcappsvcsTaskGroups, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);

        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Builds_Compare()
    {
        var apolloBuildsResponse = await PipelinesLibrary.GetBuilds(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloBuilds = JsonConvert.DeserializeObject<BuildPipelines>(apolloBuildsResponse.Content);

        var hpUiBuildsResponse = await PipelinesLibrary.GetBuilds(DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiBuilds = JsonConvert.DeserializeObject<BuildPipelines>(hpUiBuildsResponse.Content);

        var itPayerApplicationBuildsResponse = await PipelinesLibrary.GetBuilds(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationBuilds = JsonConvert.DeserializeObject<BuildPipelines>(itPayerApplicationBuildsResponse.Content);

        var upmcappsvcsBuildsModel = apolloBuilds.value.Select(builds => new BuildPipelinesRepoCompareModel
        {
            name = builds.name,
            id = builds.id
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsBuildsModel.AddRange([.. hpUiBuilds.value.Select(builds => new BuildPipelinesRepoCompareModel
            {
                name = builds.name,
                id = builds.id
            })
            .ToList().OrderBy(x => x.name)]);

        upmcappsvcsBuildsModel = [.. upmcappsvcsBuildsModel.Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        var itPayerApplicationBuildsModel = itPayerApplicationBuilds.value.Select(builds => new BuildPipelinesRepoCompareModel
        {
            name = builds.name,
            id = builds.id
        })
            .ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsBuildsModel.Where(item => itPayerApplicationBuildsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();

        var upmcappsvcsBuildsWithZzzRepos = new List<BuildPipelinesRepoCompareModel>();
        var upmcappsvcsBuildsWithoutZzzRepos = new List<BuildPipelinesRepoCompareModel>();

        // Looping the builds that are NOT migrated to get repo name to check if repo was ZZZ
        foreach (var build in upmcappsvcsNotInItPayerApplication)
        {
            var response = await BuildLibrary.GetBuildInformationByDefinitionId(build.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo);
            var jObject = JObject.Parse(response.Content);
            build.RepoName = jObject.SelectToken("$.fps.dataProviders.data['ms.vss-build-web.pipeline-details-data-provider'].definition.repository.name")?.ToString();
            if (!build.RepoName.IsNullOrEmpty())
            {
                if (build.RepoName!.StartsWith("zz", StringComparison.OrdinalIgnoreCase))
                {
                    upmcappsvcsBuildsWithZzzRepos.Add(build);
                } else
                {
                    upmcappsvcsBuildsWithoutZzzRepos.Add(build);
                }
            } else
            {
                upmcappsvcsBuildsWithoutZzzRepos.Add(build);
            }
        }
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Builds with ZZZ Repos in upmcappsvcs and NOT in ITPayerApplications: {upmcappsvcsBuildsWithZzzRepos.Count}");
        Console.WriteLine(upmcappsvcsBuildsWithZzzRepos.GetJsonFromModel(formatting: Formatting.None));
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Builds without ZZZ Repos in upmcappsvcs and NOT in ITPayerApplications: {upmcappsvcsBuildsWithoutZzzRepos.Count}");
        Console.WriteLine(upmcappsvcsBuildsWithoutZzzRepos.GetJsonFromModel(formatting: Formatting.None));
        Console.WriteLine();

        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationBuildsModel.Where(item => upmcappsvcsBuildsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsBuildsModel.Where(item => itPayerApplicationBuildsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationBuildsModel.Where(item => upmcappsvcsBuildsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        var upmcappsvcsNotInItPayerApplicationBuilds = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsBuilds = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        foreach (var compareModel in upmcappsvcsMatchingItPayerApplication)
        {
            compareModel.RepoName = "";
            compareModel.id = 0;
        }

        foreach (var compareModel in itPayerApplicationMatchingUpmcappsvcs)
        {
            compareModel.RepoName = "";
            compareModel.id = 0;
        }

        DisplayLogs("Builds", upmcappsvcsNotInItPayerApplicationBuilds, itPayerApplicationNotInUpmcappsvcsBuilds, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_ReleaseDefinitions_Compare()
    {
        var apolloReleaseDefinitionsResponse = await ReleaseLibrary.GetReleaseDefinitions(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloReleaseDefinitions = JsonConvert.DeserializeObject<ReleaseDefinitions>(apolloReleaseDefinitionsResponse.Content);

        var hpUiReleaseDefinitionsResponse = await ReleaseLibrary.GetReleaseDefinitions(DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiReleaseDefinitions = JsonConvert.DeserializeObject<ReleaseDefinitions>(hpUiReleaseDefinitionsResponse.Content);

        var itPayerApplicationReleaseDefinitionsResponse = await ReleaseLibrary.GetReleaseDefinitions(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationReleaseDefinitions = JsonConvert.DeserializeObject<ReleaseDefinitions>(itPayerApplicationReleaseDefinitionsResponse.Content);

        var upmcappsvcsReleaseDefinitionsModel = apolloReleaseDefinitions.value.Select(builds => new ReleaseDefinitionsCompareModel
        {
            name = builds.name
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsReleaseDefinitionsModel.AddRange([.. hpUiReleaseDefinitions.value.Select(releases => new ReleaseDefinitionsCompareModel
            {
                name = releases.name
            })
            .ToList().OrderBy(x => x.name)]);

        upmcappsvcsReleaseDefinitionsModel = [.. upmcappsvcsReleaseDefinitionsModel.Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        var itPayerApplicationReleaseDefinitionsModel = itPayerApplicationReleaseDefinitions.value.Select(releases => new ReleaseDefinitionsCompareModel
        {
            name = releases.name
        })
            .ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsReleaseDefinitionsModel.Where(item => itPayerApplicationReleaseDefinitionsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationReleaseDefinitionsModel.Where(item => upmcappsvcsReleaseDefinitionsModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsReleaseDefinitionsModel.Where(item => itPayerApplicationReleaseDefinitionsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationReleaseDefinitionsModel.Where(item => upmcappsvcsReleaseDefinitionsModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        var upmcappsvcsNotInItPayerApplicationReleaseDefinitions = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsReleaseDefinitions = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("ReleaseDefinitions", upmcappsvcsNotInItPayerApplicationReleaseDefinitions, itPayerApplicationNotInUpmcappsvcsReleaseDefinitions, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);

        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Users_Compare()
    {
        //Getting Projects from upmcappsvcs
        var upmcappsvcsProjectsResponse = await ProjectsLibrary.GetProjects(DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var upmcappsvcsProjects = JsonConvert.DeserializeObject<Projects>(upmcappsvcsProjectsResponse.Content);
        var apolloProjectId = upmcappsvcsProjects.value.First(x => x.name.Equals("Apollo")).id;
        //var hpUiProjectId = upmcappsvcsProjects.value.First(x => x.name.Equals("HealthPlaNET-UI")).id;

        //Getting Projects from ItPayerApplication
        var itPayerApplicationProjectsResponse = await ProjectsLibrary.GetProjects(DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationProjects = JsonConvert.DeserializeObject<Projects>(itPayerApplicationProjectsResponse.Content);
        var itPayerApplicationProjectId = itPayerApplicationProjects.value.First(x => x.name.Equals("IT Payer Applications")).id;

        //Apollo Descriptor and Scope
        var apolloDescriptorsResponse = await GraphLibrary.GetDescriptorsByStorageKey(apolloProjectId, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var apolloDescriptor = JsonConvert.DeserializeObject<Descriptor>(apolloDescriptorsResponse.Content);
        var apolloScope = apolloDescriptor.value;

        //ItPayerApplication Descriptor and Scope
        var itPayerApplicationDescriptorsResponse = await GraphLibrary.GetDescriptorsByStorageKey(itPayerApplicationProjectId, DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationDescriptor = JsonConvert.DeserializeObject<Descriptor>(itPayerApplicationDescriptorsResponse.Content);
        var itPayerApplicationScope = itPayerApplicationDescriptor.value;

        //Apollo Api
        var apolloUsersResponse = await GraphLibrary.GetUsers("", apolloScope, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var apolloUsers = JsonConvert.DeserializeObject<Users>(apolloUsersResponse.Content);
        var apolloContinuationToken = apolloUsersResponse.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        var apolloCount = apolloUsers.count;
        var apolloUsersList = apolloUsers.value.ToList();

        while (!apolloContinuationToken.IsNullOrEmpty())
        {
            var response = await GraphLibrary.GetUsers(apolloContinuationToken, apolloScope, DevOpsOrganization.Upmcappsvcs);
            var users = JsonConvert.DeserializeObject<Users>(response.Content);

            apolloCount += users.count;
            apolloUsersList.AddRange([.. users.value]);
            apolloContinuationToken = response.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        }
        var apolloUsersTotal = new Users
        {
            count = apolloCount,
            value = [.. apolloUsersList]
        };

        //ItPayerApplication Api
        var itPayerApplicationUsersResponse = await GraphLibrary.GetUsers("", itPayerApplicationScope, DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationUsers = JsonConvert.DeserializeObject<Users>(itPayerApplicationUsersResponse.Content);
        var itPayerApplicationContinuationToken = itPayerApplicationUsersResponse.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        var itPayerApplicationCount = itPayerApplicationUsers.count;
        var itPayerApplicationUsersList = itPayerApplicationUsers.value.ToList();

        while (!itPayerApplicationContinuationToken.IsNullOrEmpty())
        {
            var response = await GraphLibrary.GetUsers(itPayerApplicationContinuationToken, itPayerApplicationScope, DevOpsOrganization.ITPayerApplications);
            var users = JsonConvert.DeserializeObject<Users>(response.Content);
            itPayerApplicationCount += users.count;
            itPayerApplicationUsersList.AddRange([.. users.value]);
            itPayerApplicationContinuationToken = response.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        }

        var itPayerApplicationUsersTotal = new Users
        {
            count = itPayerApplicationCount,
            value = [.. itPayerApplicationUsersList]
        };
        //Compare
        var upmcappsvcsUsersModel = apolloUsersTotal.value.Select(users => new UsersCompareModel
        {
            displayName = users.displayName,
            directoryAlias = users.directoryAlias,
            domain = users.domain,
            origin = users.origin,
            subjectKind = users.subjectKind,
            principalName = users.principalName
        }).OrderBy(x => x.principalName).ToList();

        upmcappsvcsUsersModel = [.. upmcappsvcsUsersModel.Where(x => !x.displayName.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.principalName)];

        var itPayerApplicationUsersModel = itPayerApplicationUsersTotal.value.Select(users => new UsersCompareModel
        {
            displayName = users.displayName,
            directoryAlias = users.directoryAlias,
            domain = users.domain,
            origin = users.origin,
            subjectKind = users.subjectKind,
            principalName = users.principalName
        })
            .ToList().OrderBy(x => x.principalName).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsUsersModel.Where(item => itPayerApplicationUsersModel.All(item2 => item2.principalName != item.principalName)).OrderBy(x => x.principalName).ToList();

        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationUsersModel.Where(item => upmcappsvcsUsersModel.All(item2 => item2.principalName != item.principalName)).OrderBy(x => x.principalName).ToList();

        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsUsersModel.Where(item => itPayerApplicationUsersModel.Any(item2 => item2.principalName == item.principalName)).OrderBy(x => x.principalName).ToList();

        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationUsersModel.Where(item => upmcappsvcsUsersModel.Any(item2 => item2.principalName == item.principalName)).OrderBy(x => x.principalName).ToList();

        var upmcappsvcsNotInItPayerApplicationUsers = upmcappsvcsNotInItPayerApplication.Select(item => item.principalName).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsUsers = itPayerApplicationNotInUpmcappsvcs.Select(item => item.principalName).Order().ToList();

        DisplayLogs("Users", upmcappsvcsNotInItPayerApplicationUsers, itPayerApplicationNotInUpmcappsvcsUsers, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);

        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_ArtifactFeeds_Compare()
    {
        var excludedPackagesServicesCommon = new List<string>
        {
            "DataAccess",
            "DevOps",
            "GitToolWebApiTestApp",
            "UPMC",
            "Upmc.EpisodeSummary.Domain.UnitTests",
            "Upmc.ServiceBus.Common.Test",
            "Upmc.ServiceBus.RabbitMQ.Test",
            "Upmc.Services.Auditing.UnitTest",
            "Upmc.Services.GenericResponse",
            "Upmc.Services.NuGet.Version.POC",
            "Upmc.Services.NuGetCoreTemplate",
            "VS.QualityTools.UnitTestFramework"
        };
        var excludedPackagesServicesTest = new List<string>
        {
            "Upmc.Services.Greeting",
            "Upmc.ServiceBus.DependencyInjection.DotNet"
        };
        var excludedPackagesIntegrationCommon = new List<string>
        {
            "zIntegrationTests",
            "zTestDispatcher"
        };
        //Getting Packages from upmcappsvcs
        var upmcappsvcsFeedsResponse = await PackagingLibrary.GetFeedsOrganization(DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var upmcappsvcsFeeds = JsonConvert.DeserializeObject<Feeds>(upmcappsvcsFeedsResponse.Content);
        var upmcappsvcsServicesCommonFeed = upmcappsvcsFeeds.value.First(x => x.name.Equals("services-common")).id;
        var upmcappsvcsServicesTestFeed = upmcappsvcsFeeds.value.First(x => x.name.Equals("services-test-feed")).id;
        var upmcappsvcsIntegrationCommonFeed = upmcappsvcsFeeds.value.First(x => x.name.Equals("integration-common")).id;
        var upmcappsvcsUiCommonFeed = upmcappsvcsFeeds.value.First(x => x.name.Equals("ui-common")).id;
        var upmcappsvcsPackagesList = new List<PackageList>();
        var upmcappsvcsServicesCommonFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdOrganization(upmcappsvcsServicesCommonFeed, 10000, Guid.Empty, true, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);

        upmcappsvcsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(upmcappsvcsServicesCommonFeedResponse.Content),
            Feed = "ServicesCommon"
        });

        var upmcappsvcsServicesTestFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdOrganization(upmcappsvcsServicesTestFeed, 10000, Guid.Empty, true, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);

        upmcappsvcsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(upmcappsvcsServicesTestFeedResponse.Content),
            Feed = "ServicesTest"
        });

        var upmcappsvcsIntegrationCommonFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdOrganization(upmcappsvcsIntegrationCommonFeed, 10000, Guid.Empty, true, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);

        upmcappsvcsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(upmcappsvcsIntegrationCommonFeedResponse.Content),
            Feed = "IntegrationCommon"
        });

        var upmcappsvcsUiCommonFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdOrganization(upmcappsvcsUiCommonFeed, 10000, Guid.Empty, true, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);

        upmcappsvcsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(upmcappsvcsUiCommonFeedResponse.Content),
            Feed = "UiCommon"
        });

        //Getting Packages from ItPayerApplications
        var itPayerApplicationsFeedsResponse = await PackagingLibrary.GetFeedsProject(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsFeeds = JsonConvert.DeserializeObject<Feeds>(itPayerApplicationsFeedsResponse.Content);
        var itPayerApplicationsServicesCommonFeed = itPayerApplicationsFeeds.value.First(x => x.name.Equals("HTHP-services-common")).id;
        var itPayerApplicationsServicesTestFeed = itPayerApplicationsFeeds.value.First(x => x.name.Equals("HTHP-services-test-feed")).id;
        var itPayerApplicationsIntegrationCommonFeed = itPayerApplicationsFeeds.value.First(x => x.name.Equals("HTHP-integration-common")).id;
        var itPayerApplicationsUiCommonFeed = itPayerApplicationsFeeds.value.First(x => x.name.Equals("HTHP-ui-common")).id;
        var itPayerApplicationsPackagesList = new List<PackageList>();
        var itPayerApplicationsServicesCommonFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdProject(itPayerApplicationsServicesCommonFeed, 10000, Guid.Empty, true, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);

        itPayerApplicationsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(itPayerApplicationsServicesCommonFeedResponse.Content),
            Feed = "ServicesCommon"
        });

        var itPayerApplicationsServicesTestFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdProject(itPayerApplicationsServicesTestFeed, 10000, Guid.Empty, true, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);

        itPayerApplicationsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(itPayerApplicationsServicesTestFeedResponse.Content),
            Feed = "ServicesTest"
        });

        var itPayerApplicationsIntegrationCommonFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdProject(itPayerApplicationsIntegrationCommonFeed, 10000, Guid.Empty, true, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);

        itPayerApplicationsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(itPayerApplicationsIntegrationCommonFeedResponse.Content),
            Feed = "IntegrationCommon"
        });

        var itPayerApplicationsUiCommonFeedResponse = await PackagingLibrary.GetFeedPackagesByFeedIdProject(itPayerApplicationsUiCommonFeed, 10000, Guid.Empty, true, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);

        itPayerApplicationsPackagesList.Add(new PackageList
        {
            Packages = JsonConvert.DeserializeObject<Packages>(itPayerApplicationsUiCommonFeedResponse.Content),
            Feed = "UiCommon"
        });

        foreach (var upmcappsvcsPackages in upmcappsvcsPackagesList)
        {
            foreach (var itPayerApplicationsPackages in itPayerApplicationsPackagesList)
            {
                if (upmcappsvcsPackages.Feed != itPayerApplicationsPackages.Feed)
                {
                    continue;
                }

                var upmcappsvcsPackagesModel = upmcappsvcsPackages.Packages.value.Select(packages => new PackagesCompareModel
                {
                    name = packages.name,
                    versions = [.. packages.versions.Select(versions => new PackagesVersionCompare
                    {
                        isLatest = versions.isLatest,
                        isListed = versions.isListed,
                        normalizedVersion = versions.normalizedVersion,
                        storageId = versions.storageId,
                        version = versions.version,
                        directUpstreamSourceId = versions.directUpstreamSourceId
                    })]
                }).OrderBy(x => x.name).ToList();

                //Filtering the excluded packages
                upmcappsvcsPackagesModel = itPayerApplicationsPackages.Feed switch
                {
                    "ServicesCommon" => [.. upmcappsvcsPackagesModel.Where(i => !excludedPackagesServicesCommon.Any(e => i.name.Equals(e, StringComparison.OrdinalIgnoreCase)))],
                    "ServicesTest" => [.. upmcappsvcsPackagesModel.Where(i => !excludedPackagesServicesTest.Any(e => i.name.Equals(e, StringComparison.OrdinalIgnoreCase)))],
                    "IntegrationCommon" => [.. upmcappsvcsPackagesModel.Where(i => !excludedPackagesIntegrationCommon.Any(e => i.name.Equals(e, StringComparison.OrdinalIgnoreCase)))],
                    _ => upmcappsvcsPackagesModel
                };

                var itPayerApplicationsPackagesModel = itPayerApplicationsPackages
                    .Packages
                    .value
                    .Select(packages =>
                        new PackagesCompareModel
                        {
                            name = packages.name,
                            versions = [.. packages.versions.Select(versions => new PackagesVersionCompare
                            {
                                isLatest = versions.isLatest,
                                isListed = versions.isListed,
                                normalizedVersion = versions.normalizedVersion,
                                storageId = versions.storageId,
                                version = versions.version,
                                directUpstreamSourceId = versions.directUpstreamSourceId
                            })]
                        })
                    .OrderBy(x => x.name)
                    .ToList();

                //Getting all upmcappsvcs NOT in ItPayerApplication
                var upmcappsvcsNotInItPayerApplication = upmcappsvcsPackagesModel.Where(item => itPayerApplicationsPackagesModel.All(item2 => !String.Equals(item2.name, item.name, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.name).ToList();
                //Getting all ItPayerApplication NOT in upmcappsvcs
                var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationsPackagesModel.Where(item => upmcappsvcsPackagesModel.All(item2 => !String.Equals(item2.name, item.name, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.name).ToList();
                //Getting all upmcappsvcs that are in ItPayerApplication
                var upmcappsvcsMatchingItPayerApplication = upmcappsvcsPackagesModel.Where(item => itPayerApplicationsPackagesModel.Any(item2 => String.Equals(item2.name, item.name, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.name).ToList();
                //Getting all ItPayerApplication that are in upmcappsvcs
                var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationsPackagesModel.Where(item => upmcappsvcsPackagesModel.Any(item2 => String.Equals(item2.name, item.name, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.name).ToList();
                var upmcappsvcsNotInItPayerApplicationPackages = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
                var itPayerApplicationNotInUpmcappsvcsPackages = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

                DisplayLogs($"Packages-{upmcappsvcsPackages.Feed}", upmcappsvcsNotInItPayerApplicationPackages, itPayerApplicationNotInUpmcappsvcsPackages, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
                Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
                Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
            }
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Groups_Compare()
    {
        //Getting Projects from upmcappsvcs
        var upmcappsvcsProjectsResponse = await ProjectsLibrary.GetProjects(DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var upmcappsvcsProjects = JsonConvert.DeserializeObject<Projects>(upmcappsvcsProjectsResponse.Content);
        var apolloProjectId = upmcappsvcsProjects.value.First(x => x.name.Equals("Apollo")).id;
        //var hpUiProjectId = upmcappsvcsProjects.value.First(x => x.name.Equals("HealthPlaNET-UI")).id;
        //Getting Projects from ItPayerApplication
        var itPayerApplicationProjectsResponse = await ProjectsLibrary.GetProjects(DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationProjects = JsonConvert.DeserializeObject<Projects>(itPayerApplicationProjectsResponse.Content);
        var itPayerApplicationProjectId = itPayerApplicationProjects.value.First(x => x.name.Equals("IT Payer Applications")).id;
        //Apollo Descriptor and Scope
        var apolloDescriptorsResponse = await GraphLibrary.GetDescriptorsByStorageKey(apolloProjectId, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var apolloDescriptor = JsonConvert.DeserializeObject<Descriptor>(apolloDescriptorsResponse.Content);
        var apolloScope = apolloDescriptor.value;
        //ItPayerApplication Descriptor and Scope
        var itPayerApplicationDescriptorsResponse = await GraphLibrary.GetDescriptorsByStorageKey(itPayerApplicationProjectId, DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationDescriptor = JsonConvert.DeserializeObject<Descriptor>(itPayerApplicationDescriptorsResponse.Content);
        var itPayerApplicationScope = itPayerApplicationDescriptor.value;
        //Apollo Api
        var apolloGroupsResponse = await GraphLibrary.GetGroups("", apolloScope, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var apolloGroups = JsonConvert.DeserializeObject<Groups>(apolloGroupsResponse.Content);
        var apolloContinuationToken = apolloGroupsResponse.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        var apolloCount = apolloGroups.count;
        var apolloGroupsList = apolloGroups.value.ToList();

        while (!apolloContinuationToken.IsNullOrEmpty())
        {
            var response = await GraphLibrary.GetGroups(apolloContinuationToken, apolloScope, DevOpsOrganization.Upmcappsvcs);
            var groups = JsonConvert.DeserializeObject<Groups>(response.Content);

            apolloCount += groups.count;
            apolloGroupsList.AddRange([.. groups.value]);
            apolloContinuationToken = response.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        }
        var apolloGroupsTotal = new Groups
        {
            count = apolloCount,
            value = [.. apolloGroupsList]
        };
        //ItPayerApplication Api
        var itPayerApplicationGroupsResponse = await GraphLibrary.GetGroups("", itPayerApplicationScope, DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationGroups = JsonConvert.DeserializeObject<Groups>(itPayerApplicationGroupsResponse.Content);
        var itPayerApplicationContinuationToken = itPayerApplicationGroupsResponse.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        var itPayerApplicationCount = itPayerApplicationGroups.count;
        var itPayerApplicationGroupsList = itPayerApplicationGroups.value.ToList();

        while (!itPayerApplicationContinuationToken.IsNullOrEmpty())
        {
            var response = await GraphLibrary.GetGroups(itPayerApplicationContinuationToken, itPayerApplicationScope, DevOpsOrganization.ITPayerApplications);
            var groups = JsonConvert.DeserializeObject<Groups>(response.Content);
            itPayerApplicationCount += groups.count;
            itPayerApplicationGroupsList.AddRange([.. groups.value]);
            itPayerApplicationContinuationToken = response.Result.Response.Headers.FirstOrDefault(x => x.Key.Contains("ContinuationToken")).Value.ToString();
        }

        var itPayerApplicationGroupsTotal = new Groups
        {
            count = itPayerApplicationCount,
            value = [.. itPayerApplicationGroupsList]
        };

        //Get Group Members for apollo
        foreach (var group in apolloGroupsTotal.value)
        {
            var groupsMemberCompareModelList = new List<GroupsMemberCompareModel>();
            var response = await GroupEntitlementsLibrary.GetGroupEntitlementsMembers(group.originId, 10000, "", DevOpsOrganization.Upmcappsvcs);

            if (!response.IsSuccessStatusCode)
            {
                continue;
            }

            var groupMembers = JsonConvert.DeserializeObject<GroupMembers>(response.Content);
            var continuationToken = groupMembers.continuationToken;

            groupsMemberCompareModelList
                .AddRange([.. groupMembers.members.Select(member => new GroupsMemberCompareModel { groupMemberDirectoryAlias = member.user.directoryAlias ?? "", groupMemberPrincipalName = member.user.principalName ?? "" }).OrderBy(x => x.groupMemberPrincipalName)]);

            //Looping Continuation Token
            while (!continuationToken.IsNullOrEmpty())
            {
                var responseContinue = await GroupEntitlementsLibrary.GetGroupEntitlementsMembers(group.originId, 10000, continuationToken, DevOpsOrganization.Upmcappsvcs);
                var groupMembersContinue = JsonConvert.DeserializeObject<GroupMembers>(responseContinue.Content);

                continuationToken = groupMembersContinue.continuationToken;
                groupsMemberCompareModelList
                    .AddRange([.. groupMembersContinue.members.Select(member => new GroupsMemberCompareModel { groupMemberDirectoryAlias = member.user.directoryAlias ?? "", groupMemberPrincipalName = member.user.principalName ?? "" }).OrderBy(x => x.groupMemberPrincipalName)]);
            }

            group.groupsMemberCompareModelList = [.. groupsMemberCompareModelList.OrderBy(x => x.groupMemberPrincipalName)];
            group.groupMembers = groupMembers;
        }

        //Get Group Members for IT Payer Apps
        foreach (var group in itPayerApplicationGroupsTotal.value)
        {
            var groupsMemberCompareModelList = new List<GroupsMemberCompareModel>();
            var response = await GroupEntitlementsLibrary.GetGroupEntitlementsMembers(group.originId, 10000, "", DevOpsOrganization.ITPayerApplications);

            if (!response.IsSuccessStatusCode)
            {
                continue;
            }

            var groupMembers = JsonConvert.DeserializeObject<GroupMembers>(response.Content);
            var continuationToken = groupMembers.continuationToken;

            groupsMemberCompareModelList
                .AddRange([.. groupMembers.members.Select(member => new GroupsMemberCompareModel { groupMemberDirectoryAlias = member.user.directoryAlias ?? "", groupMemberPrincipalName = member.user.principalName ?? "" }).OrderBy(x => x.groupMemberPrincipalName)]);

            //Looping Continuation Token
            while (!continuationToken.IsNullOrEmpty())
            {
                var responseContinue = await GroupEntitlementsLibrary.GetGroupEntitlementsMembers(group.originId, 10000, continuationToken, DevOpsOrganization.ITPayerApplications);
                var groupMembersContinue = JsonConvert.DeserializeObject<GroupMembers>(responseContinue.Content);

                continuationToken = groupMembersContinue.continuationToken;
                groupsMemberCompareModelList
                    .AddRange([.. groupMembersContinue.members.Select(member => new GroupsMemberCompareModel { groupMemberDirectoryAlias = member.user.directoryAlias ?? "", groupMemberPrincipalName = member.user.principalName ?? "" }).OrderBy(x => x.groupMemberPrincipalName)]);
            }
            group.groupsMemberCompareModelList = [.. groupsMemberCompareModelList.OrderBy(x => x.groupMemberPrincipalName)];
            group.groupMembers = groupMembers;
        }

        //Compare
        var upmcappsvcsGroupsModel = apolloGroupsTotal.value.Select(groups => new GroupsCompareModel
        {
            displayName = groups.displayName,
            origin = groups.origin,
            groupsMemberCompareModelList = groups.groupsMemberCompareModelList
        }).OrderBy(x => x.displayName).ToList();

        upmcappsvcsGroupsModel = [.. upmcappsvcsGroupsModel.Where(x => !x.displayName.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.displayName)];

        var itPayerApplicationGroupsModel = itPayerApplicationGroupsTotal.value.Select(groups => new GroupsCompareModel
        {
            displayName = groups.displayName,
            origin = groups.origin,
            groupsMemberCompareModelList = groups.groupsMemberCompareModelList
        })
            .ToList().OrderBy(x => x.displayName).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsGroupsModel.Where(item => itPayerApplicationGroupsModel.All(item2 => item2.displayName != item.displayName)).OrderBy(x => x.displayName).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationGroupsModel.Where(item => upmcappsvcsGroupsModel.All(item2 => item2.displayName != item.displayName)).OrderBy(x => x.displayName).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsGroupsModel.Where(item => itPayerApplicationGroupsModel.Any(item2 => item2.displayName == item.displayName)).OrderBy(x => x.displayName).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationGroupsModel.Where(item => upmcappsvcsGroupsModel.Any(item2 => item2.displayName == item.displayName)).OrderBy(x => x.displayName).ToList();
        var upmcappsvcsNotInItPayerApplicationGroups = upmcappsvcsNotInItPayerApplication.Select(item => item.displayName).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsGroups = itPayerApplicationNotInUpmcappsvcs.Select(item => item.displayName).Order().ToList();
        //Getting all group and members matching
        var upmcappsvcsMemberList = new List<string>();

        foreach (var upmcappsvcsGroups in upmcappsvcsMatchingItPayerApplication)
        {
            if (upmcappsvcsGroups.groupsMemberCompareModelList is not null)
            {
                upmcappsvcsMemberList.AddRange(upmcappsvcsGroups.groupsMemberCompareModelList.Select(member => $"Group: {upmcappsvcsGroups.displayName} - {member.groupMemberPrincipalName}"));
            } else
            {
                upmcappsvcsMemberList.Add($"Group: {upmcappsvcsGroups.displayName} - has no members");
            }
        }

        var itPayerApplicationsMemberList = new List<string>();

        foreach (var itPayerApplicationsGroups in itPayerApplicationMatchingUpmcappsvcs)
        {
            if (itPayerApplicationsGroups.groupsMemberCompareModelList is not null)
            {
                itPayerApplicationsMemberList.AddRange(itPayerApplicationsGroups.groupsMemberCompareModelList.Select(member => $"Group: {itPayerApplicationsGroups.displayName} - {member.groupMemberPrincipalName}"));
            } else
            {
                itPayerApplicationsMemberList.Add($"Group: {itPayerApplicationsGroups.displayName} - has no members");
            }
        }
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("upmcappsvcs GroupMembers:");
        Console.WriteLine(upmcappsvcsMemberList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("upmcappsvcs", "GroupMembers", upmcappsvcsMemberList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("ITPayerApplications GroupMembers:");
        Console.WriteLine(itPayerApplicationsMemberList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("itPayerApplications", "GroupMembers", itPayerApplicationsMemberList);

        //Getting all group and members NOT matching
        var upmcappsvcsMemberListNotMatching = new List<string>();

        foreach (var upmcappsvcsGroups in upmcappsvcsNotInItPayerApplication)
        {
            if (upmcappsvcsGroups.groupsMemberCompareModelList != null)
            {
                upmcappsvcsMemberListNotMatching.AddRange(upmcappsvcsGroups.groupsMemberCompareModelList.Select(member => $"Group: {upmcappsvcsGroups.displayName} - {member.groupMemberPrincipalName}"));
            } else
            {
                upmcappsvcsMemberListNotMatching.Add($"Group: {upmcappsvcsGroups.displayName} - has no members");
            }
        }

        var itPayerApplicationsMemberListNotMatching = new List<string>();

        foreach (var itPayerApplicationsGroups in itPayerApplicationNotInUpmcappsvcs)
        {
            if (itPayerApplicationsGroups.groupsMemberCompareModelList != null)
            {
                itPayerApplicationsMemberListNotMatching.AddRange(itPayerApplicationsGroups.groupsMemberCompareModelList.Select(member => $"Group: {itPayerApplicationsGroups.displayName} - {member.groupMemberPrincipalName}"));
            } else
            {
                itPayerApplicationsMemberListNotMatching.Add($"Group: {itPayerApplicationsGroups.displayName} - has no members");
            }
        }

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("upmcappsvcs NOT MATCHING GroupMembers:");
        Console.WriteLine(upmcappsvcsMemberListNotMatching.GetJsonFromModel(formatting: Formatting.None));

        SaveJsonFile("upmcappsvcs-not-matching", "GroupMembers", upmcappsvcsMemberListNotMatching);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("ITPayerApplications NOT MATCHING GroupMembers:");
        Console.WriteLine(itPayerApplicationsMemberListNotMatching.GetJsonFromModel(formatting: Formatting.None));

        SaveJsonFile("itPayerApplications-not-matching", "GroupMembers", itPayerApplicationsMemberListNotMatching);
        DisplayLogs("Groups", upmcappsvcsNotInItPayerApplicationGroups, itPayerApplicationNotInUpmcappsvcsGroups, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Teams_Dashboards_Widgets_Compare()
    {
        //Getting Projects from upmcappsvcs
        var upmcappsvcsProjectsResponse = await ProjectsLibrary.GetProjects(DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var upmcappsvcsProjects = JsonConvert.DeserializeObject<Projects>(upmcappsvcsProjectsResponse.Content);
        var apolloProjectId = upmcappsvcsProjects.value.First(x => x.name.Equals("Apollo")).id;
        var hpUiProjectId = upmcappsvcsProjects.value.First(x => x.name.Equals("HealthPlaNET-UI")).id;
        //Getting Teams from ItPayerApplication
        var itPayerApplicationProjectsResponse = await ProjectsLibrary.GetProjects(DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationProjects = JsonConvert.DeserializeObject<Projects>(itPayerApplicationProjectsResponse.Content);
        var itPayerApplicationProjectId = itPayerApplicationProjects.value.First(x => x.name.Equals("IT Payer Applications")).id;
        var apolloTeamsResponse = await ProjectsLibrary.GetTeamsByProject(apolloProjectId, 500, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var apolloTeams = JsonConvert.DeserializeObject<Teams>(apolloTeamsResponse.Content);
        var hpUiTeamsResponse = await ProjectsLibrary.GetTeamsByProject(hpUiProjectId, 500, DevOpsOrganization.Upmcappsvcs, displayUrlLogging: true);
        var hpUiTeams = JsonConvert.DeserializeObject<Teams>(hpUiTeamsResponse.Content);
        var itPayerApplicationTeamsResponse = await ProjectsLibrary.GetTeamsByProject(itPayerApplicationProjectId, 500, DevOpsOrganization.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationTeams = JsonConvert.DeserializeObject<Teams>(itPayerApplicationTeamsResponse.Content);
        var apolloTeamsDashboardsFlatCompareModel = new List<TeamsDashboardsFlatCompareModel>();
        var apolloTeamsDashboardsWidgetsFlatCompareModel = new List<TeamsDashboardsWidgetsFlatCompareModel>();

        await apolloTeams
            .value
            .ToList()
            .ForEachAsync(async team =>
            {
                var dashboardsResponse = await DashboardLibrary.GetDashboardsByTeam(team.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo);
                var dashboards = JsonConvert.DeserializeObject<Dashboards>(dashboardsResponse.Content);

                await dashboards
                    .value
                    .ToList()
                    .ForEachAsync(async dashboard =>
                    {
                        var widgetsResponse = await DashboardLibrary.GetDashboardsWidgetsByTeam(team.id, dashboard.id,
                            DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo);
                        var widgets = JsonConvert.DeserializeObject<Widgets>(widgetsResponse.Content);

                        dashboard
                            .WidgetsCompareModel = [.. widgets.value.Select(widget => new WidgetsCompareModel { WidgetName = widget.name, typeId = widget.typeId }).OrderBy(x => x.WidgetName)];

                        apolloTeamsDashboardsFlatCompareModel.Add(new TeamsDashboardsFlatCompareModel
                        {
                            TeamName = team.name,
                            DashboardName = dashboard.name
                        });

                        apolloTeamsDashboardsWidgetsFlatCompareModel.AddRange(widgets.value.Select(widget =>
                            new TeamsDashboardsWidgetsFlatCompareModel
                            {
                                TeamName = team.name,
                                DashboardName = dashboard.name,
                                WidgetName = widget.name,
                                WidgetType = widget.typeId
                            }));
                    });

                team.Dashboards = [.. dashboards.value.Select(dashboard => new DashboardsCompareModel { DashboardName = dashboard.name.Trim(), Widgets = dashboard.WidgetsCompareModel, WidgetsCount = dashboard.WidgetsCompareModel.Count }).OrderBy(x => x.DashboardName)];
            });

        await hpUiTeams
            .value
            .ToList()
            .ForEachAsync(async team =>
            {
                var dashboardsResponse = await DashboardLibrary.GetDashboardsByTeam(team.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI);
                var dashboards = JsonConvert.DeserializeObject<Dashboards>(dashboardsResponse.Content);

                await dashboards
                    .value
                    .ToList()
                    .ForEachAsync(async dashboard =>
                    {
                        var widgetsResponse = await DashboardLibrary.GetDashboardsWidgetsByTeam(team.id, dashboard.id,
                            DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI);
                        var widgets = JsonConvert.DeserializeObject<Widgets>(widgetsResponse.Content);
                        dashboard.WidgetsCompareModel = [.. widgets.value.Select(widget => new WidgetsCompareModel { WidgetName = widget.name, typeId = widget.typeId }).OrderBy(x => x.WidgetName)];

                        apolloTeamsDashboardsFlatCompareModel.Add(new TeamsDashboardsFlatCompareModel
                        {
                            TeamName = team.name,
                            DashboardName = dashboard.name
                        });

                        apolloTeamsDashboardsWidgetsFlatCompareModel.AddRange(widgets.value.Select(widget =>
                            new TeamsDashboardsWidgetsFlatCompareModel
                            {
                                TeamName = team.name,
                                DashboardName = dashboard.name,
                                WidgetName = widget.name,
                                WidgetType = widget.typeId
                            }));
                    });

                team.Dashboards = [.. dashboards.value.Select(dashboard => new DashboardsCompareModel { DashboardName = dashboard.name.Trim(), Widgets = dashboard.WidgetsCompareModel, WidgetsCount = dashboard.WidgetsCompareModel.Count }).OrderBy(x => x.DashboardName)];
            });

        var itPayerApplicationsTeamsDashboardsFlatCompareModel = new List<TeamsDashboardsFlatCompareModel>();
        var itPayerApplicationsTeamsDashboardsWidgetsFlatCompareModel = new List<TeamsDashboardsWidgetsFlatCompareModel>();

        await itPayerApplicationTeams
            .value
            .ToList()
            .ForEachAsync(async team =>
            {
                var dashboardsResponse = await DashboardLibrary.GetDashboardsByTeam(team.id, DevOpsOrganization.ITPayerApplications, DevOpsProject.ITPayerApplications);
                var dashboards = JsonConvert.DeserializeObject<Dashboards>(dashboardsResponse.Content);

                await dashboards
                    .value
                    .ToList()
                    .ForEachAsync(async dashboard =>
                    {
                        var widgetsResponse = await DashboardLibrary.GetDashboardsWidgetsByTeam(team.id, dashboard.id,
                            DevOpsOrganization.ITPayerApplications, DevOpsProject.ITPayerApplications);
                        var widgets = JsonConvert.DeserializeObject<Widgets>(widgetsResponse.Content);
                        dashboard.WidgetsCompareModel = [.. widgets.value.Select(widget => new WidgetsCompareModel { WidgetName = widget.name, typeId = widget.typeId }).OrderBy(x => x.WidgetName)];

                        itPayerApplicationsTeamsDashboardsFlatCompareModel.Add(new TeamsDashboardsFlatCompareModel
                        {
                            TeamName = team.name,
                            DashboardName = dashboard.name
                        });

                        itPayerApplicationsTeamsDashboardsWidgetsFlatCompareModel.AddRange(widgets.value.Select(widget =>
                            new TeamsDashboardsWidgetsFlatCompareModel
                            {
                                TeamName = team.name,
                                DashboardName = dashboard.name,
                                WidgetName = widget.name,
                                WidgetType = widget.typeId
                            }));
                    });

                team.Dashboards = [.. dashboards.value.Select(dashboard => new DashboardsCompareModel { DashboardName = dashboard.name.Trim(), Widgets = dashboard.WidgetsCompareModel, WidgetsCount = dashboard.WidgetsCompareModel.Count }).OrderBy(x => x.DashboardName)];
            });

        //Flat Compare Dashboards
        apolloTeamsDashboardsFlatCompareModel = [.. apolloTeamsDashboardsFlatCompareModel.OrderBy(x => x.TeamName)];

        var upmcappsvcsDashboardsList = apolloTeamsDashboardsFlatCompareModel.Select(item => $"{item.TeamName.Trim()}-DashboardName:{item.DashboardName.Trim()}").OrderBy(x => x).ToList();

        itPayerApplicationsTeamsDashboardsFlatCompareModel = [.. itPayerApplicationsTeamsDashboardsFlatCompareModel.OrderBy(x => x.TeamName)];

        var itPayerApplicationsDashboardsList = itPayerApplicationsTeamsDashboardsFlatCompareModel.Select(item => $"{item.TeamName.Trim()}-DashboardName:{item.DashboardName.Trim()}").OrderBy(x => x).ToList();

        //Missing Dashboards
        var missingDashboards = upmcappsvcsDashboardsList.Where(item => itPayerApplicationsDashboardsList.All(item2 => item2 != item)).OrderBy(x => x).ToList();

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("upmcappsvcs TeamsDashboardsFlat:");
        Console.WriteLine(upmcappsvcsDashboardsList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("upmcappsvcs", "TeamsDashboardsFlat", upmcappsvcsDashboardsList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("ITPayerApplications TeamsDashboardsFlat:");
        Console.WriteLine(itPayerApplicationsDashboardsList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("itPayerApplications", "TeamsDashboardsFlat", itPayerApplicationsDashboardsList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Missing Dashboards: Count {missingDashboards.Count}");
        Console.WriteLine(missingDashboards.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("missing", "TeamsDashboardsFlat", missingDashboards);

        //Flat Compare widgets
        apolloTeamsDashboardsWidgetsFlatCompareModel = [.. apolloTeamsDashboardsWidgetsFlatCompareModel.OrderBy(x => x.TeamName)];
        var upmcappsvcsWidgetsList = apolloTeamsDashboardsWidgetsFlatCompareModel.Select(item => $"{item.TeamName.Trim()}-DashboardName:{item.DashboardName.Trim()}-WidgetName:{item.WidgetName.Trim()}-WidgetType:{item.WidgetType?.Trim()}").OrderBy(x => x).ToList();

        itPayerApplicationsTeamsDashboardsWidgetsFlatCompareModel = [.. itPayerApplicationsTeamsDashboardsWidgetsFlatCompareModel.OrderBy(x => x.TeamName)];
        var itPayerApplicationsWidgetsList = itPayerApplicationsTeamsDashboardsWidgetsFlatCompareModel.Select(item => $"{item.TeamName.Trim()}-DashboardName:{item.DashboardName.Trim()}-WidgetName:{item.WidgetName.Trim()}-WidgetType:{item.WidgetType?.Trim()}").OrderBy(x => x).ToList();

        //Missing Dashboards and Widgets
        var missingDashboardsWidgets = upmcappsvcsWidgetsList.Where(item => itPayerApplicationsWidgetsList.All(item2 => item2 != item)).OrderBy(x => x).ToList();

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("upmcappsvcs TeamsDashboardsWidgetsFlat:");
        Console.WriteLine(upmcappsvcsWidgetsList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("upmcappsvcs", "TeamsDashboardsWidgetsFlat", upmcappsvcsWidgetsList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine("ITPayerApplications TeamsDashboardsWidgetsFlat:");
        Console.WriteLine(itPayerApplicationsWidgetsList.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("itPayerApplications", "TeamsDashboardsWidgetsFlat", itPayerApplicationsWidgetsList);

        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Missing Widgets: Count {missingDashboardsWidgets.Count}");
        Console.WriteLine(missingDashboardsWidgets.GetJsonFromModel(formatting: Formatting.None));
        SaveJsonFile("missing", "TeamsDashboardsWidgetsFlat", missingDashboardsWidgets);

        //Teams Dashboards Widgets Compare
        var upmcappsvcsTeamsModel = apolloTeams.value.Select(teams => new TeamsDashboardsCompareModel
        {
            TeamName = teams.name,
            Dashboards = teams.Dashboards,
            DashboardCount = teams.Dashboards.Count
        }).OrderBy(x => x.TeamName).ToList();

        upmcappsvcsTeamsModel.AddRange([.. hpUiTeams
            .value
            .Select(teams => new TeamsDashboardsCompareModel
            {
                TeamName = teams.name,
                Dashboards = teams.Dashboards,
                DashboardCount = teams.Dashboards.Count
            })
            .ToList()
            .OrderBy(x => x.TeamName)
        ]);
        upmcappsvcsTeamsModel = [.. upmcappsvcsTeamsModel.Where(x => !x.TeamName.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.TeamName)];

        var itPayerApplicationTeamsModel = itPayerApplicationTeams.value.Select(teams => new TeamsDashboardsCompareModel
        {
            TeamName = teams.name,
            Dashboards = teams.Dashboards,
            DashboardCount = teams.Dashboards.Count
        })
            .ToList().OrderBy(x => x.TeamName).ToList();

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsTeamsModel.Where(item => itPayerApplicationTeamsModel.All(item2 => item2.TeamName != item.TeamName)).ToList().OrderBy(x => x.TeamName).ToList();

        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationTeamsModel.Where(item => upmcappsvcsTeamsModel.All(item2 => item2.TeamName != item.TeamName)).ToList().OrderBy(x => x.TeamName).ToList();

        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsTeamsModel.Where(item => itPayerApplicationTeamsModel.Any(item2 => item2.TeamName == item.TeamName)).ToList().OrderBy(x => x.TeamName).ToList();

        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationTeamsModel.Where(item => upmcappsvcsTeamsModel.Any(item2 => item2.TeamName == item.TeamName)).ToList().OrderBy(x => x.TeamName).ToList();

        var upmcappsvcsNotInItPayerApplicationTeams = upmcappsvcsNotInItPayerApplication.Select(item => item.TeamName).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsTeams = itPayerApplicationNotInUpmcappsvcs.Select(item => item.TeamName).Order().ToList();

        DisplayLogs("TeamsDashboardsWidgets", upmcappsvcsNotInItPayerApplicationTeams, itPayerApplicationNotInUpmcappsvcsTeams, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);

        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_SharedQueries_Compare()
    {
        var apolloSharedQueriesResponse = await WitLibrary.GetQueries("minimal", 2, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloSharedQueries = JsonConvert.DeserializeObject<SharedQueries>(apolloSharedQueriesResponse.Content);
        var itPayerApplicationSharedQueriesResponse = await WitLibrary.GetQueries("minimal", 2, DevOpsOrganization.ITPayerApplications, DevOpsProject.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationSharedQueries = JsonConvert.DeserializeObject<SharedQueries>(itPayerApplicationSharedQueriesResponse.Content);
        var upmcappsvcsSharedQueriesModel = apolloSharedQueries.value.Select(query => new SharedQueriesCompareModel
        {
            id = query.id,
            name = query.name,
            path = query.path,
            children = query.children?.ToList().OrderBy(y => y.name).ToList()
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsSharedQueriesModel = [.. upmcappsvcsSharedQueriesModel.Where(x => x.name.Equals("Shared Queries", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        //upmcappsvcs flat compare
        var upmcappsvcsSharedQueriesFlatCompareModelList = new List<SharedQueriesFlatCompareModel>();

        foreach (var query in upmcappsvcsSharedQueriesModel.FirstOrDefault()!.children)
        {
            if (query.hasChildren)
            {
                SortQueriesChildHierarchy(query, upmcappsvcsSharedQueriesFlatCompareModelList);
            } else
            {
                upmcappsvcsSharedQueriesFlatCompareModelList.Add(new SharedQueriesFlatCompareModel
                {
                    id = query.id,
                    name = query.name,
                    path = query.path,
                    isFolder = query.isFolder,
                    wiql = query.wiql,
                    hasChildren = query.hasChildren,
                });
            }
        }
        upmcappsvcsSharedQueriesFlatCompareModelList = [.. upmcappsvcsSharedQueriesFlatCompareModelList.OrderBy(x => x.name)];

        var itPayerApplicationSharedQueriesModel = itPayerApplicationSharedQueries.value.Select(query => new SharedQueriesCompareModel
        {
            id = query.id,
            name = query.name,
            path = query.path,
            children = query.children?.ToList().OrderBy(y => y.name).ToList()
        }).OrderBy(x => x.name).ToList();
        itPayerApplicationSharedQueriesModel = [.. itPayerApplicationSharedQueriesModel.Where(x => x.name.Equals("Shared Queries", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        //itPayerApplications flat compare
        var itPayerApplicationsSharedQueriesFlatCompareModelList = new List<SharedQueriesFlatCompareModel>();

        foreach (var query in itPayerApplicationSharedQueriesModel.FirstOrDefault()!.children)
        {
            if (query.hasChildren)
            {
                SortQueriesChildHierarchy(query, itPayerApplicationsSharedQueriesFlatCompareModelList);
            } else
            {
                itPayerApplicationsSharedQueriesFlatCompareModelList.Add(new SharedQueriesFlatCompareModel
                {
                    id = query.id,
                    name = query.name,
                    path = query.path,
                    isFolder = query.isFolder,
                    wiql = query.wiql,
                    hasChildren = query.hasChildren,
                });
            }
        }
        itPayerApplicationsSharedQueriesFlatCompareModelList = [.. itPayerApplicationsSharedQueriesFlatCompareModelList.OrderBy(x => x.name)];

        //Getting Flat Folders
        var upmcappsvcsFlatFolders = upmcappsvcsSharedQueriesFlatCompareModelList.Where(x => x.isFolder).OrderBy(x => x.name).ToList();
        var itPayerApplicationsFlatFolders = itPayerApplicationsSharedQueriesFlatCompareModelList.Where(x => x.isFolder).OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplicationsFlatFolders = upmcappsvcsFlatFolders.Where(item => itPayerApplicationsFlatFolders.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcsFlatFolders = itPayerApplicationsFlatFolders.Where(item => upmcappsvcsFlatFolders.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplicationFlatFolders = upmcappsvcsFlatFolders.Where(item => itPayerApplicationsFlatFolders.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcsFlatFolders = itPayerApplicationsFlatFolders.Where(item => upmcappsvcsFlatFolders.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        SaveJsonFile("missing", "SharedQueriesFlatFolders", upmcappsvcsNotInItPayerApplicationsFlatFolders);
        DisplayLogs("SharedQueriesFlatFolders", upmcappsvcsNotInItPayerApplicationsFlatFolders, itPayerApplicationNotInUpmcappsvcsFlatFolders, upmcappsvcsMatchingItPayerApplicationFlatFolders, itPayerApplicationMatchingUpmcappsvcsFlatFolders);
        Verify(upmcappsvcsMatchingItPayerApplicationFlatFolders.Count).Equals(itPayerApplicationMatchingUpmcappsvcsFlatFolders.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplicationFlatFolders).Equals(itPayerApplicationMatchingUpmcappsvcsFlatFolders, "Verify Models", formatting: Formatting.None);

        //Getting Flat Queries
        var upmcappsvcsFlatQueries = upmcappsvcsSharedQueriesFlatCompareModelList.Where(x => x.isFolder == false).OrderBy(x => x.name).ToList();
        var itPayerApplicationsFlatQueries = itPayerApplicationsSharedQueriesFlatCompareModelList.Where(x => x.isFolder == false).OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplicationsFlatQueries = upmcappsvcsFlatQueries.Where(item => itPayerApplicationsFlatQueries.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcsFlatQueries = itPayerApplicationsFlatQueries.Where(item => upmcappsvcsFlatQueries.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplicationFlatQueries = upmcappsvcsFlatQueries.Where(item => itPayerApplicationsFlatQueries.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcsFlatQueries = itPayerApplicationsFlatQueries.Where(item => upmcappsvcsFlatQueries.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();

        SaveJsonFile("missing", "SharedQueriesFlatQueries", upmcappsvcsNotInItPayerApplicationsFlatQueries);
        DisplayLogs("SharedQueriesFlatQueries", upmcappsvcsNotInItPayerApplicationsFlatQueries, itPayerApplicationNotInUpmcappsvcsFlatQueries, upmcappsvcsMatchingItPayerApplicationFlatQueries, itPayerApplicationMatchingUpmcappsvcsFlatQueries);
        Verify(upmcappsvcsMatchingItPayerApplicationFlatQueries.Count).Equals(itPayerApplicationMatchingUpmcappsvcsFlatQueries.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplicationFlatQueries).Equals(itPayerApplicationMatchingUpmcappsvcsFlatQueries, "Verify Models", formatting: Formatting.None);

        var upmcappsvcsSharedQueriesChildrenModel = upmcappsvcsSharedQueriesModel.FirstOrDefault()?.children;
        var itPayerApplicationSharedQueriesChildrenModel = itPayerApplicationSharedQueriesModel.FirstOrDefault()?.children;

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsSharedQueriesChildrenModel!.Where(item => itPayerApplicationSharedQueriesChildrenModel!.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationSharedQueriesChildrenModel!.Where(item => upmcappsvcsSharedQueriesChildrenModel.All(item2 => item2.name != item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsSharedQueriesChildrenModel.Where(item => itPayerApplicationSharedQueriesChildrenModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationSharedQueriesChildrenModel.Where(item => upmcappsvcsSharedQueriesChildrenModel.Any(item2 => item2.name == item.name)).ToList().OrderBy(x => x.name).ToList();
        var upmcappsvcsNotInItPayerApplicationSharedQueries = upmcappsvcsNotInItPayerApplication.Select(item => item.name).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsSharedQueries = itPayerApplicationNotInUpmcappsvcs.Select(item => item.name).Order().ToList();

        DisplayLogs("SharedQueries", upmcappsvcsNotInItPayerApplicationSharedQueries, itPayerApplicationNotInUpmcappsvcsSharedQueries, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Areas_Iterations_Compare()
    {
        var apolloClassificationNodesList = new List<ClassificationNodes>();
        //Areas
        var apolloAreasResponse = await WitLibrary.GetClassificationNodesByStructureGroup("Areas", 100, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloAreas = JsonConvert.DeserializeObject<ClassificationNodes>(apolloAreasResponse.Content);

        apolloClassificationNodesList.Add(apolloAreas);

        //Iterations
        var apolloIterationsResponse = await WitLibrary.GetClassificationNodesByStructureGroup("Iterations", 100, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloIterations = JsonConvert.DeserializeObject<ClassificationNodes>(apolloIterationsResponse.Content);

        apolloClassificationNodesList.Add(apolloIterations);

        var itPayerApplicationsClassificationNodesList = new List<ClassificationNodes>();
        //Areas
        var itPayerApplicationsAreasResponse = await WitLibrary.GetClassificationNodesByStructureGroup("Areas", 100, DevOpsOrganization.ITPayerApplications, DevOpsProject.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationsAreas = JsonConvert.DeserializeObject<ClassificationNodes>(itPayerApplicationsAreasResponse.Content);

        itPayerApplicationsClassificationNodesList.Add(itPayerApplicationsAreas);

        //Iterations
        var itPayerApplicationsIterationsResponse = await WitLibrary.GetClassificationNodesByStructureGroup("Iterations", 100, DevOpsOrganization.ITPayerApplications, DevOpsProject.ITPayerApplications, displayUrlLogging: true);
        var itPayerApplicationsIterations = JsonConvert.DeserializeObject<ClassificationNodes>(itPayerApplicationsIterationsResponse.Content);

        itPayerApplicationsClassificationNodesList.Add(itPayerApplicationsIterations);

        var upmcappsvcsClassificationNodesModel = apolloClassificationNodesList.Select(node => new AreasIterationsCompareModel
        {
            name = node.name,
            path = node.path.Replace("\\Apollo", "\\IT Payer Applications"),
            structureType = node.structureType,
            hasChildren = node.hasChildren,
            children = node.children?.ToList().OrderBy(y => y.name).ToList()
        }).OrderBy(x => x.name).ToList();

        upmcappsvcsClassificationNodesModel = [.. upmcappsvcsClassificationNodesModel.Where(x => !x.name.StartsWith("zz", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => x.name)];

        //upmcappsvcs flat compare
        var upmcappsvcsAreasIterationsFlatCompareModelList = new List<AreasIterationsFlatCompareModel>();

        foreach (var query in upmcappsvcsClassificationNodesModel)
        {
            if (query.hasChildren)
            {
                foreach (var child in query.children)
                {
                    SortClassificationNodesChildHierarchy(child, upmcappsvcsAreasIterationsFlatCompareModelList);
                }
            } else
            {
                upmcappsvcsAreasIterationsFlatCompareModelList.Add(new AreasIterationsFlatCompareModel
                {
                    name = query.name,
                    path = query.path.Replace("\\Apollo", "\\IT Payer Applications"),
                    structureType = query.structureType,
                    hasChildren = query.hasChildren,
                });
            }
        }
        upmcappsvcsAreasIterationsFlatCompareModelList = [.. upmcappsvcsAreasIterationsFlatCompareModelList.OrderBy(x => x.name)];

        //IT Payer Applications
        var itPayerApplicationsClassificationNodesModel = itPayerApplicationsClassificationNodesList.Select(node => new AreasIterationsCompareModel
        {
            name = node.name,
            path = node.path,
            structureType = node.structureType,
            hasChildren = node.hasChildren,
            children = node.children?.ToList().OrderBy(y => y.name).ToList()
        }).OrderBy(x => x.name).ToList();

        //itPayerApplications flat compare
        var itPayerApplicationsAreasIterationsFlatCompareModelList = new List<AreasIterationsFlatCompareModel>();

        foreach (var query in itPayerApplicationsClassificationNodesModel)
        {
            if (query.hasChildren)
            {
                foreach (var child in query.children)
                {
                    SortClassificationNodesChildHierarchy(child, itPayerApplicationsAreasIterationsFlatCompareModelList);
                }
            } else
            {
                itPayerApplicationsAreasIterationsFlatCompareModelList.Add(new AreasIterationsFlatCompareModel
                {
                    name = query.name,
                    path = query.path,
                    structureType = query.structureType,
                    hasChildren = query.hasChildren,
                });
            }
        }
        itPayerApplicationsAreasIterationsFlatCompareModelList = [.. itPayerApplicationsAreasIterationsFlatCompareModelList.OrderBy(x => x.name)];

        //Flat Areas
        var upmcappsvcsFlatAreas = upmcappsvcsAreasIterationsFlatCompareModelList.Where(x => x.structureType.Equals("area")).OrderBy(x => x.path).ToList();
        var itPayerApplicationsFlatAreas = itPayerApplicationsAreasIterationsFlatCompareModelList.Where(x => x.structureType.Equals("area")).OrderBy(x => x.path).ToList();
        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplicationsFlatAreas = upmcappsvcsFlatAreas.Where(item => itPayerApplicationsFlatAreas.All(item2 => !String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcsFlatAreas = itPayerApplicationsFlatAreas.Where(item => upmcappsvcsFlatAreas.All(item2 => !String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplicationFlatAreas = upmcappsvcsFlatAreas.Where(item => itPayerApplicationsFlatAreas.Any(item2 => String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcsFlatAreas = itPayerApplicationsFlatAreas.Where(item => upmcappsvcsFlatAreas.Any(item2 => String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();

        SaveJsonFile("upmcappsvcs-not-matching", "AreasIterationsFlatAreas", upmcappsvcsNotInItPayerApplicationsFlatAreas);
        DisplayLogs("AreasIterationsFlatAreas", upmcappsvcsNotInItPayerApplicationsFlatAreas, itPayerApplicationNotInUpmcappsvcsFlatAreas, upmcappsvcsMatchingItPayerApplicationFlatAreas, itPayerApplicationMatchingUpmcappsvcsFlatAreas);
        Verify(upmcappsvcsMatchingItPayerApplicationFlatAreas.Count).Equals(itPayerApplicationMatchingUpmcappsvcsFlatAreas.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplicationFlatAreas).Equals(itPayerApplicationMatchingUpmcappsvcsFlatAreas, "Verify Models", formatting: Formatting.None);

        //Flat Iterations
        var upmcappsvcsFlatIterations = upmcappsvcsAreasIterationsFlatCompareModelList.Where(x => x.structureType.Equals("iteration")).OrderBy(x => x.path).ToList();
        var itPayerApplicationsFlatIterations = itPayerApplicationsAreasIterationsFlatCompareModelList.Where(x => x.structureType.Equals("iteration")).OrderBy(x => x.path).ToList();
        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplicationsFlatIterations = upmcappsvcsFlatIterations.Where(item => itPayerApplicationsFlatIterations.All(item2 => !String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcsFlatIterations = itPayerApplicationsFlatIterations.Where(item => upmcappsvcsFlatIterations.All(item2 => !String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplicationFlatIterations = upmcappsvcsFlatIterations.Where(item => itPayerApplicationsFlatIterations.Any(item2 => String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcsFlatIterations = itPayerApplicationsFlatIterations.Where(item => upmcappsvcsFlatIterations.Any(item2 => String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();

        SaveJsonFile("upmcappsvcs-not-matching", "AreasIterationsFlatIterations", upmcappsvcsNotInItPayerApplicationsFlatIterations);
        DisplayLogs("AreasIterationsFlatIterations", upmcappsvcsNotInItPayerApplicationsFlatIterations, itPayerApplicationNotInUpmcappsvcsFlatIterations, upmcappsvcsMatchingItPayerApplicationFlatIterations, itPayerApplicationMatchingUpmcappsvcsFlatIterations);
        Verify(upmcappsvcsMatchingItPayerApplicationFlatIterations.Count).Equals(itPayerApplicationMatchingUpmcappsvcsFlatIterations.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplicationFlatIterations).Equals(itPayerApplicationMatchingUpmcappsvcsFlatIterations, "Verify Models", formatting: Formatting.None);

        //Getting all upmcappsvcs NOT in ItPayerApplication
        var upmcappsvcsNotInItPayerApplication = upmcappsvcsClassificationNodesModel.Where(item => itPayerApplicationsClassificationNodesModel.All(item2 => !String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all ItPayerApplication NOT in upmcappsvcs
        var itPayerApplicationNotInUpmcappsvcs = itPayerApplicationsClassificationNodesModel.Where(item => upmcappsvcsClassificationNodesModel.All(item2 => !String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.name).ToList();
        //Getting all upmcappsvcs that are in ItPayerApplication
        var upmcappsvcsMatchingItPayerApplication = upmcappsvcsClassificationNodesModel.Where(item => itPayerApplicationsClassificationNodesModel.Any(item2 => String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        //Getting all ItPayerApplication that are in upmcappsvcs
        var itPayerApplicationMatchingUpmcappsvcs = itPayerApplicationsClassificationNodesModel.Where(item => upmcappsvcsClassificationNodesModel.Any(item2 => String.Equals(item2.path, item.path, StringComparison.CurrentCultureIgnoreCase))).ToList().OrderBy(x => x.path).ToList();
        var upmcappsvcsNotInItPayerApplicationAreasIterations = upmcappsvcsNotInItPayerApplication.Select(item => item.path).Order().ToList();
        var itPayerApplicationNotInUpmcappsvcsAreasIterations = itPayerApplicationNotInUpmcappsvcs.Select(item => item.path).Order().ToList();

        DisplayLogs("AreasIterations", upmcappsvcsNotInItPayerApplicationAreasIterations, itPayerApplicationNotInUpmcappsvcsAreasIterations, upmcappsvcsMatchingItPayerApplication, itPayerApplicationMatchingUpmcappsvcs);
        Verify(upmcappsvcsMatchingItPayerApplication.Count).Equals(itPayerApplicationMatchingUpmcappsvcs.Count, "Verify Count");
        Verify(upmcappsvcsMatchingItPayerApplication).Equals(itPayerApplicationMatchingUpmcappsvcs, "Verify Models", formatting: Formatting.None);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.AzureDevops)]
    [TestCategory("DevOps")]
    [TestCategory("Compare")]
    [TestCategory("GoldSpace")]
    public async Task DevOps_GoldSpace_Policies_Compare()
    {
        //Getting Apollo Policy Types and Policies
        var apolloPolicyTypesResponse = await PolicyLibrary.GetPolicyTypes(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloPolicyTypes = JsonConvert.DeserializeObject<PolicyTypes>(apolloPolicyTypesResponse.Content);
        var apolloPolicyTypeReviewers = apolloPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Minimum number of reviewers"));
        var apolloPolicyTypeBuild = apolloPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Build"));

        var apolloPolicyConfigurationsReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(apolloPolicyTypeReviewers?.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo);
        var apolloPolicyConfigurationsReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(apolloPolicyConfigurationsReviewersResponse.Content);

        var apolloPolicyConfigurationsBuildResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(apolloPolicyTypeBuild?.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo);
        var apolloPolicyConfigurationsBuild = JsonConvert.DeserializeObject<PolicyConfigurations>(apolloPolicyConfigurationsBuildResponse.Content);

        //Getting Apollo Repos
        var apolloRepositoryResponse = await GitLibrary.GetRepositories(DevOpsOrganization.Upmcappsvcs, DevOpsProject.Apollo, displayUrlLogging: true);
        var apolloRepositories = JsonConvert.DeserializeObject<RepositoryList>(apolloRepositoryResponse.Content);

        //Getting HPUI Policy Types and Policies
        var hpUiPolicyTypesResponse = await PolicyLibrary.GetPolicyTypes(DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiPolicyTypes = JsonConvert.DeserializeObject<PolicyTypes>(hpUiPolicyTypesResponse.Content);
        var hpUiPolicyTypeReviewers = hpUiPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Minimum number of reviewers"));
        var hpUiPolicyTypeBuild = hpUiPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Build"));

        var hpUiPolicyConfigurationsReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(hpUiPolicyTypeReviewers?.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI);
        var hpUiPolicyConfigurationsReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(hpUiPolicyConfigurationsReviewersResponse.Content);

        var hpUiPolicyConfigurationsBuildResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(hpUiPolicyTypeBuild?.id, DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI);
        var hpUiPolicyConfigurationsBuild = JsonConvert.DeserializeObject<PolicyConfigurations>(hpUiPolicyConfigurationsBuildResponse.Content);

        //Getting HPUI Repos
        var hpUiRepositoryResponse = await GitLibrary.GetRepositories(DevOpsOrganization.Upmcappsvcs, DevOpsProject.HealthPlaNETUI, displayUrlLogging: true);
        var hpUiRepositories = JsonConvert.DeserializeObject<RepositoryList>(hpUiRepositoryResponse.Content);

        //Getting ITPayerApplications Policy Types and Policies
        var itPayerApplicationsPolicyTypesResponse = await PolicyLibrary.GetPolicyTypes(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsPolicyTypes = JsonConvert.DeserializeObject<PolicyTypes>(itPayerApplicationsPolicyTypesResponse.Content);
        var itPayerApplicationsPolicyTypeReviewers = itPayerApplicationsPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Minimum number of reviewers"));
        var itPayerApplicationsPolicyTypeBuild = itPayerApplicationsPolicyTypes.value.FirstOrDefault(x => x.displayName.Equals("Build"));

        var itPayerApplicationsPolicyConfigurationsReviewersResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(itPayerApplicationsPolicyTypeReviewers.id, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo);
        var itPayerApplicationsPolicyConfigurationsReviewers = JsonConvert.DeserializeObject<PolicyConfigurations>(itPayerApplicationsPolicyConfigurationsReviewersResponse.Content);

        var itPayerApplicationsPolicyConfigurationsBuildResponse = await PolicyLibrary.GetPolicyConfigurationsByPolicyType(itPayerApplicationsPolicyTypeBuild.id, DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo);
        var itPayerApplicationsPolicyConfigurationsBuild = JsonConvert.DeserializeObject<PolicyConfigurations>(itPayerApplicationsPolicyConfigurationsBuildResponse.Content);

        //Getting ITPayerApplications Repos
        var itPayerApplicationsRepositoryResponse = await GitLibrary.GetRepositories(DevOpsOrganization.ITPayerApplications, DevOpsProject.Apollo, displayUrlLogging: true);
        var itPayerApplicationsRepositories = JsonConvert.DeserializeObject<RepositoryList>(itPayerApplicationsRepositoryResponse.Content);
    }

    private static void SortQueriesChildHierarchy(
        QueriesChild node,
        List<SharedQueriesFlatCompareModel> sharedQueriesFlatCompareModels)
    {
        if (node.children is not { Length: > 0 })
        {
            return;
        }

        sharedQueriesFlatCompareModels
            .Add(new SharedQueriesFlatCompareModel
            {
                id = node.id,
                name = node.name,
                path = node.path,
                isFolder = node.isFolder,
                wiql = node.wiql,
                hasChildren = node.hasChildren
            });
        node.children = [.. node.children.ToList().OrderBy(y => y.name)];
        node
            .children
            .ForEach(child =>
            {
                sharedQueriesFlatCompareModels.Add(new SharedQueriesFlatCompareModel
                {
                    id = child.id,
                    name = child.name,
                    path = child.path,
                    isFolder = child.isFolder,
                    wiql = child.wiql,
                    hasChildren = child.hasChildren
                });
                SortQueriesChildHierarchy(child, sharedQueriesFlatCompareModels);
            });
    }

    private static void SortClassificationNodesChildHierarchy(
        ClassificationNodesChild node,
        List<AreasIterationsFlatCompareModel> areasIterationsFlatCompareModels)
    {
        if (node.children is not { Length: > 0 })
        {
            return;
        }

        var nodePath = node.path.Replace("\\Apollo", "\\IT Payer Applications");

        areasIterationsFlatCompareModels
            .Add(new AreasIterationsFlatCompareModel
            {
                name = node.name,
                path = nodePath,
                structureType = node.structureType,
                hasChildren = node.hasChildren
            });
        node.children = [.. node.children.OrderBy(y => y.name)];
        node
            .children
            .ForEach(child =>
            {
                var childPath = child.path.Replace("\\Apollo", "\\IT Payer Applications");

                areasIterationsFlatCompareModels
                    .Add(new AreasIterationsFlatCompareModel
                    {
                        name = child.name,
                        path = childPath,
                        structureType = child.structureType,
                        hasChildren = child.hasChildren
                    });
                SortClassificationNodesChildHierarchy(child, areasIterationsFlatCompareModels);
            });
    }

    private static void DisplayLogs(
        string area,
        dynamic upmcappsvcsNotInItPayerApplication,
        dynamic itPayerApplicationNotInUpmcappsvcs,
        dynamic upmcappsvcsMatchingItPayerApplication,
        dynamic itPayerApplicationMatchingUpmcappsvcs)
    {
        Console.WriteLine("############");
        Console.WriteLine($"{area} in upmcappsvcs and NOT in ITPayerApplications: {upmcappsvcsNotInItPayerApplication.Count}");
        Console.WriteLine(upmcappsvcsNotInItPayerApplication.GetJsonFromModel(formatting: Formatting.None));
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"{area} in ITPayerApplications and NOT in upmcappsvcs: {itPayerApplicationNotInUpmcappsvcs.Count}");
        Console.WriteLine(itPayerApplicationNotInUpmcappsvcs.GetJsonFromModel(formatting: Formatting.None));
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"{area} in upmcappsvcs matching ITPayerApplications: {upmcappsvcsMatchingItPayerApplication.Count}");
        Console.WriteLine(upmcappsvcsMatchingItPayerApplication.GetJsonFromModel(formatting: Formatting.None));
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"{area} in ITPayerApplications matching upmcappsvcs: {itPayerApplicationMatchingUpmcappsvcs.Count}");
        Console.WriteLine(itPayerApplicationMatchingUpmcappsvcs.GetJsonFromModel(formatting: Formatting.None));

        if (upmcappsvcsMatchingItPayerApplication.Count <= 0 || itPayerApplicationMatchingUpmcappsvcs.Count <= 0)
        {
            return;
        }

        SaveJsonFile("upmcappsvcs", area, upmcappsvcsMatchingItPayerApplication);
        SaveJsonFile("itPayerApplications", area, itPayerApplicationMatchingUpmcappsvcs);
    }

    private static void SaveJsonFile(string org, string area, dynamic model)
    {
        var fileName = $"{org}-{area}-{DateTime.Now:MM-dd-yyyy}.json";
        var applicationPathGet = Helper.GetPathFromFolderName("automation", $"Reporting\\JsonCompare\\{area}");
        applicationPathGet += "\\" + fileName;
        File.WriteAllText(applicationPathGet, model.GetJsonFromModel(formatting: Formatting.None));
        Console.WriteLine();
        Console.WriteLine("############");
        Console.WriteLine($"Saved Json: {applicationPathGet}");
    }
}