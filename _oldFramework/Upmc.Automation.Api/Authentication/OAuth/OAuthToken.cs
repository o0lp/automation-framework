#nullable enable
using Upmc.Automation.Api.Authentication.Authorization;
using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;
using Upmc.Automation.Api.Authentication.SalesForce;
using Upmc.Automation.Api.Tuf;
using Parameter = Upmc.Automation.Api.Models.Parameter;
// ReSharper disable IdentifierTypo

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Authentication.OAuth;

/// <summary>
/// Provides methods for obtaining OAuth tokens and related authentication details using ROPC and client Credentials flows.
/// </summary>
public class OAuthToken
{
    /// <summary>
    /// Retrieves an Azure AD B2C OAuth token for the Admin Portal.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>An OAuthTokenDetails object containing the access token, ID token, and token type.</returns>
    public static async Task<OAuthTokenDetails> GetAdminPortalOAuthToken(OAuthB2C? b2c = null)
    {
        b2c ??= new OAuthB2C
        {
            UserName = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_USERNAME,
            Password = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_PASSWORD,
            PolicyName = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME,
            Prompt = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_PROMPT,
            TenantId = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_TENANT_ID,
            Scope = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_SCOPE,
            ClientId = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID,
            RedirectUri = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_BASE_URL
        };

        return await GetOAuthTokenB2C(b2c);
    }

    /// <summary>
    /// Retrieves an Azure AD B2C ID token for the Admin Portal.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>A string representing the ID token.</returns>
    public static async Task<string> GetAdminPortalIdToken(OAuthB2C? b2c = null)
    {
        b2c ??= new OAuthB2C
        {
            UserName = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_USERNAME,
            Password = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_PASSWORD,
            PolicyName = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME,
            Prompt = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_PROMPT,
            TenantId = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_TENANT_ID,
            Scope = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_SCOPE,
            ClientId = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID,
            RedirectUri = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_BASE_URL
        };

        return await GetIdTokenB2C(b2c);
    }

    /// <summary>
    /// Retrieves an Azure AD B2C OAuth token for the Admin Portal.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>An OAuthTokenDetails object containing the access token, ID token, and token type.</returns>
    public static async Task<string?> GetWorkPartnersAbsenceMonitorIdToken(OAuthB2C? b2c = null)
    {
        b2c ??= new OAuthB2C
        {
            UserName = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_USERNAME,
            Password = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_PASSWORD,
            PolicyName = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_POLICY_NAME,
            Prompt = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_PROMPT,
            TenantId = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_TENANT_ID,
            Scope = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_SCOPE,
            ClientId = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_CLIENT_ID,
            RedirectUri = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = AbsenceMonitorSettings.WP_ABSENCEMONITOR_OAUTH_B2C_BASE_URL
        };

        return await GetIdTokenFromSelfAssertedConfirmedB2C(OAuthQueryParamsType.SelfAssertedSignInName, b2c);
    }

    /// <summary>
    /// Retrieves an Azure AD B2C OAuth token for the Admin Portal.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>An OAuthTokenDetails object containing the access token, ID token, and token type.</returns>
    public static async Task<string?> GetWorkPartnersConsumerPortalIdToken(OAuthB2C? b2c = null)
    {
        b2c ??= new OAuthB2C
        {
            UserName = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_USERNAME,
            Password = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_PASSWORD,
            PolicyName = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_POLICY_NAME,
            Prompt = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_PROMPT,
            TenantId = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_TENANT_ID,
            Scope = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_SCOPE,
            ClientId = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_CLIENT_ID,
            RedirectUri = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = ConsumerPortalSettings.WP_CONSUMERPORTAL_OAUTH_B2C_BASE_URL
        };

        return await GetIdTokenFromSelfAssertedConfirmedB2C(OAuthQueryParamsType.SelfAssertedUserNameOrEmail, b2c);
    }

    /// <summary>
    /// Retrieves an Azure AD B2C OAuth token for the Admin Portal.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>An OAuthTokenDetails object containing the access token, ID token, and token type.</returns>
    public static async Task<string?> GetMemberSiteIdToken(OAuthB2C? b2c = null)
    {
        b2c ??= new OAuthB2C
        {
            UserName = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_USERNAME,
            Password = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_PASSWORD,
            PolicyName = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_POLICY_NAME,
            Prompt = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_PROMPT,
            TenantId = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_TENANT_ID,
            Scope = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_SCOPE,
            ClientId = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_CLIENT_ID,
            RedirectUri = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = MembersiteSettings.UPMC_MEMBERSITE_OAUTH_B2C_BASE_URL
        };

        return await GetIdTokenFromSelfAssertedConfirmedB2C(OAuthQueryParamsType.SelfAssertedUserNameOrEmail, b2c);
    }

    /// <summary>
    /// Gets a delegated access token for a medical member and optionally an associated Dental/Vision member.
    /// </summary>
    /// <param name="memberId">The medical member identifier, with the medical TPA suffix appended when it is not already present.</param>
    /// <param name="dvMemberId">The optional Dental/Vision member identifier.</param>
    /// <param name="idToken">The optional Admin Portal ID token.</param>
    /// <param name="medicalMemberIdWithTpaSuffix">The suffix for the medical member identifier.</param>
    /// <param name="dentalVisionMemberIdWithTpaSuffix">The suffix for the Dental/Vision member identifier.</param>
    /// <returns>A delegated access token.</returns>
    public static async Task<string?> GetDelegatedAccessToken(
        string memberId,
        string? dvMemberId = null,
        string? idToken = null,
        string medicalMemberIdWithTpaSuffix = "0000010000010001",
        string dentalVisionMemberIdWithTpaSuffix = "0000010000010002"
        )
    {
        idToken ??= await GetAdminPortalIdToken();

        if (!memberId.EndsWith(medicalMemberIdWithTpaSuffix, StringComparison.Ordinal))
        {
            memberId += medicalMemberIdWithTpaSuffix;
        }

        if (!string.IsNullOrEmpty(dvMemberId))
        {
            if (!dvMemberId.EndsWith(dentalVisionMemberIdWithTpaSuffix, StringComparison.Ordinal))
            {
                dvMemberId += dentalVisionMemberIdWithTpaSuffix;
            }
        }

        var request = new GenerateDelegatedAccessTokenRequest
        {
            MedicalMemberIdWithTpa = memberId,
            DvMemberIdWithTpa = dvMemberId ?? ""
        };

        return await AuthorizationToken.GetDelegatedAccessToken(request, idToken);
    }

    /// <summary>
    /// Gets a delegated access token for a medical member, using the provided ID token and medical member ID with TPA.
    /// </summary>
    /// <param name="idToken">The ID token to use for authentication.</param>
    /// <param name="memberId">The medical member ID with TPA.</param>
    /// <param name="medicalMemberIdWithTpaDefault">The default medical member ID with TPA.</param>
    /// <param name="medicalMemberIdWithTpaSuffix">The suffix to append to the medical member ID with TPA.</param>
    /// <param name="tpaId">The TPA ID.</param>
    /// <param name="tpaDiv">The TPA division.</param>
    /// <param name="checkLob">Whether to check the line of business.</param>
    /// <param name="nth">The index of the medical member to retrieve.</param>
    /// <returns>A delegated access token.</returns>
    public static async Task<string?> GetMedicalMemberDelegatedAccessToken(
        string? idToken = null,
        string? memberId = null,
        string medicalMemberIdWithTpaDefault = "00000000101",
        string medicalMemberIdWithTpaSuffix = "0000010000010001",
        string tpaId = "000001",
        string tpaDiv = "0001",
        bool checkLob = true,
        int nth = 0)
    {
        if (string.IsNullOrEmpty(memberId))
        {
            memberId = (await TestUserFinder.GetMedicalMembersWithTpa(tpaId, tpaDiv, checkLob))[nth]?.MemberId;
            if (string.IsNullOrEmpty(memberId))
            {
                memberId = medicalMemberIdWithTpaDefault;
            }
        }
        ;

        return await GetDelegatedAccessToken(
            memberId: memberId,
            idToken: idToken,
            medicalMemberIdWithTpaSuffix: medicalMemberIdWithTpaSuffix);
    }

