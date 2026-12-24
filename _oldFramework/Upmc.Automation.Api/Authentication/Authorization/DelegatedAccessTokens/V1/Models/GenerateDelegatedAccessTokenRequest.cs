namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

/// <summary>
/// Represents the request used to generate a delegated access token for a Member Services rep.
/// </summary>
public sealed class GenerateDelegatedAccessTokenRequest
{
    /// <summary>Gets or sets the medical member ID with TPA.</summary>
    public string MedicalMemberIdWithTpa { get; set; }

    /// <summary>Gets or sets the DV member ID with TPA.</summary>
    public string DvMemberIdWithTpa { get; set; }

    /// <summary>Gets or sets the EMPI ID.</summary>
    public string EmpiId { get; set; }
}
