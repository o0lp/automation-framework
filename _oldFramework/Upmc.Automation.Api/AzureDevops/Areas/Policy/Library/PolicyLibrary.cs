using Upmc.Automation.Api.AzureDevops.Areas.Policy.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Library;

/// <summary>
/// Provides APIs for interacting with Azure DevOps policy types and configurations.
/// </summary>
public class PolicyLibrary
{
    /// <summary>
    /// Retrieves all available policy types for the specified organization and project.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the policy types response.
    /// </returns>
    public static async Task<Response<dynamic>> GetPolicyTypes(
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PolicyService to get all policy types for the specified organization and project.
        var request = new PolicyService().GetPolicyTypes(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves all policy configurations for a given policy type within the specified organization and project.
    /// </summary>
    /// <param name="policyType">The policy type identifier.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the policy configurations response.
    /// </returns>
    public static async Task<Response<dynamic>> GetPolicyConfigurationsByPolicyType(
        string policyType,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PolicyService to get all policy configurations for the specified policy type, organization, and project.
        var request = new PolicyService().GetPolicyConfigurationsByPolicyType(organization, project, policyType);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}