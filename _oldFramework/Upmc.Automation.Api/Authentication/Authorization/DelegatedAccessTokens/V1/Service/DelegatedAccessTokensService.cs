using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

namespace Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Service;

/// <summary>
/// Builds <see cref="ServiceRequest"/> objects for DelegatedAccessTokens V1 endpoints.
/// Does not execute requests; execution is handled by <see cref="Library.DelegatedAccessTokensLibrary"/>.
/// </summary>
internal static class DelegatedAccessTokensService
{
    /// <summary>POST /api/delegatedaccesstokens — body serialized from <paramref name="data"/>.</summary>
    public static ServiceRequest GenerateDelegatedAccessToken(GenerateDelegatedAccessTokenRequest data, string baseUrl = null) => new()
    {
        BaseUrl = baseUrl ?? AuthenticationSettings.AUTHORIZATION_SVC_BASE_URL,
        Route = "/api/delegatedaccesstokens",
        Method = Method.Post,
        DataObject = data
    };

    /// <summary>POST /api/delegatedaccesstokensforemployer — body serialized from <paramref name="data"/>.</summary>
    public static ServiceRequest GenerateDelegatedAccessTokenForEmployer(GenerateDelegatedAccessTokenForEmployerRequest data, string baseUrl = null) => new()
    {
        BaseUrl = baseUrl ?? AuthenticationSettings.AUTHORIZATION_SVC_BASE_URL,
        Route = "/api/delegatedaccesstokensforemployer",
        Method = Method.Post,
        DataObject = data
    };

    /// <summary>POST /api/delegatedaccesstokensforassociatemember — body serialized from <paramref name="data"/>.</summary>
    public static ServiceRequest GenerateDelegatedAccessTokenForAssociatedMember(GenerateDATForAssociatedMemberRequest data, string baseUrl = null) => new()
    {
        BaseUrl = baseUrl ?? AuthenticationSettings.AUTHORIZATION_SVC_BASE_URL,
        Route = "/api/delegatedaccesstokensforassociatemember",
        Method = Method.Post,
        DataObject = data
    };

    /// <summary>POST /api/delegatedaccesstokensforassociatedmedicaidchipmember — body serialized from <paramref name="data"/>.</summary>
    public static ServiceRequest GenerateDelegatedAccessTokenForAssociatedMedicaidChipMember(GenerateDATForAssociatedMedicaidChipMemberRequest data, string baseUrl = null) => new()
    {
        BaseUrl = baseUrl ?? AuthenticationSettings.AUTHORIZATION_SVC_BASE_URL,
        Route = "/api/delegatedaccesstokensforassociatedmedicaidchipmember",
        Method = Method.Post,
        DataObject = data
    };
}

