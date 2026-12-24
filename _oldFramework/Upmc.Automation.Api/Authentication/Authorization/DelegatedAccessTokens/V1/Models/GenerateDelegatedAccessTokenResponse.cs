namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

/// <summary>
/// Represents the response returned when generating a delegated access token for a Member Services rep.
/// </summary>
public sealed class GenerateDelegatedAccessTokenResponse
{
    /// <summary>Gets or sets the JWT token.</summary>
    public string Jwt { get; set; }
}