    /// <summary>
    /// Gets a delegated access token for a member with linked dental/vision context, resolving medical and
    /// dental/vision member IDs from TPA member lists when values are not provided.
    /// </summary>
    /// <remarks>When member IDs are omitted, lookup is performed first and configured defaults are used if
    /// lookup yields no value.</remarks>
    /// <param name="idToken">ID token used as the delegated identity input.</param>
    /// <param name="memberId">Medical member ID. When null or empty, the value is resolved from the medical TPA member list at the specified
    /// index, then falls back to the medical default ID.</param>
    /// <param name="dvMemberId">Dental/vision member ID. When null or empty, the value is resolved from the dental/vision TPA member list at the
    /// specified index, then falls back to the dental/vision default ID.</param>
    /// <param name="medicalMemberIdWithTpaDefault">Fallback medical member ID used when no medical member can be resolved from the TPA list.</param>
    /// <param name="dentalVisionMemberIdWithTpaDefault">Fallback dental/vision member ID used when no dental/vision member can be resolved from the TPA list.</param>
    /// <param name="medicalMemberIdWithTpaSuffix">Medical member ID pattern or suffix value passed to delegated token generation.</param>
    /// <param name="dentalVisionMemberIdWithTpaSuffix">Dental/vision member ID pattern or suffix value passed to delegated token generation.</param>
    /// <param name="tpaId">Third-party administrator identifier used to query member lists.</param>
    /// <param name="tpaMedicalDiv">TPA division identifier for medical member lookup.</param>
    /// <param name="tpaDvDiv">TPA division identifier for dental/vision member lookup.</param>
    /// <param name="checkLob">Indicates whether line-of-business filtering is applied during TPA member lookup.</param>
    /// <param name="nth">Zero-based index of the member to select from the returned TPA member lists.</param>
    /// <returns>A delegated access token for the resolved member context, or null when token generation does not return a value.</returns>
    public static async Task<string?> GetDentalVisionMemberDelegatedAccessToken(
        string? idToken = null,
        string? memberId = null,
        string? dvMemberId = null,
        string medicalMemberIdWithTpaDefault = "00000000101",
        string dentalVisionMemberIdWithTpaDefault = "00000000101",
        string medicalMemberIdWithTpaSuffix = "0000010000010001",
        string dentalVisionMemberIdWithTpaSuffix = "0000010000010002",
        string tpaId = "000001",
        string tpaMedicalDiv = "0001",
        string tpaDvDiv = "0002",
        bool checkLob = true,
        int nth = 0)
    {
        if (string.IsNullOrEmpty(memberId))
        {
            memberId = (await TestUserFinder.GetMedicalMembersWithTpa(tpaId, tpaMedicalDiv, checkLob))[nth]?.MemberId;
            if (string.IsNullOrEmpty(memberId))
            {
                memberId = medicalMemberIdWithTpaDefault;
            }
        }

        if (string.IsNullOrEmpty(dvMemberId))
        {
            dvMemberId = (await TestUserFinder.GetDentalVisionMembersWithTpa(tpaId, tpaDvDiv, checkLob))[nth]?.MemberId;
            if (string.IsNullOrEmpty(dvMemberId))
            {
                dvMemberId = dentalVisionMemberIdWithTpaDefault;
            }
        }

        return await GetDelegatedAccessToken(
            memberId: memberId,
            dvMemberId: dvMemberId,
            idToken: idToken,
            medicalMemberIdWithTpaSuffix: medicalMemberIdWithTpaSuffix,
            dentalVisionMemberIdWithTpaSuffix: dentalVisionMemberIdWithTpaSuffix);
    }

    /// <summary>
    /// Retrieves an ID token for the Employer Place ACA using Salesforce authentication.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <param name="trustb2c">Optional trust framework OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>An ID token as a string.</returns>
    public static async Task<string?> GetEmployerPlaceAcaIdToken(
        OAuthB2C? b2c = null,
        OAuthB2C? trustb2c = null)
    {
        return await SalesForceToken.GetIdToken(b2c, trustb2c, employerPlaceType: EmployerPlaceType.Aca);
    }

    /// <summary>
    /// Retrieves an ID token for the Employer Place ACA using Salesforce authentication.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <param name="trustb2c">Optional trust framework OAuthB2C configuration. If not provided, default settings are used.</param>
    /// <returns>An ID token as a string.</returns>
    public static async Task<string?> GetEmployerPlaceMuwIdToken(
        OAuthB2C? b2c = null,
        OAuthB2C? trustb2c = null)
    {
        return await SalesForceToken.GetIdToken(b2c, trustb2c, employerPlaceType: EmployerPlaceType.Muw);
    }

