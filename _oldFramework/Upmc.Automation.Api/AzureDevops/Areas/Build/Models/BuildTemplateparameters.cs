namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents template parameters for a build.
/// </summary>
public class BuildTemplateparameters
{
    /// <summary>
    /// Deploy ephemeral environment.
    /// </summary>
    public string DeployEphemeral { get; set; }

    /// <summary>
    /// Deploy development environment.
    /// </summary>
    public string DeployDev { get; set; }

    /// <summary>
    /// Deploy lab environment.
    /// </summary>
    public string DeployLab { get; set; }

    /// <summary>
    /// Deploy integration QA environment.
    /// </summary>
    public string DeployIntQA { get; set; }

    /// <summary>
    /// Deploy PS environment.
    /// </summary>
    public string DeployPS { get; set; }

    /// <summary>
    /// Deploy BCT development environment.
    /// </summary>
    public string DeployBCTDev { get; set; }

    /// <summary>
    /// Deploy BCT integration QA environment.
    /// </summary>
    public string DeployBCTIntQA { get; set; }

    /// <summary>
    /// Emulate pull request.
    /// </summary>
    public string EmulatePullRequest { get; set; }

    /// <summary>
    /// Validate only.
    /// </summary>
    public string ValidateOnly { get; set; }
}