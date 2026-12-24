using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;
using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Service;

namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Library;

/// <summary>
/// Executes DelegatedAccessTokens V1 requests and returns typed responses.
/// Each method corresponds to one endpoint and delegates construction to <see cref="DelegatedAccessTokensService"/>.
/// </summary>
public static class DelegatedAccessTokensLibrary
{
    /// <summary>
    /// POST /api/delegatedaccesstokens — generates a delegated access token for a Member Services rep acting on behalf of a member.
    /// </summary>
    public static async Task<Response<GenerateDelegatedAccessTokenResponse>> GenerateDelegatedAccessToken(GenerateDelegatedAccessTokenRequest request, string baseUrl = null)
        => await DelegatedAccessTokensService.GenerateDelegatedAccessToken(request, baseUrl).Execute<GenerateDelegatedAccessTokenResponse>();

    /// <summary>
    /// POST /api/delegatedaccesstokensforemployer — generates a delegated access token for an employer.
    /// </summary>
    public static async Task<Response<GenerateDelegatedAccessTokenForEmployerResponse>> GenerateDelegatedAccessTokenForEmployer(GenerateDelegatedAccessTokenForEmployerRequest request, string baseUrl = null)
        => await DelegatedAccessTokensService.GenerateDelegatedAccessTokenForEmployer(request, baseUrl).Execute<GenerateDelegatedAccessTokenForEmployerResponse>();

    /// <summary>
    /// POST /api/delegatedaccesstokensforassociatemember — generates a delegated access token for an associated member.
    /// </summary>
    public static async Task<Response<GenerateDATForAssociatedMemberResponse>> GenerateDelegatedAccessTokenForAssociatedMember(GenerateDATForAssociatedMemberRequest request, string baseUrl = null)
        => await DelegatedAccessTokensService.GenerateDelegatedAccessTokenForAssociatedMember(request, baseUrl).Execute<GenerateDATForAssociatedMemberResponse>();

    /// <summary>
    /// POST /api/delegatedaccesstokensforassociatedmedicaidchipmember — generates a delegated access token for an associated Medicaid CHIP member.
    /// </summary>
    public static async Task<Response<GenerateDATForAssociatedMedicaidChipMemberResponse>> GenerateDelegatedAccessTokenForAssociatedMedicaidChipMember(GenerateDATForAssociatedMedicaidChipMemberRequest request, string baseUrl = null)
        => await DelegatedAccessTokensService.GenerateDelegatedAccessTokenForAssociatedMedicaidChipMember(request, baseUrl).Execute<GenerateDATForAssociatedMedicaidChipMemberResponse>();
}