    /// <summary>
    /// Retrieves a token using the Azure AD B2C password flow.
    /// </summary>
    public static async Task<OAuthTokenDetails> GetOAuthTokenB2C(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
        => await GetOAuthTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

    /// <summary>
    /// Retrieves an Azure AD B2C access token.
    /// </summary>
    public static async Task<string> GetAccessTokenB2C(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
        => await GetAccessTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

    /// <summary>
    /// Retrieves an Azure AD B2C refresh token.
    /// </summary>
    public static async Task<string> GetRefreshTokenB2C(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
        => await GetRefreshTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

    /// <summary>
    /// Retrieves an Azure AD B2C ID token.
    /// </summary>
    public static async Task<string> GetIdTokenB2C(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
        => await GetIdTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

    /// <summary>
    /// Initiates the Azure AD B2C authorization flow.
    /// </summary>
    public static async Task<OAuthTokenDetails> GetOAuthTokenAuthorizeB2C(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
        => await GetOAuthTokenAuthorizeCore(b2c, suppressLogging, allowNullData, displayUrls);

    /// <summary>
    /// Submits credentials to an Azure AD B2C self-asserted page.
    /// </summary>
    public static async Task<OAuthTokenDetails> GetSelfAssertedB2C(OAuthB2C b2c, OAuthQueryParamsType queryParamsType, string stateProperties, Dictionary<string, string> headers)
        => await GetSelfAssertedCore(b2c, queryParamsType, stateProperties, headers);

    /// <summary>
    /// Confirms an Azure AD B2C self-asserted authentication flow.
    /// </summary>
    public static async Task<OAuthTokenDetails> GetSelfAssertedConfirmedB2C(OAuthB2C b2c, string stateProperties, Dictionary<string, string> headers)
        => await GetSelfAssertedConfirmedCore(b2c, stateProperties, headers);

    /// <summary>
    /// Processes a SAML response in an Azure AD B2C flow.
    /// </summary>
    public static async Task<OAuthTokenDetails> GetSamlpSsoAssertionsConsumerB2C(OAuthB2C b2c, string stateProperties, string samlResponse, List<string> cookies, string referer)
        => await GetSamlpSsoAssertionsConsumerCore(b2c, stateProperties, samlResponse, cookies, referer);

    /// <summary>
    /// Retrieves all Azure AD B2C token types in one request.
    /// </summary>
    public static async Task<OAuthTokenDetails> GetAllTokensB2C(OAuthB2C? b2c = null)
        => await GetAllTokensCore(b2c);

    /// <summary>
    /// Formats the Azure AD B2C access token as a Bearer header value.
    /// </summary>
    public static async Task<string> GetBearerAccessTokenB2C(OAuthB2C? b2c = null)
        => $"Bearer {await GetAccessTokenB2C(b2c)}";

    /// <summary>
    /// Formats the Azure AD B2C ID token as a Bearer header value.
    /// </summary>
    public static async Task<string> GetBearerIdTokenB2C(OAuthB2C? b2c = null)
        => $"Bearer {await GetIdTokenB2C(b2c)}";

    /// <summary>
    /// Retrieves the Azure AD B2C access and refresh tokens together.
    /// </summary>
    public static async Task<(string AccessToken, string RefreshToken)> GetAccessAndRefreshTokenB2C(OAuthB2C? b2c = null)
        => await GetAccessAndRefreshTokenCore(b2c);

    /// <summary>
    /// Retrieves login route details using Azure AD B2C authentication.
    /// </summary>
    public static async Task<(string LoginUrl, (string UserSessionId, GenericResponseModel response) sessionDetails)> GetPostAuthRouteLoginDetailsB2C(string url, string applicationId, string tokenUri, OAuthB2C? b2c = null)
        => await GetPostAuthRouteLoginDetailsCore(url, applicationId, tokenUri, b2c);

    /// <summary>
    /// Retrieves an ID token from an Azure AD B2C self-asserted confirmation flow.
    /// </summary>
    public static async Task<string?> GetIdTokenFromSelfAssertedConfirmedB2C(
        OAuthQueryParamsType queryParamsType,
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
        => await GetIdTokenFromSelfAssertedConfirmedCore(queryParamsType, b2c, suppressLogging, allowNullData, displayUrls);

    /// <summary>
    /// Retrieves the login URL and user session details for post-authentication routing using Resource Owner Password Credentials (ROPC) OAuth flow.
    /// This is typically used in test scenarios where you need to simulate a fully authenticated user session with all required tokens and session parameters.
    /// </summary>
    /// <param name="url">The base URL for authentication redirection (e.g., the application's login callback endpoint).</param>
    /// <param name="applicationId">The unique application ID for which the session is being established. This identifies the target application in the user session service.</param>
    /// <param name="tokenUri">The token URI endpoint used to obtain session details from the user session service.</param>
    /// <param name="b2c">The OAuth B2C configuration to use for obtaining tokens. If null, the default configuration is used.</param>
    /// <returns>
    /// A tuple containing:
    /// - LoginUrl: A fully constructed URL with all authentication tokens and session parameters as query string parameters
    /// - sessionDetails: A nested tuple containing the user session ID and the full response from the session service
    /// </returns>
    /// <remarks>
    /// This method performs the following steps:
    /// 1. Obtains access and refresh tokens using B2C flow
    /// 2. Retrieves user session details from the session service
    /// 3. Constructs a login URL with all necessary authentication parameters
    /// The 'skiptokenrenewal' parameter is set to 'true' to prevent automatic token renewal during testing.
    /// </remarks>
    private static async Task<(string LoginUrl, (string UserSessionId, GenericResponseModel response) sessionDetails)> GetPostAuthRouteLoginDetailsCore(
        string url,
        string applicationId,
        string tokenUri,
        OAuthB2C? b2c = null)
    {
        // Obtain OAuth tokens using ROPC flow with default configuration
        var token = await GetAccessTokenCore(b2c);
        var refreshToken = await GetRefreshTokenCore(b2c);

        // Retrieve user session information from the session service
        var sessionDetails = await UserSessions.UserSessions.GetUserSessionDetails($"Bearer {token}", applicationId, tokenUri);

        // Build query string parameters with all authentication details
        var nvc = new NameValueCollection
        {
            { "access-token", token },
            { "id-token", token },
            { "session-id", sessionDetails.UserSessionId },
            { "app-id", AuthenticationSettings.OAUTH_B2C_CLIENT_ID },
            { "refresh-token", refreshToken },
            { "skiptokenrenewal", "true" } // Prevents automatic token renewal in test scenarios
        };
        var loginUrl = $"{url}{nvc.ToQueryStringWithPrefix()}";

        return (loginUrl, sessionDetails);
    }

    /// <summary>
    /// Retrieves the ID token from a self-asserted confirmed ROPC flow, which is used in Azure AD B2C scenarios that require multi-step authentication with user validation.
    /// This is typically used for custom policies that include self-asserted pages (e.g., email verification, MFA, or custom claims collection).
    /// </summary>
    /// <param name="oAuthQueryParamsType">Specifies the type of OAuth query parameters to use for constructing the authentication request (e.g., standard login, signup, password reset).</param>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and policy details. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>The ID token as a string, or null if the authentication flow fails. The ID token contains user identity claims and authentication details.</returns>
    /// <remarks>
    /// This method orchestrates a complex multi-step authentication flow required by Azure AD B2C custom policies.
    /// See <see cref="SetFromSelfAssertedConfirmedCore"/> for implementation details.
    /// </remarks>
    private static async Task<string?> GetIdTokenFromSelfAssertedConfirmedCore(
        OAuthQueryParamsType oAuthQueryParamsType,
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        b2c ??= new OAuthB2C
        {
            UserName = AuthenticationSettings.OAUTH_B2C_USERNAME,
            Password = AuthenticationSettings.OAUTH_B2C_PASSWORD,
            PolicyName = AuthenticationSettings.OAUTH_B2C_POLICY_NAME,
            Prompt = AuthenticationSettings.OAUTH_B2C_PROMPT,
            TenantId = AuthenticationSettings.OAUTH_B2C_TENANT_ID,
            Scope = AuthenticationSettings.OAUTH_B2C_SCOPE,
            ClientId = AuthenticationSettings.OAUTH_B2C_CLIENT_ID,
            RedirectUri = AuthenticationSettings.OAUTH_B2C_REDIRECT_URL,
            BaseUrl = AuthenticationSettings.OAUTH_B2C_BASE_URL
        };
        return await SetFromSelfAssertedConfirmedCore(oAuthQueryParamsType, b2c, suppressLogging, allowNullData, displayUrls);
    }

    /// <summary>
    /// Executes the complete multi-step authentication flow for Azure AD B2C self-asserted confirmed ROPC.
    /// This involves:
    /// 1. Initiating the OAuth authorize flow to get initial HTML response with CSRF protection
    /// 2. Extracting security tokens (CSRF) and state management data from the HTML
    /// 3. Submitting user credentials to the self-asserted page with proper cookie handling
    /// 4. Confirming the authentication and retrieving the final ID token from the redirect response
    /// </summary>
    /// <param name="oAuthQueryParamsType">The type of OAuth query parameters defining which authentication flow to execute.</param>
    /// <param name="b2c">The B2C configuration containing user credentials, policy name, client ID, and other OAuth parameters.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>The ID token extracted from the final authentication response, or null if extraction fails.</returns>
    /// <remarks>
    /// This flow is required for Azure AD B2C custom policies that use self-asserted technical profiles.
    /// Cookie chaining is critical: each step's cookies must be combined with subsequent requests to maintain session state.
    /// CSRF tokens prevent cross-site request forgery attacks and must be included in POST requests.
    /// </remarks>
    private static async Task<string?> SetFromSelfAssertedConfirmedCore(
        OAuthQueryParamsType oAuthQueryParamsType,
        OAuthB2C b2c,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Step 1: Initiate the OAuth authorization flow to get the initial HTML page with embedded security tokens
        var authTokenAuthorizeB2C = await GetOAuthTokenAuthorizeCore(b2c, suppressLogging, allowNullData, displayUrls);
        var csrf = "\"csrf\": \"";
        var result = authTokenAuthorizeB2C.html;

        var decodedResult = WebUtility.HtmlDecode(result);
        var title = Regex.Match(decodedResult, @"<title>(?<title>.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline).Groups["title"].Value.Trim();
        var redirectUrl = Regex.Match(decodedResult, @"<a\s+href=""(?<href>[^""]+)""", RegexOptions.IgnoreCase).Groups["href"].Value;
        var error = string.Empty;
        var correlationId = string.Empty;

        if (Uri.TryCreate(redirectUrl, UriKind.Absolute, out var errorUri))
        {
            var fragment = Uri.UnescapeDataString(errorUri.Fragment.TrimStart('#').Replace('+', ' '));
            var errorCode = Regex.Match(fragment, @"(?:^|&)error=(?<value>[^&]*)", RegexOptions.IgnoreCase).Groups["value"].Value;
            var errorDescription = Regex.Match(fragment, @"(?:^|&)error_description=(?<value>[^&]*)", RegexOptions.IgnoreCase).Groups["value"].Value;
            error = string.IsNullOrWhiteSpace(errorDescription) ? errorCode : errorDescription;
            correlationId = Regex.Match(errorDescription, @"Correlation ID:\s*(?<value>[0-9a-f-]{36})", RegexOptions.IgnoreCase).Groups["value"].Value;
        }

        if (!string.IsNullOrWhiteSpace(error) || !string.IsNullOrWhiteSpace(correlationId))
        {
            throw new TestException($"OAuth authorization failed. Title: {title}; Error: {error}; Correlation ID: {correlationId}");
        }

        // Step 2: Extract CSRF token for security validation in subsequent requests
        // The Between() extension method extracts text between delimiters with offset handling
        var csrfToken = result.Between(csrf, "transId", 7);

        // Step 3: Extract StateProperties which maintains the authentication flow state across requests
        var stateProperties = result.Between("StateProperties=", "\"pageViewId", 6);

        // Step 4: Build cookie chain for self-asserted request
        // Cookies from the authorization response must be sent with the next request to maintain session
        var cookieList = authTokenAuthorizeB2C.Cookies;
        var selfAssertedCookie = cookieList[0] + cookieList[1] + cookieList[2].Substring(0, cookieList[2].Length);

        // Step 5: Prepare headers for self-asserted request with CSRF protection and session cookies
        var selfAssertedHeaders = new Dictionary<string, string> { { "x-csrf-token", csrfToken }, { "Cookie", selfAssertedCookie } };

        // Step 6: Submit credentials to the self-asserted page (e.g., login form submission)
        var selfAssertedB2C = await GetSelfAssertedCore(
            b2c,
            oAuthQueryParamsType,
            stateProperties,
            selfAssertedHeaders,
            suppressLogging,
            allowNullData,
            displayUrls);

        // Step 7: Combine cookies from both authorization and self-asserted responses for the final confirmation request
        // This cookie chain maintains the complete authentication state across all steps
        var cookieList2 = selfAssertedB2C.Cookies;
        var selfAssertedConfirmedCookie = cookieList[0] + cookieList2[0] + cookieList2[1] + cookieList2[2].Substring(0, cookieList2[2].Length - 2);
        var selfAssertedConfirmedHeaders = new Dictionary<string, string> { { "x-csrf-token", csrfToken }, { "Cookie", selfAssertedConfirmedCookie } };

        // Step 8: Confirm the authentication and receive the final response with the ID token
        var selfAssertedConfirmedB2C = await GetSelfAssertedConfirmedCore(
            b2c,
            stateProperties,
            selfAssertedConfirmedHeaders,
            suppressLogging,
            allowNullData,
            displayUrls);

        // Step 9: Extract the ID token from the HTML response (typically embedded in a redirect URL fragment)
        var idToken = selfAssertedConfirmedB2C.html.Between("#id_token=", "\"", 0);
        return idToken;
    }

    /// <summary>
    /// Retrieves the access token using Resource Owner Password Credentials (ROPC) OAuth flow.
    /// The access token is used to authenticate API requests and represents the user's authorization to access protected resources.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and OAuth settings. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>The access token as a string. This token should be included in the Authorization header as "Bearer {token}" when making API requests.</returns>
    /// <exception cref="TestException">Thrown when the OAuth token response is null or the access token is null/empty.</exception>
    /// <remarks>
    /// Access tokens typically have a short lifespan (e.g., 1 hour). Use the refresh token to obtain new access tokens when they expire.
    /// </remarks>
    private static async Task<string> GetAccessTokenCore(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        var tokenDetails = await GetOAuthTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

        if (tokenDetails == null)
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("GetAccessTokenROPC failed: OAuth token response is null")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- OAuth token endpoint did not return a response")
                    .AppendLine("- Network connectivity issues")
                    .AppendLine("- OAuth service is unavailable")
                    .AppendLine()
                    .AppendLine("B2C Configuration:")
                    .AppendLine($"  BaseUrl: {b2c?.BaseUrl ?? AuthenticationSettings.OAUTH_B2C_BASE_URL}")
                    .AppendLine($"  TenantId: {b2c?.TenantId ?? AuthenticationSettings.OAUTH_B2C_TENANT_ID}")
                    .AppendLine($"  ClientId: {b2c?.ClientId ?? AuthenticationSettings.OAUTH_B2C_CLIENT_ID}")
                    .AppendLine($"  PolicyName: {b2c?.PolicyName ?? AuthenticationSettings.OAUTH_B2C_POLICY_NAME}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Verify AuthenticationSettings are properly initialized")
                    .AppendLine("2. Check network connectivity to OAuth service")
                    .AppendLine("3. Verify OAuth service endpoint is accessible")
                    .AppendLine("4. Check for any exceptions in test output")
                    .ToString()
            );
        }

        if (string.IsNullOrWhiteSpace(tokenDetails.access_token))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("GetAccessTokenROPC failed: Access token is null or empty")
                    .AppendLine()
                    .AppendLine("OAuth token request succeeded but did not return an access token.")
                    .AppendLine()
                    .AppendLine("Token Details:")
                    .AppendLine($"  access_token: {tokenDetails.access_token ?? "NULL"}")
                    .AppendLine($"  token_type: {tokenDetails.token_type ?? "NULL"}")
                    .AppendLine($"  expires_in: {tokenDetails.expires_in}")
                    .AppendLine($"  id_token present: {!string.IsNullOrWhiteSpace(tokenDetails.id_token)}")
                    .AppendLine($"  refresh_token present: {!string.IsNullOrWhiteSpace(tokenDetails.refresh_token)}")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- Invalid username or password")
                    .AppendLine("- User account is disabled or locked")
                    .AppendLine("- OAuth scope does not include access token permissions")
                    .AppendLine("- Azure AD B2C policy configuration issue")
                    .AppendLine("- Client ID or Tenant ID is incorrect")
                    .AppendLine()
                    .AppendLine("B2C Configuration:")
                    .AppendLine($"  UserName: {b2c?.UserName ?? AuthenticationSettings.OAUTH_B2C_USERNAME}")
                    .AppendLine($"  Scope: {b2c?.Scope ?? AuthenticationSettings.OAUTH_B2C_SCOPE}")
                    .AppendLine($"  ClientId: {b2c?.ClientId ?? AuthenticationSettings.OAUTH_B2C_CLIENT_ID}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Verify user credentials are correct")
                    .AppendLine("2. Check Azure portal for user account status")
                    .AppendLine("3. Verify OAuth scope includes necessary permissions")
                    .AppendLine("4. Check Azure AD B2C policy configuration")
                    .ToString()
            );
        }

        return tokenDetails.access_token;
    }

    /// <summary>
    /// Retrieves the refresh token using Resource Owner Password Credentials (ROPC) OAuth flow.
    /// The refresh token is used to obtain new access tokens without requiring the user to re-authenticate.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and OAuth settings. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>The refresh token as a string. Store this securely and use it to refresh access tokens when they expire.</returns>
    /// <exception cref="TestException">Thrown when the OAuth token response is null or the refresh token is null/empty.</exception>
    /// <remarks>
    /// Refresh tokens typically have a longer lifespan than access tokens (e.g., 14 days or more).
    /// Handle refresh tokens with care as they provide extended access to user resources.
    /// </remarks>
    private static async Task<string> GetRefreshTokenCore(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        var tokenDetails = await GetOAuthTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

        if (tokenDetails == null)
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("GetRefreshTokenB2C failed: OAuth token response is null")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- OAuth token endpoint did not return a response")
                    .AppendLine("- Network connectivity issues")
                    .AppendLine("- OAuth service is unavailable")
                    .AppendLine()
                    .AppendLine("B2C Configuration:")
                    .AppendLine($"  BaseUrl: {b2c?.BaseUrl ?? AuthenticationSettings.OAUTH_B2C_BASE_URL}")
                    .AppendLine($"  TenantId: {b2c?.TenantId ?? AuthenticationSettings.OAUTH_B2C_TENANT_ID}")
                    .AppendLine($"  ClientId: {b2c?.ClientId ?? AuthenticationSettings.OAUTH_B2C_CLIENT_ID}")
                    .AppendLine($"  PolicyName: {b2c?.PolicyName ?? AuthenticationSettings.OAUTH_B2C_POLICY_NAME}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Verify AuthenticationSettings are properly initialized")
                    .AppendLine("2. Check network connectivity to OAuth service")
                    .AppendLine("3. Verify OAuth service endpoint is accessible")
                    .AppendLine("4. Check for any exceptions in test output")
                    .ToString()
            );
        }

        if (string.IsNullOrWhiteSpace(tokenDetails.refresh_token))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("GetRefreshTokenROPC failed: Refresh token is null or empty")
                    .AppendLine()
                    .AppendLine("OAuth token request succeeded but did not return a refresh token.")
                    .AppendLine()
                    .AppendLine("Token Details:")
                    .AppendLine($"  refresh_token: {tokenDetails.refresh_token ?? "NULL"}")
                    .AppendLine($"  token_type: {tokenDetails.token_type ?? "NULL"}")
                    .AppendLine($"  expires_in: {tokenDetails.expires_in}")
                    .AppendLine($"  access_token present: {!string.IsNullOrWhiteSpace(tokenDetails.access_token)}")
                    .AppendLine($"  id_token present: {!string.IsNullOrWhiteSpace(tokenDetails.id_token)}")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- OAuth scope does not include 'offline_access' (required for refresh tokens)")
                    .AppendLine("- Azure AD B2C policy is not configured to issue refresh tokens")
                    .AppendLine("- Client application is not authorized to receive refresh tokens")
                    .AppendLine("- Token endpoint configuration issue")
                    .AppendLine()
                    .AppendLine("B2C Configuration:")
                    .AppendLine($"  Scope: {b2c?.Scope ?? AuthenticationSettings.OAUTH_B2C_SCOPE}")
                    .AppendLine($"  ClientId: {b2c?.ClientId ?? AuthenticationSettings.OAUTH_B2C_CLIENT_ID}")
                    .AppendLine($"  PolicyName: {b2c?.PolicyName ?? AuthenticationSettings.OAUTH_B2C_POLICY_NAME}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Add 'offline_access' to the OAuth scope if not present")
                    .AppendLine("2. Verify Azure AD B2C policy includes refresh token settings")
                    .AppendLine("3. Check application registration allows refresh tokens")
                    .AppendLine("4. Review Azure AD B2C policy token issuance configuration")
                    .ToString()
            );
        }

