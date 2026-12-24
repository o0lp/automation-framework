namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

/// <summary>
/// Represents the response returned when generating a delegated access token for an employer.
/// </summary>
public sealed class GenerateDelegatedAccessTokenForEmployerResponse
{
    /// <summary>Gets or sets the JWT token.</summary>
    public string Jwt { get; set; }
}
