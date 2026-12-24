namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

/// <summary>
/// Represents the request used to generate a delegated access token for an associated member.
/// </summary>
public sealed class GenerateDATForAssociatedMemberRequest
{
    /// <summary>Gets or sets the medical member ID with TPA.</summary>
    public string MedicalMemberIdWithTpa { get; set; }
}