        return tokenDetails.refresh_token;
    }

    /// <summary>
    /// Retrieves the ID token using Resource Owner Password Credentials (ROPC) OAuth flow.
    /// The ID token contains claims about the authenticated user's identity (e.g., user ID, name, email).
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and OAuth settings. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>The ID token as a JWT (JSON Web Token) string. Decode this token to access user identity claims.</returns>
    /// <exception cref="TestException">Thrown when the OAuth token response is null or the ID token is null/empty.</exception>
    /// <remarks>
    /// ID tokens are typically used by the client application to establish a user session and display user information.
    /// Unlike access tokens, ID tokens are not meant to be sent to APIs but rather consumed by the client application.
    /// </remarks>
    private static async Task<string> GetIdTokenCore(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        var tokenDetails = await GetOAuthTokenCore(b2c, suppressLogging, allowNullData, displayUrls);

        if (tokenDetails == null)
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("GetIdTokenROPC failed: OAuth token response is null")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- OAuth token endpoint did not return a response")
                    .AppendLine("- Network connectivity issues")
                    .AppendLine("- OAuth service is unavailable")
                    .AppendLine()
                    .AppendLine("B2C Configuration:")
                    .AppendLine($"  BaseUrl: {b2c?.BaseUrl ?? AuthenticationSettings.OAUTH_B2C_BASE_URL}")
                    .AppendLine($"  TenantId: {b2c?.TenantId ?? AuthenticationSettings.OAUTH_B2C_TENANT_ID}")
                    .AppendLine($"  ClientId: {b2c?.ClientId ?? AuthenticationSettings.OAUTH_B2C_CLIENT_ID}")
                    .AppendLine($"  PolicyName: {b2c?.PolicyName ?? AuthenticationSettings.OAUTH_B2C_POLICY_NAME}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Verify AuthenticationSettings are properly initialized")
                    .AppendLine("2. Check network connectivity to OAuth service")
                    .AppendLine("3. Verify OAuth service endpoint is accessible")
                    .AppendLine("4. Check for any exceptions in test output")
                    .ToString()
            );
        }

        if (string.IsNullOrWhiteSpace(tokenDetails.id_token))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("GetIdTokenROPC failed: ID token is null or empty")
                    .AppendLine()
                    .AppendLine("OAuth token request succeeded but did not return an ID token.")
                    .AppendLine()
                    .AppendLine("Token Details:")
                    .AppendLine($"  id_token: {tokenDetails.id_token ?? "NULL"}")
                    .AppendLine($"  token_type: {tokenDetails.token_type ?? "NULL"}")
                    .AppendLine($"  expires_in: {tokenDetails.expires_in}")
                    .AppendLine($"  access_token present: {!string.IsNullOrWhiteSpace(tokenDetails.access_token)}")
                    .AppendLine($"  refresh_token present: {!string.IsNullOrWhiteSpace(tokenDetails.refresh_token)}")
                    .AppendLine(!string.IsNullOrWhiteSpace(tokenDetails.html) ? $"  html: {tokenDetails.html}" : string.Empty)
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- OAuth scope does not include 'openid' (required for ID tokens)")
                    .AppendLine("- Response type does not include 'id_token'")
                    .AppendLine("- Azure AD B2C policy is not configured to issue ID tokens")
                    .AppendLine("- Invalid username or password")
                    .AppendLine("- Token endpoint configuration issue")
                    .AppendLine()
                    .AppendLine("B2C Configuration:")
                    .AppendLine($"  UserName: {b2c?.UserName ?? AuthenticationSettings.OAUTH_B2C_USERNAME}")
                    .AppendLine($"  Scope: {b2c?.Scope ?? AuthenticationSettings.OAUTH_B2C_SCOPE}")
                    .AppendLine($"  ClientId: {b2c?.ClientId ?? AuthenticationSettings.OAUTH_B2C_CLIENT_ID}")
                    .AppendLine($"  PolicyName: {b2c?.PolicyName ?? AuthenticationSettings.OAUTH_B2C_POLICY_NAME}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Add 'openid' to the OAuth scope if not present")
                    .AppendLine("2. Verify response_type includes 'id_token' in the request")
                    .AppendLine("3. Check user credentials are correct")
                    .AppendLine("4. Verify Azure AD B2C policy includes ID token claims configuration")
                    .ToString()
            );
        }

        return tokenDetails.id_token;
    }

    /// <summary>
    /// Retrieves complete OAuth token details using Resource Owner Password Credentials (ROPC) OAuth flow.
    /// B2C is primarily used in testing scenarios where you need to authenticate with a username and password directly.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and OAuth parameters. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - access_token: Used for API authorization
    /// - refresh_token: Used to obtain new access tokens
    /// - id_token: Contains user identity claims
    /// - expires_in: Token expiration time in seconds
    /// - token_type: Typically "Bearer"
    /// </returns>
    /// <remarks>
    /// B2C flow should only be used in testing or highly trusted scenarios.
    /// For production applications, use authorization code flow or other more secure OAuth flows.
    /// This method initializes default B2C configuration from AuthenticationSettings if not provided.
    /// </remarks>
    private static async Task<OAuthTokenDetails> GetOAuthTokenCore(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        b2c ??= new OAuthB2C
        {
            UserName = AuthenticationSettings.OAUTH_B2C_USERNAME,
            Password = AuthenticationSettings.OAUTH_B2C_PASSWORD,
            PolicyName = AuthenticationSettings.OAUTH_B2C_POLICY_NAME,
            TenantId = AuthenticationSettings.OAUTH_B2C_TENANT_ID,
            Scope = AuthenticationSettings.OAUTH_B2C_SCOPE,
            ClientId = AuthenticationSettings.OAUTH_B2C_CLIENT_ID,
            BaseUrl = AuthenticationSettings.OAUTH_B2C_BASE_URL
        };
        return await OAuthB2C.GetOAuthTokenB2C(b2c, suppressLogging, allowNullData, displayUrls);
    }

    /// <summary>
    /// Initiates the OAuth authorization flow for ROPC by calling the authorize endpoint, which is the first step in multi-step Azure AD B2C authentication scenarios.
    /// This is typically used when the B2C policy includes custom pages like sign-up forms, MFA challenges, or self-asserted attribute collection.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration containing OAuth parameters and credentials. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: The HTML response from the authorization page (used to extract CSRF tokens and state)
    /// - Cookies: Session cookies required for subsequent authentication steps
    /// - FinalUrl: The URL of the authorization endpoint
    /// - Headers: Response headers from the authorization request
    /// This data is essential for continuing the multi-step authentication flow.
    /// </returns>
    /// <remarks>
    /// Unlike the standard B2C flow that returns tokens immediately, this method returns HTML and cookies
    /// that must be processed to extract security tokens and continue the authentication process.
    /// The returned HTML typically contains embedded JavaScript with CSRF tokens and state management data.
    /// </remarks>
    private static async Task<OAuthTokenDetails> GetOAuthTokenAuthorizeCore(
        OAuthB2C? b2c = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        b2c ??= new OAuthB2C
        {
            UserName = AuthenticationSettings.OAUTH_B2C_USERNAME,
            Password = AuthenticationSettings.OAUTH_B2C_PASSWORD,
            PolicyName = AuthenticationSettings.OAUTH_B2C_POLICY_NAME,
            TenantId = AuthenticationSettings.OAUTH_B2C_TENANT_ID,
            Scope = AuthenticationSettings.OAUTH_B2C_SCOPE,
            ClientId = AuthenticationSettings.OAUTH_B2C_CLIENT_ID,
            BaseUrl = AuthenticationSettings.OAUTH_B2C_BASE_URL
        };
        return await OAuthB2C.GetOAuthTokenAuthorizeB2C(
            b2c,
            OAuthQueryParamsType.AuthorizePasswordB2C,
            suppressLogging,
            allowNullData,
            displayUrls);
    }

    /// <summary>
    /// Submits user credentials to the self-asserted page in a multi-step Azure AD B2C authentication flow.
    /// A self-asserted page is where users enter information (e.g., username/password, email verification, custom attributes).
    /// This is step 2 in the typical Azure AD B2C custom policy flow: Authorize → SelfAsserted → Confirmed.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing user credentials to submit to the self-asserted page.</param>
    /// <param name="oAuthQueryParamsType">The type of OAuth query parameters that defines which authentication action to perform (login, signup, password reset, etc.).</param>
    /// <param name="stateProperties">The state properties extracted from the previous authorization response. This maintains flow continuity and prevents CSRF attacks.</param>
    /// <param name="headers">A dictionary of headers including the CSRF token (x-csrf-token) and session cookies required to validate the request.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - Cookies: Updated session cookies to use in the confirmation step
    /// - html: Response HTML (may contain validation errors or confirmation data)
    /// - FinalUrl: The endpoint URL that processed the self-asserted request
    /// </returns>
    /// <remarks>
    /// This method sends a POST request with user credentials to the B2C self-asserted technical profile.
    /// The state properties and CSRF token ensure the request is part of the legitimate authentication flow.
    /// </remarks>
    private static async Task<OAuthTokenDetails> GetSelfAssertedCore(
        OAuthB2C b2c,
        OAuthQueryParamsType oAuthQueryParamsType,
        string stateProperties,
        Dictionary<string, string> headers,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetSelfAssertedB2C(
            b2c,
            oAuthQueryParamsType,
            stateProperties,
            headers,
            suppressLogging,
            allowNullData,
            displayUrls);
    }

    /// <summary>
    /// Confirms the authentication and retrieves the final tokens from a self-asserted ROPC flow in Azure AD B2C.
    /// This is the final step (step 3) in the multi-step authentication flow: Authorize → SelfAsserted → Confirmed.
    /// Upon successful confirmation, this returns the authentication response containing the ID token and redirect URL.
    /// </summary>
    /// <param name="b2c">The B2C configuration used throughout the authentication flow.</param>
    /// <param name="stateProperties">The state properties that track the authentication flow across all steps, ensuring flow integrity.</param>
    /// <param name="headers">A dictionary of headers including the CSRF token and the complete cookie chain from all previous steps (authorization + self-asserted).</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: The final HTML response, typically containing a redirect with the ID token in the URL fragment (#id_token=...)
    /// - Cookies: Final session cookies
    /// - FinalUrl: The confirmation endpoint URL
    /// The ID token can be extracted from the HTML response using string parsing.
    /// </returns>
    /// <remarks>
    /// This confirmation step validates all previous authentication steps and issues the final tokens.
    /// The cookie chain from all previous steps must be included to maintain the complete authentication session.
    /// The response typically contains a JavaScript redirect or meta refresh with the tokens embedded in the URL.
    /// </remarks>
    private static async Task<OAuthTokenDetails> GetSelfAssertedConfirmedCore(
        OAuthB2C b2c,
        string stateProperties,
        Dictionary<string, string> headers,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetSelfAssertedConfirmedB2C(
            b2c,
            stateProperties,
            headers,
            suppressLogging,
            allowNullData,
            displayUrls);
    }

    /// <summary>
    /// Processes a SAML response in an Azure AD B2C ROPC flow, typically used when integrating with external SAML-based identity providers.
    /// This method handles the SAML SSO (Single Sign-On) assertions consumer endpoint, which processes SAML tokens from federated identity providers.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing OAuth parameters and B2C policy details.</param>
    /// <param name="stateProperties">The state properties from the authentication flow, used to correlate the SAML response with the original authentication request.</param>
    /// <param name="samlResponse">The SAML response token received from the external identity provider. This is typically a base64-encoded XML assertion containing user claims and authentication details.</param>
    /// <param name="cookies">The list of session cookies accumulated from previous authentication steps, required to maintain the authentication session.</param>
    /// <param name="referer">The referer URL (the page that initiated the SAML request), used for security validation by the assertions consumer endpoint.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: Response HTML with authentication results
    /// - Cookies: Updated session cookies after SAML processing
    /// - FinalUrl: The assertions consumer endpoint URL
    /// This data can be used to continue the authentication flow or extract tokens.
    /// </returns>
    /// <remarks>
    /// SAML integration allows B2C to federate with external identity providers (e.g., corporate ADFS, Okta, PingFederate).
    /// The SAML response must be validated and transformed into B2C claims before tokens are issued.
    /// This method is part of the SAML protocol flow: AuthRequest → IDP Authentication → SAML Response → B2C Token Issuance.
    /// </remarks>
    private static async Task<OAuthTokenDetails> GetSamlpSsoAssertionsConsumerCore(
        OAuthB2C b2c,
        string stateProperties,
        string samlResponse,
        List<string> cookies,
        string referer,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetSamlpSsoAssertionsConsumerB2C(
            b2c,
            stateProperties,
            samlResponse,
            cookies,
            referer,
            suppressLogging,
            allowNullData,
            displayUrls);
    }

    /// <summary>
    /// Retrieves all three ROPC tokens (access, refresh, and ID) in a single call using Resource Owner Password Credentials flow.
    /// Use this when a test needs more than one token type to avoid multiple round-trips to the token endpoint.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If null, default settings from AuthenticationSettings are used.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> containing <c>access_token</c>, <c>refresh_token</c>, <c>id_token</c>,
    /// <c>expires_in</c>, and <c>token_type</c>.
    /// </returns>
    private static async Task<OAuthTokenDetails> GetAllTokensCore(OAuthB2C? b2c = null)
        => await GetOAuthTokenCore(b2c);

    /// <summary>
    /// Retrieves the B2C access token pre-formatted as a Bearer authorization header value ("Bearer {access_token}").
    /// Eliminates the repetitive string interpolation that would otherwise appear in every test.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If null, default settings from AuthenticationSettings are used.</param>
    /// <returns>A string in the form <c>"Bearer {access_token}"</c> ready to be passed as an Authorization header value.</returns>
    private static async Task<string> GetBearerAccessTokenCore(OAuthB2C? b2c = null)
        => $"Bearer {await GetAccessTokenCore(b2c)}";

    /// <summary>
    /// Retrieves the B2C ID token pre-formatted as a Bearer authorization header value ("Bearer {id_token}").
    /// Use this for applications that expect the ID token as the bearer credential rather than the access token.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If null, default settings from AuthenticationSettings are used.</param>
    /// <returns>A string in the form <c>"Bearer {id_token}"</c> ready to be passed as an Authorization header value.</returns>
    private static async Task<string> GetBearerIdTokenCore(OAuthB2C? b2c = null)
        => $"Bearer {await GetIdTokenCore(b2c)}";

    /// <summary>
    /// Retrieves both the access token and refresh token from a single B2C token request, avoiding the
    /// double round-trip that results from calling <see cref="GetAccessTokenB2C"/> and
    /// <see cref="GetRefreshTokenB2C"/> separately.
    /// </summary>
    /// <param name="b2c">Optional OAuthB2C configuration. If null, default settings from AuthenticationSettings are used.</param>
    /// <returns>A tuple of (<c>AccessToken</c>, <c>RefreshToken</c>).</returns>
    private static async Task<(string AccessToken, string RefreshToken)> GetAccessAndRefreshTokenCore(OAuthB2C? b2c = null)
    {
        var tokenDetails = await GetOAuthTokenCore(b2c);
        return (tokenDetails.access_token, tokenDetails.refresh_token);
    }

    /// <summary>
    /// Provides the legacy ROPC self-asserted ID-token flow for backward compatibility.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetIdTokenFromSelfAssertedConfirmedB2C instead.")]
    public static async Task<string?> GetIdTokenFromSelfAssertedConfirmedROPC(OAuthQueryParamsType queryParamsType, OAuthROPC? ropc = null)
        => await GetIdTokenFromSelfAssertedConfirmedB2C(queryParamsType, ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetOAuthTokenB2C instead.")]
    public static async Task<OAuthTokenDetails> GetOAuthTokenROPC(OAuthROPC? ropc = null) => await GetOAuthTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetAccessTokenB2C instead.")]
    public static async Task<string> GetAccessTokenROPC(OAuthROPC? ropc = null) => await GetAccessTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetRefreshTokenB2C instead.")]
    public static async Task<string> GetRefreshTokenROPC(OAuthROPC? ropc = null) => await GetRefreshTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetIdTokenB2C instead.")]
    public static async Task<string> GetIdTokenROPC(OAuthROPC? ropc = null) => await GetIdTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetOAuthTokenAuthorizeB2C instead.")]
    public static async Task<OAuthTokenDetails> GetOAuthTokenAuthorizeROPC(OAuthROPC? ropc = null) => await GetOAuthTokenAuthorizeB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetSelfAssertedB2C instead.")]
    public static async Task<OAuthTokenDetails> GetSelfAssertedROPC(OAuthROPC ropc, OAuthQueryParamsType queryParamsType, string stateProperties, Dictionary<string, string> headers) => await GetSelfAssertedB2C(ToOAuthB2C(ropc), queryParamsType, stateProperties, headers);

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetSelfAssertedConfirmedB2C instead.")]
    public static async Task<OAuthTokenDetails> GetSelfAssertedConfirmedROPC(OAuthROPC ropc, string stateProperties, Dictionary<string, string> headers) => await GetSelfAssertedConfirmedB2C(ToOAuthB2C(ropc), stateProperties, headers);

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetSamlpSsoAssertionsConsumerB2C instead.")]
    public static async Task<OAuthTokenDetails> GetSamlpSsoAssertionsConsumerROPC(OAuthROPC ropc, string stateProperties, string samlResponse, List<string> cookies, string referer) => await GetSamlpSsoAssertionsConsumerB2C(ToOAuthB2C(ropc), stateProperties, samlResponse, cookies, referer);

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetAllTokensB2C instead.")]
    public static async Task<OAuthTokenDetails> GetAllTokensROPC(OAuthROPC? ropc = null) => await GetAllTokensB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetBearerAccessTokenB2C instead.")]
    public static async Task<string> GetBearerAccessTokenROPC(OAuthROPC? ropc = null) => await GetBearerAccessTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetBearerIdTokenB2C instead.")]
    public static async Task<string> GetBearerIdTokenROPC(OAuthROPC? ropc = null) => await GetBearerIdTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Legacy ROPC compatibility wrapper.
    /// </summary>
    [Obsolete("This method is obsolete. Use GetAccessAndRefreshTokenB2C instead.")]
    public static async Task<(string AccessToken, string RefreshToken)> GetAccessAndRefreshTokenROPC(OAuthROPC? ropc = null) => await GetAccessAndRefreshTokenB2C(ToOAuthB2C(ropc));

    /// <summary>
    /// Maps the legacy ROPC configuration to the B2C configuration model.
    /// </summary>
    private static OAuthB2C ToOAuthB2C(OAuthROPC? ropc)
    {
        ropc ??= new OAuthROPC
        {
            UserName = AuthenticationSettings.OAUTH_B2C_USERNAME,
            Password = AuthenticationSettings.OAUTH_B2C_PASSWORD,
            PolicyName = AuthenticationSettings.OAUTH_B2C_POLICY_NAME,
            TenantId = AuthenticationSettings.OAUTH_B2C_TENANT_ID,
            Scope = AuthenticationSettings.OAUTH_B2C_SCOPE,
            ClientId = AuthenticationSettings.OAUTH_B2C_CLIENT_ID,
            BaseUrl = AuthenticationSettings.OAUTH_B2C_BASE_URL
        };

        return new OAuthB2C
        {
            UserName = ropc.UserName,
            Password = ropc.Password,
            PolicyName = ropc.PolicyName,
            TenantId = ropc.TenantId,
            Scope = ropc.Scope,
            ClientId = ropc.ClientId,
            BaseUrl = ropc.BaseUrl,
            Prompt = ropc.Prompt,
            RedirectUri = ropc.RedirectUri
        };
    }

    /// <summary>
    /// Retrieves the access token using OAuth Client Credentials flow, which is used for service-to-service authentication without a user context.
    /// This flow is ideal for automated processes, background services, and API-to-API communication.
    /// </summary>
    /// <param name="clientCredentials">Optional OAuthClientCredentials configuration containing client ID and secret. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>The access token as a string. This token represents the service identity and should be included in the Authorization header as "Bearer {token}" when making API requests.</returns>
    /// <remarks>
    /// Client Credentials flow does not involve user authentication - it authenticates the application itself.
    /// Use this when your service needs to access APIs on its own behalf, not on behalf of a user.
    /// Store the client secret securely (e.g., in Azure Key Vault) and never commit it to source control.
    /// </remarks>
    public static async Task<string> GetAccessTokenClientCredentials(
        OAuthClientCredentials? clientCredentials = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true) => (await GetOAuthTokenClientCredentials(clientCredentials, suppressLogging, allowNullData, displayUrls)).access_token;

    /// <summary>
    /// Retrieves the Client Credentials access token pre-formatted as a Bearer authorization header value ("Bearer {access_token}").
    /// Provides the same convenience as <see cref="GetBearerAccessTokenROPC"/> for service-to-service flows.
    /// </summary>
    /// <param name="clientCredentials">Optional OAuthClientCredentials configuration. If null, default settings from AuthenticationSettings are used.</param>
    /// <returns>A string in the form <c>"Bearer {access_token}"</c> ready to be passed as an Authorization header value.</returns>
    public static async Task<string> GetBearerTokenClientCredentials(OAuthClientCredentials? clientCredentials = null)
        => $"Bearer {await GetAccessTokenClientCredentials(clientCredentials)}";

    /// <summary>
    /// Retrieves an access token using B2C flow when <paramref name="b2c"/> is provided, or falls back to
    /// Client Credentials flow when it is null. Allows the same test to run under a user context locally
    /// and a service account context in CI without any conditional logic at the call site.
    /// </summary>
    /// <param name="b2c">
    /// B2C credentials for user-context authentication. When null, <paramref name="clientCredentials"/>
    /// is used instead.
    /// </param>
    /// <param name="clientCredentials">
    /// Client Credentials for service-to-service authentication. Used only when <paramref name="b2c"/> is null.
    /// If both are null, defaults from <see cref="AuthenticationSettings"/> are applied to the Client Credentials flow.
    /// </param>
    /// <returns>The access token as a string.</returns>
    public static async Task<string> GetAccessTokenWithFallback(OAuthB2C? b2c = null, OAuthClientCredentials? clientCredentials = null)
        => b2c is not null
            ? await GetAccessTokenCore(b2c)
            : await GetAccessTokenClientCredentials(clientCredentials);

    /// <summary>
    /// Retrieves complete OAuth token details using Client Credentials flow for service-to-service authentication.
    /// This flow authenticates the application itself (not a user) using a client ID and client secret.
    /// </summary>
    /// <param name="clientCredentials">Optional OAuthClientCredentials configuration containing authentication parameters. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - access_token: Used for API authorization
    /// - expires_in: Token expiration time in seconds (typically 3600 seconds / 1 hour)
    /// - token_type: Typically "Bearer"
    /// Note: Client Credentials flow does NOT return refresh tokens or ID tokens.
    /// </returns>
    /// <remarks>
    /// This is the recommended OAuth flow for daemon applications, background services, and server-to-server scenarios.
    /// Common use cases: scheduled jobs, API integrations, microservice communication.
    /// This method initializes default client credentials configuration from AuthenticationSettings if not provided.
    /// </remarks>
    public static async Task<OAuthTokenDetails> GetOAuthTokenClientCredentials(
        OAuthClientCredentials? clientCredentials = null,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Initialize client credentials with default values from AuthenticationSettings if not provided
        clientCredentials ??= new OAuthClientCredentials
        {
            TenantId = AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_TENANT_ID,
            Scope = AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_SCOPE,
            ClientId = AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_CLIENT_ID,
            ClientIdSecret = AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET
        };
        return await OAuthClientCredentials.GetOAuthTokenClientCredentials(
            clientCredentials,
            suppressLogging,
            allowNullData,
            displayUrls);
    }

    /// <summary>
    /// Core internal method that executes OAuth token requests to any OAuth endpoint.
    /// This method handles the HTTP communication, response parsing, cookie management, and error handling for all OAuth flows.
    /// Returns the deserialized <see cref="OAuthTokenDetails"/> if successful, or throws a <see cref="TestException"/> with detailed error information if not.
    /// </summary>
    /// <param name="baseUri">The base URI for the OAuth service (e.g., "https://login.microsoftonline.com" or Azure AD B2C tenant URL).</param>
    /// <param name="url">The endpoint URL path for the token request (e.g., "/oauth2/v2.0/token" or "/authorize").</param>
    /// <param name="queryParams">A dictionary of OAuth parameters to include in the request body (e.g., grant_type, client_id, username, password, scope). These are URL-encoded and sent as application/x-www-form-urlencoded.</param>
    /// <param name="headers">Optional dictionary of HTTP headers to include in the request (e.g., x-csrf-token, Cookie). If null, an empty dictionary is used.</param>
    /// <param name="method">The HTTP method to use for the request. Defaults to POST, but GET may be used for authorization endpoints.</param>
    /// <param name="suppressLogging">If true, suppresses logging of sensitive information.</param>
    /// <param name="allowNullData">If true, allows null data in the response without throwing an exception.</param>
    /// <param name="displayUrls">If true, displays URLs for debugging purposes.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object that may contain:
    /// - Token properties (access_token, refresh_token, id_token) for successful token responses
    /// - HTML content and cookies for multi-step flows (e.g., Azure AD B2C self-asserted pages)
    /// - Headers and FinalUrl for analyzing the authentication flow
    /// </returns>
    /// <exception cref="TestException">Thrown when the OAuth request fails, contains error responses, or returns unexpected content. The exception includes detailed error information including response content, URL, and request parameters.</exception>
    /// <remarks>
    /// This method intelligently handles different response types:
    /// - JSON token responses: Deserialized into OAuthTokenDetails
    /// - HTML responses: Captured for multi-step authentication flows
    /// - HTTP 302 redirects: Captured with cookies and final URL
    /// - Error responses: Formatted with full context for debugging
    /// 
    /// Cookie management is critical for multi-step flows - cookies are extracted from response headers and included in the return value.
    /// Logging is suppressed for security (to avoid logging credentials), but URLs are displayed for debugging.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetOAuthToken(
        string baseUri,
        string url,
        Dictionary<string, string> queryParams,
        Dictionary<string, string>? headers = null,
        Method method = Method.Post,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true
    )
    {
        headers ??= [];

        var nullParams = queryParams.Where(kvp => kvp.Value is null).Select(kvp => kvp.Key).ToList();
        if (nullParams.Count > 0)
        {
            var nullParamError = new StringBuilder()
                .AppendLine("The following OAuth query parameter(s) have null values:");

            nullParams.ForEach(p => nullParamError.AppendLine($"  {p}"));

            nullParamError
                .AppendLine()
                .AppendLine("Please double-check your .runsettings file and ensure the following parameters are properly set:")
                .AppendLine()
                .AppendLine("B2C:")
                .AppendLine("  OAUTH_B2C_USERNAME")
                .AppendLine("  OAUTH_B2C_PASSWORD")
                .AppendLine("  OAUTH_B2C_POLICY_NAME")
                .AppendLine("  OAUTH_B2C_PROMPT")
                .AppendLine("  OAUTH_B2C_TENANT_ID")
                .AppendLine("  OAUTH_B2C_SCOPE")
                .AppendLine("  OAUTH_B2C_CLIENT_ID")
                .AppendLine("  OAUTH_B2C_REDIRECT_URL")
                .AppendLine("  OAUTH_B2C_BASE_URL")
                .AppendLine()
                .AppendLine("CLIENT CREDENTIALS:")
                .AppendLine("  OAUTH_CLIENT_CREDENTIALS_BASE_URL")
                .AppendLine("  OAUTH_CLIENT_CREDENTIALS_TENANT_ID")
                .AppendLine("  OAUTH_CLIENT_CREDENTIALS_SCOPE")
                .AppendLine("  OAUTH_CLIENT_CREDENTIALS_CLIENT_ID")
                .AppendLine("  OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET");

            throw new TestException(nullParamError.ToString());
        }

        var oauthResponse = await new ServiceRequest
        {
            BaseUrl = baseUri,
            Route = url,
            Method = method,
            Headers = headers,
            RequestParameters =
            [
                new Parameter
                {
                    Name = "application/x-www-form-urlencoded",
                    Value = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}")),
                    ParameterType = ParameterType.RequestBody
                }
            ],
            UseHttpClient = true
        }.Execute<OAuthTokenDetails>(
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);

        // Process successful responses (200 OK) or redirects (302 Found - common in OAuth flows)
        if (oauthResponse.Result.Response.IsSuccessStatusCode || oauthResponse.HttpStatusCode == HttpStatusCode.Found)
        {
            // Extract cookies from response headers - critical for multi-step authentication flows
            var responseHeaders = oauthResponse.Result.Response.Headers
                .Select(h => new KeyValuePair<string, IEnumerable<string>>(h.Key, h.Value))
                .ToList();
            var cookies = responseHeaders.FilterAndTruncateValues();

            // Validate that we received response content
            if (oauthResponse.Content.IsNullOrEmpty())
            {
                throw new TestException(oauthResponse.GetJsonFromModel());
            }

            // Case 1: Standard JSON token response (most common - direct token endpoint responses)
            // Check that response is NOT HTML and NOT an error response
            if (!oauthResponse.Content.Contains("html", StringComparison.OrdinalIgnoreCase) && !oauthResponse.Content.Contains("error", StringComparison.OrdinalIgnoreCase))
            {
                var oauthTokenDetails = oauthResponse.Content.GetModelFromJson<OAuthTokenDetails>();
                oauthTokenDetails.Cookies = cookies;
                oauthTokenDetails.FinalUrl = oauthResponse.FinalUrl;
                return oauthTokenDetails;
            }

            // Case 2: Success confirmation response (used in some B2C flows)
            if (oauthResponse.Content.Equals("{\"status\":\"200\"}", StringComparison.OrdinalIgnoreCase))
            {
                return new OAuthTokenDetails { Cookies = cookies, FinalUrl = oauthResponse.FinalUrl };
            }

            // Case 3: HTML response (multi-step authentication flows like Azure AD B2C self-asserted pages)
            // This is expected for authorization endpoints and self-asserted pages
            if (oauthResponse.Content.Contains("html", StringComparison.OrdinalIgnoreCase))
            {
                return new OAuthTokenDetails { html = oauthResponse.Content, Cookies = cookies, FinalUrl = oauthResponse.FinalUrl, Headers = oauthResponse.Headers };
            }

            // Case 4: Unexpected response format - strip HTML tags and throw detailed error
            // This helps debug OAuth configuration issues
            var content = GeneralExtensions.RegExGenerator("<.*?>").Replace(oauthResponse.Content.ToLower(), string.Empty);
            content = GeneralExtensions.RegExGenerator(@"^\s+$[\r\n]*", RegexOptions.Multiline).Replace(content, string.Empty);

            var errorMessage = new StringBuilder()
                .AppendLine($"CONTENT: {content}")
                .AppendLine($"URL: {oauthResponse.FinalUrl}")
                .AppendLine($"PARAMETERS: {oauthResponse.ServiceRequest.RequestParameters.GetJsonFromModel()}");

            throw new TestException(errorMessage.ToString());
        } else
        {
            // HTTP error response (4xx or 5xx status codes)
            // Provide detailed error information for troubleshooting OAuth configuration issues
            var errorMessage = new StringBuilder()
                .AppendLine($"CONTENT: {oauthResponse.Content}")
                .AppendLine($"URL: {oauthResponse.FinalUrl}")
                .AppendLine($"PARAMETERS: {oauthResponse.ServiceRequest.RequestParameters.GetJsonFromModel()}");

            throw new TestException(errorMessage.ToString());
        }
    }
}