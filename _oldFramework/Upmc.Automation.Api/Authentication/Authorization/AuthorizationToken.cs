using System.Text.Json;
using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;
using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Service;

namespace Upmc.Automation.Api.Authentication.Authorization;

/// <summary>
/// Provides consumer-facing wrappers over <see cref="DelegatedAccessTokens.V1.Library.DelegatedAccessTokensLibrary"/>
/// that inject the required Authorization SF headers and extract the JWT string directly from each response,
/// matching the convenience pattern established by
/// <see cref="Upmc.Automation.Api.Authentication.OAuth.OAuthToken"/>.
/// Each endpoint has a raw-JWT variant and a pre-formatted Bearer variant.
/// </summary>
public static class AuthorizationToken
{
    private const string AuthorizationServiceInvalidResponseBodyMessage = "- The Authorization service request to the Policy Server did not return a valid response body";

    // -------------------------------------------------------------------------
    // Member Services Rep
    // -------------------------------------------------------------------------

    /// <summary>
    /// POST /api/delegatedaccesstokens — generates a delegated access token for a Member Services rep
    /// acting on behalf of a member and returns the raw JWT string.
    /// </summary>
    /// <param name="request">The member identifiers required to generate the token.</param>
    /// <param name="idToken">The caller's OAuth ID token used to populate the Authorization header.</param>
    /// <param name="baseUrl">Optional base URL override. Falls back to <c>AUTHORIZATION_SVC_BASE_URL</c> when null.</param>
    /// <param name="ocpApimSubscriptionKey">Optional override for the <c>Ocp-Apim-Subscription-Key</c> header. Falls back to <c>AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY</c> when null.</param>
    /// <param name="apiKey">Optional override for the <c>api-key</c> header. Falls back to <c>AUTHORIZATION_SVC_API_KEY</c> when null.</param>
    /// <param name="authorizationHeaderValue">Optional override for the full <c>Authorization</c> header value. Defaults to <c>Bearer {idToken}</c> when null.</param>
    /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
    /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
    /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log.</param>
    /// <param name="throwOnFailure">When <see langword="true"/> (default), throws a <see cref="TestException"/> on failure. When <see langword="false"/>, logs the error and returns <see cref="string.Empty"/>.</param>
    /// <returns>The JWT string from the response, or <see cref="string.Empty"/> when <paramref name="throwOnFailure"/> is <see langword="false"/> and the request fails.</returns>
    public static async Task<string> GetDelegatedAccessToken(
        GenerateDelegatedAccessTokenRequest request,
        string idToken,
        string baseUrl = null,
        string ocpApimSubscriptionKey = null,
        string apiKey = null,
        string authorizationHeaderValue = null,
        bool suppressLogging = false,
        bool allowNullData = false,
        bool displayUrls = false,
        bool throwOnFailure = true)
    {
        var response = await ExecuteDelegatedAccessTokenRequest<GenerateDelegatedAccessTokenResponse>(
            DelegatedAccessTokensService.GenerateDelegatedAccessToken(request, baseUrl), idToken, ocpApimSubscriptionKey, apiKey, authorizationHeaderValue, suppressLogging, allowNullData, displayUrls);

        if (response.Result?.Data == null)
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessToken failed: response data is null")
                .AppendLine()
                .AppendLine("This usually indicates:")
                .AppendLine(AuthorizationServiceInvalidResponseBodyMessage)
                .AppendLine("- Deserialization of the response failed")
                .AppendLine("- The service returned an unexpected response format")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  MedicalMemberIdWithTpa: {request.MedicalMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  DvMemberIdWithTpa: {request.DvMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  EmpiId: {request.EmpiId ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        if (string.IsNullOrWhiteSpace(response.Result.Data.Jwt))
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessToken failed: JWT is null or empty")
                .AppendLine()
                .AppendLine("The service responded successfully but did not return a JWT.")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  MedicalMemberIdWithTpa: {request.MedicalMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  DvMemberIdWithTpa: {request.DvMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  EmpiId: {request.EmpiId ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        return response.Result.Data.Jwt;
    }

    // -------------------------------------------------------------------------
    // Employer
    // -------------------------------------------------------------------------

    /// <summary>
    /// POST /api/delegatedaccesstokensforemployer — generates a delegated access token for an employer
    /// and returns the raw JWT string.
    /// </summary>
    /// <param name="request">The employer group identifiers required to generate the token.</param>
    /// <param name="idToken">The caller's OAuth ID token used to populate the Authorization header.</param>
    /// <param name="baseUrl">Optional base URL override. Falls back to <c>AUTHORIZATION_SVC_BASE_URL</c> when null.</param>
    /// <param name="ocpApimSubscriptionKey">Optional override for the <c>Ocp-Apim-Subscription-Key</c> header. Falls back to <c>AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY</c> when null.</param>
    /// <param name="apiKey">Optional override for the <c>api-key</c> header. Falls back to <c>AUTHORIZATION_SVC_API_KEY</c> when null.</param>
    /// <param name="authorizationHeaderValue">Optional override for the full <c>Authorization</c> header value. Defaults to <c>Bearer {idToken}</c> when null.</param>
    /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
    /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
    /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log.</param>
    /// <param name="throwOnFailure">When <see langword="true"/> (default), throws a <see cref="TestException"/> on failure. When <see langword="false"/>, logs the error and returns <see cref="string.Empty"/>.</param>
    /// <returns>The JWT string from the response, or <see cref="string.Empty"/> when <paramref name="throwOnFailure"/> is <see langword="false"/> and the request fails.</returns>
    public static async Task<string> GetDelegatedAccessTokenForEmployer(
        GenerateDelegatedAccessTokenForEmployerRequest request,
        string idToken,
        string baseUrl = null,
        string ocpApimSubscriptionKey = null,
        string apiKey = null,
        string authorizationHeaderValue = null,
        bool suppressLogging = false,
        bool allowNullData = false,
        bool displayUrls = false,
        bool throwOnFailure = true)
    {
        var response = await ExecuteDelegatedAccessTokenRequest<GenerateDelegatedAccessTokenForEmployerResponse>(
            DelegatedAccessTokensService.GenerateDelegatedAccessTokenForEmployer(request, baseUrl), idToken, ocpApimSubscriptionKey, apiKey, authorizationHeaderValue, suppressLogging, allowNullData, displayUrls);

        if (response.Result?.Data == null)
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessTokenForEmployer failed: response data is null")
                .AppendLine()
                .AppendLine("This usually indicates:")
                .AppendLine(AuthorizationServiceInvalidResponseBodyMessage)
                .AppendLine("- Deserialization of the response failed")
                .AppendLine("- The service returned an unexpected response format")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  GroupNumber: {request.GroupNumber ?? "NULL"}")
                .AppendLine($"  SubGroupNumber: {request.SubGroupNumber ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        if (string.IsNullOrWhiteSpace(response.Result.Data.Jwt))
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessTokenForEmployer failed: JWT is null or empty")
                .AppendLine()
                .AppendLine("The service responded successfully but did not return a JWT.")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  GroupNumber: {request.GroupNumber ?? "NULL"}")
                .AppendLine($"  SubGroupNumber: {request.SubGroupNumber ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        return response.Result.Data.Jwt;
    }

    // -------------------------------------------------------------------------
    // Associated Member
    // -------------------------------------------------------------------------

    /// <summary>
    /// POST /api/delegatedaccesstokensforassociatemember — generates a delegated access token for an
    /// associated member and returns the raw JWT string.
    /// </summary>
    /// <param name="request">The member identifier required to generate the token.</param>
    /// <param name="idToken">The caller's OAuth ID token used to populate the Authorization header.</param>
    /// <param name="baseUrl">Optional base URL override. Falls back to <c>AUTHORIZATION_SVC_BASE_URL</c> when null.</param>
    /// <param name="ocpApimSubscriptionKey">Optional override for the <c>Ocp-Apim-Subscription-Key</c> header. Falls back to <c>AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY</c> when null.</param>
    /// <param name="apiKey">Optional override for the <c>api-key</c> header. Falls back to <c>AUTHORIZATION_SVC_API_KEY</c> when null.</param>
    /// <param name="authorizationHeaderValue">Optional override for the full <c>Authorization</c> header value. Defaults to <c>Bearer {idToken}</c> when null.</param>
    /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
    /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
    /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log.</param>
    /// <param name="throwOnFailure">When <see langword="true"/> (default), throws a <see cref="TestException"/> on failure. When <see langword="false"/>, logs the error and returns <see cref="string.Empty"/>.</param>
    /// <returns>The JWT string from the response, or <see cref="string.Empty"/> when <paramref name="throwOnFailure"/> is <see langword="false"/> and the request fails.</returns>
    public static async Task<string> GetDelegatedAccessTokenForAssociatedMember(
        GenerateDATForAssociatedMemberRequest request,
        string idToken,
        string baseUrl = null,
        string ocpApimSubscriptionKey = null,
        string apiKey = null,
        string authorizationHeaderValue = null,
        bool suppressLogging = false,
        bool allowNullData = false,
        bool displayUrls = false,
        bool throwOnFailure = true)
    {
        var response = await ExecuteDelegatedAccessTokenRequest<GenerateDATForAssociatedMemberResponse>(
            DelegatedAccessTokensService.GenerateDelegatedAccessTokenForAssociatedMember(request, baseUrl), idToken, ocpApimSubscriptionKey, apiKey, authorizationHeaderValue, suppressLogging, allowNullData, displayUrls);

        if (response.Result?.Data == null)
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessTokenForAssociatedMember failed: response data is null")
                .AppendLine()
                .AppendLine("This usually indicates:")
                .AppendLine(AuthorizationServiceInvalidResponseBodyMessage)
                .AppendLine("- Deserialization of the response failed")
                .AppendLine("- The service returned an unexpected response format")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  MedicalMemberIdWithTpa: {request.MedicalMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        if (string.IsNullOrWhiteSpace(response.Result.Data.Jwt))
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessTokenForAssociatedMember failed: JWT is null or empty")
                .AppendLine()
                .AppendLine("The service responded successfully but did not return a JWT.")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  MedicalMemberIdWithTpa: {request.MedicalMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        return response.Result.Data.Jwt;
    }

    // -------------------------------------------------------------------------
    // Associated Medicaid CHIP Member
    // -------------------------------------------------------------------------

    /// <summary>
    /// POST /api/delegatedaccesstokensforassociatedmedicaidchipmember — generates a delegated access token
    /// for an associated Medicaid CHIP member and returns the raw JWT string.
    /// </summary>
    /// <param name="request">The member identifier required to generate the token.</param>
    /// <param name="idToken">The caller's OAuth ID token used to populate the Authorization header.</param>
    /// <param name="baseUrl">Optional base URL override. Falls back to <c>AUTHORIZATION_SVC_BASE_URL</c> when null.</param>
    /// <param name="ocpApimSubscriptionKey">Optional override for the <c>Ocp-Apim-Subscription-Key</c> header. Falls back to <c>AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY</c> when null.</param>
    /// <param name="apiKey">Optional override for the <c>api-key</c> header. Falls back to <c>AUTHORIZATION_SVC_API_KEY</c> when null.</param>
    /// <param name="authorizationHeaderValue">Optional override for the full <c>Authorization</c> header value. Defaults to <c>Bearer {idToken}</c> when null.</param>
    /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
    /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
    /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log.</param>
    /// <param name="throwOnFailure">When <see langword="true"/> (default), throws a <see cref="TestException"/> on failure. When <see langword="false"/>, logs the error and returns <see cref="string.Empty"/>.</param>
    /// <returns>The JWT string from the response, or <see cref="string.Empty"/> when <paramref name="throwOnFailure"/> is <see langword="false"/> and the request fails.</returns>
    public static async Task<string> GetDelegatedAccessTokenForAssociatedMedicaidChipMember(
        GenerateDATForAssociatedMedicaidChipMemberRequest request,
        string idToken,
        string baseUrl = null,
        string ocpApimSubscriptionKey = null,
        string apiKey = null,
        string authorizationHeaderValue = null,
        bool suppressLogging = false,
        bool allowNullData = false,
        bool displayUrls = false,
        bool throwOnFailure = true)
    {
        var response = await ExecuteDelegatedAccessTokenRequest<GenerateDATForAssociatedMedicaidChipMemberResponse>(
            DelegatedAccessTokensService.GenerateDelegatedAccessTokenForAssociatedMedicaidChipMember(request, baseUrl), idToken, ocpApimSubscriptionKey, apiKey, authorizationHeaderValue, suppressLogging, allowNullData, displayUrls);

        if (response.Result?.Data == null)
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessTokenForAssociatedMedicaidChipMember failed: response data is null")
                .AppendLine()
                .AppendLine("This usually indicates:")
                .AppendLine(AuthorizationServiceInvalidResponseBodyMessage)
                .AppendLine("- Deserialization of the response failed")
                .AppendLine("- The service returned an unexpected response format")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  MedicalMemberIdWithTpa: {request.MedicalMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        if (string.IsNullOrWhiteSpace(response.Result.Data.Jwt))
        {
            var message = new StringBuilder()
                .AppendLine("GetDelegatedAccessTokenForAssociatedMedicaidChipMember failed: JWT is null or empty")
                .AppendLine()
                .AppendLine("The service responded successfully but did not return a JWT.")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  MedicalMemberIdWithTpa: {request.MedicalMemberIdWithTpa ?? "NULL"}")
                .AppendLine($"  URL: {response.FinalUrl ?? "NULL"}")
                .AppendLine($"  HttpStatusCode: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                .AppendLine($"  Error Details: {GetResponseErrorDetails(response.Content)}")
                .AppendLine($"  Content: {response.Content ?? "NULL"}")
                .ToString();
            if (throwOnFailure)
            {
                throw new TestException(message);
            }

            TestLogs.Log.WriteLine(message);
            return string.Empty;
        }

        return response.Result.Data.Jwt;
    }

    // -------------------------------------------------------------------------
    // Core execution
    // -------------------------------------------------------------------------

    /// <summary>
    /// Core internal method that validates inputs, injects the required Authorization SF headers onto
    /// <paramref name="serviceRequest"/>, and executes it, returning a typed <see cref="Response{TResponse}"/>.
    /// All public methods in this class route through here, matching the pattern established by
    /// <see cref="Upmc.Automation.Api.Authentication.OAuth.OAuthToken.GetOAuthToken"/>.
    /// </summary>
    /// <typeparam name="TResponse">The strongly-typed response model to deserialize into.</typeparam>
    /// <param name="serviceRequest">The pre-built <see cref="ServiceRequest"/> from <see cref="DelegatedAccessTokensService"/>.</param>
    /// <param name="idToken">The caller's OAuth ID token. Used to build the <c>Authorization</c> header as <c>Bearer {idToken}</c> unless <paramref name="authorizationHeaderValue"/> is provided.</param>
    /// <param name="ocpApimSubscriptionKey">Optional override for the <c>Ocp-Apim-Subscription-Key</c> header. Falls back to <c>AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY</c> when null.</param>
    /// <param name="apiKey">Optional override for the <c>api-key</c> header. Falls back to <c>AUTHORIZATION_SVC_API_KEY</c> when null.</param>
    /// <param name="authorizationHeaderValue">Optional override for the full <c>Authorization</c> header value. Defaults to <c>Bearer {idToken}</c> when null.</param>
    /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
    /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
    /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log.</param>
    /// <returns>A <see cref="Response{TResponse}"/> containing the deserialized response data.</returns>
    private static async Task<Response<TResponse>> ExecuteDelegatedAccessTokenRequest<TResponse>(
        ServiceRequest serviceRequest,
        string idToken,
        string ocpApimSubscriptionKey = null,
        string apiKey = null,
        string authorizationHeaderValue = null,
        bool suppressLogging = false,
        bool allowNullData = false,
        bool displayUrls = false) where TResponse : class
    {
        var effectiveOcpApimSubscriptionKey = ocpApimSubscriptionKey ?? AuthenticationSettings.AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY;
        var effectiveApiKey = apiKey ?? AuthenticationSettings.AUTHORIZATION_SVC_API_KEY;
        var effectiveAuthorizationHeader = authorizationHeaderValue ?? $"Bearer {idToken}";

        var nullParams = new Dictionary<string, string>
        {
            { nameof(idToken), idToken },
            { "AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY", effectiveOcpApimSubscriptionKey },
            { "AUTHORIZATION_SVC_API_KEY", effectiveApiKey }
        }
        .Where(kvp => string.IsNullOrWhiteSpace(kvp.Value))
        .Select(kvp => kvp.Key)
        .ToList();

        if (nullParams.Count > 0)
        {
            var error = new StringBuilder()
                .AppendLine("ExecuteDelegatedAccessTokenRequest failed: the following required values are null or empty:");

            nullParams.ForEach(p => error.AppendLine($"  {p}"));

            error
                .AppendLine()
                .AppendLine("Troubleshooting:")
                .AppendLine("- Ensure an OAuth ID token was obtained before calling this method")
                .AppendLine("- Verify AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY is set in your .runsettings file (or pass ocpApimSubscriptionKey directly)")
                .AppendLine("- Verify AUTHORIZATION_SVC_API_KEY is set in your .runsettings file (or pass apiKey directly)");

            throw new TestException(error.ToString());
        }

        serviceRequest.Headers.Add("Authorization", effectiveAuthorizationHeader);
        serviceRequest.Headers.Add("Ocp-Apim-Subscription-Key", effectiveOcpApimSubscriptionKey);
        serviceRequest.Headers.Add("api-key", effectiveApiKey);

        return await serviceRequest.Execute<TResponse>(suppressLogging, allowNullData, displayUrls);
    }

    private static string GetResponseErrorDetails(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return "NULL";
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;
            var details = new List<string>();

            if (root.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.String)
            {
                details.Add(message.GetString());
            }

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array)
            {
                details.AddRange(errors.EnumerateArray()
                    .Where(error => error.ValueKind == JsonValueKind.String)
                    .Select(error => error.GetString())
                    .Where(error => !string.IsNullOrWhiteSpace(error)));
            }

            return details.Count == 0 ? "No structured error details returned" : string.Join(Environment.NewLine + "  ", details);
        } catch (JsonException)
        {
            return "Unable to parse structured error details from the response body";
        }
    }
}

