using Newtonsoft.Json;

namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Provides methods for retrieving user session details from the authorization service.
/// </summary>
public class UserSessions
{
    /// <summary>
    /// Retrieves user session details by making a POST request to the user sessions endpoint.
    /// Ensures the base URI is correctly formatted and headers are set.
    /// Throws an exception if the response status is not OK or if the User Session ID is null or empty.
    /// </summary>
    /// <param name="token">The authorization token to be used in the request header (typically in "Bearer {token}" format).</param>
    /// <param name="applicationId">The application ID to be used in the request header to identify the target application.</param>
    /// <param name="tokenUri">The base URI for the token service (e.g., https://your-service.com).</param>
    /// <returns>A tuple containing the User Session ID and the full service response.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any required parameter (token, applicationId, tokenUri) is null or empty.</exception>
    /// <exception cref="Exception">Thrown when the response status is not OK.</exception>
    /// <exception cref="TestException">Thrown when the User Session ID is null or empty.</exception>
    /// <remarks>
    /// This method is typically called after obtaining an OAuth access token to establish a user session
    /// with the application. The session ID is used for subsequent authenticated requests.
    /// 
    /// Common usage:
    /// 1. Obtain access token using OAuth flow (ROPC, Client Credentials, etc.)
    /// 2. Call GetUserSessionDetails with the token and application ID
    /// 3. Use the returned session ID for application authentication
    /// </remarks>
    public static async Task<(string UserSessionId, GenericResponseModel response)> GetUserSessionDetails(
        string token,
        string applicationId,
        string tokenUri)
    {
        // Validate required parameters with detailed error messages
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(token))
        {
            errors.Add("- token: Cannot be null or empty. This should be the OAuth access token obtained from authentication flow (e.g., from OAuthToken.GetAccessTokenROPC()).");
        }

        if (string.IsNullOrWhiteSpace(applicationId))
        {
            errors.Add("- applicationId: Cannot be null or empty. This should be the unique identifier for your application (typically configured in AuthenticationSettings.OAUTH_ROPC_APPLICATION_ID).");
        }

        if (string.IsNullOrWhiteSpace(tokenUri))
        {
            errors.Add("- tokenUri: Cannot be null or empty. This should be the base URI of the user sessions service (e.g., 'https://your-service.com').");
        }

        if (errors.Count > 0)
        {
            throw new ArgumentNullException(
                nameof(token),
                new StringBuilder()
                    .AppendLine("One or more required parameters are null or empty:")
                    .AppendLine()
                    .AppendLine(string.Join("\n", errors))
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- OAuth authentication was not completed successfully before calling this method")
                    .AppendLine("- AuthenticationSettings are not properly initialized")
                    .AppendLine("- Missing configuration in .runsettings file")
                    .AppendLine("- Test setup method did not execute properly")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("1. Verify AuthenticationSettings values are loaded (check ClassInitialize method)")
                    .AppendLine("2. Ensure OAuth token was obtained successfully before calling GetUserSessionDetails")
                    .AppendLine("3. Check .runsettings file contains OAUTH_ROPC_APPLICATION_ID and token service URI")
                    .AppendLine("4. Verify test initialization completed without errors")
                    .ToString()
            );
        }

        var requestHeaders = new Dictionary<string, string>
        {
            { "Authorization", token },
            { "ApplicationId", applicationId }
        };
        var serviceRequest = new ServiceRequest
        {
            BaseUrl = tokenUri,
            Route = "Authorization/api/userSessions",
            Method = Method.Post,
        };

        // Ensure the base URI ends with a "/"
        if (!serviceRequest.BaseUrl!.EndsWith('/'))
        {
            serviceRequest.BaseUrl += "/";
        }

        // Prevent duplicated authorization paths within the monolithic service calls.
        if (serviceRequest.BaseUrl.EndsWith("/authorization/", StringComparison.OrdinalIgnoreCase) && serviceRequest.Route.StartsWith("authorization/", StringComparison.OrdinalIgnoreCase))
        {
            serviceRequest.BaseUrl = serviceRequest.BaseUrl.Replace("/authorization/", "", StringComparison.OrdinalIgnoreCase);
        }

        // Set request headers
        serviceRequest.Headers.AddDistinctRange(requestHeaders);

        var response = await serviceRequest.RunGenericResponseService(false, Formatting.None);
        var testUserInformation = response.DataSerialized.GetModelFromJson<UserSessionsData>();

        return testUserInformation is null || testUserInformation.UserSessionId.IsNullOrEmpty()
            ? throw new TestException(new StringBuilder()
                .AppendLine("User Session ID returned Null or Empty")
                .AppendLine()
                .AppendLine($"Request URL: {serviceRequest.BaseUrl}{serviceRequest.Route}")
                .AppendLine($"HttpStatusCode: {(int)response.Response.HttpStatusCode} {response.Response.HttpStatusCode}")
                .AppendLine($"Authorization Token: {(string.IsNullOrWhiteSpace(token) ? "NULL" : $"{token.Substring(0, Math.Min(20, token.Length))}...")}")
                .AppendLine($"Application ID: {applicationId}")
                .AppendLine()
                .AppendLine("Response Details:")
                .AppendLine(response.Response.Result.GetJsonFromModel(formatting: Formatting.None))
                .AppendLine()
                .AppendLine("- The request succeeded but the service returned no User Session ID")
                .AppendLine("- The Application ID may not be registered or recognized by this service")
                .AppendLine("- The token may have insufficient permissions to create a session for this application")
                .AppendLine()
                .AppendLine("Troubleshooting:")
                .AppendLine("1. Confirm the Application ID is registered in the authorization service")
                .AppendLine("2. Verify the token has the required scope/role for session creation")
                .AppendLine("3. Check the service response body above for any partial error detail").ToString())
            : (testUserInformation.UserSessionId, response);
    }
}