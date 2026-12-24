namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

/// <summary>
/// Represents the request used to generate a delegated access token for an employer.
/// </summary>
public sealed class GenerateDelegatedAccessTokenForEmployerRequest
{
    /// <summary>Gets or sets the group number.</summary>
    public string GroupNumber { get; set; }

    /// <summary>Gets or sets the sub-group number.</summary>
    public string SubGroupNumber { get; set; }
}
