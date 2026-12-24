using Upmc.Automation.Api.Authentication.OAuth;

namespace Upmc.Automation.Api.Tuf;

/// <summary>
/// Provides access to the Test User Finder search endpoint.
/// </summary>
public static class TufSearchClient
{
    /// <summary>
    /// Sends a search request to the Test User Finder API and deserializes the response.
    /// </summary>
    /// <param name="searchRequest">The Azure AI Search request body.</param>
    /// <param name="suppressLogging">When <see langword="true"/>, skips request and response logging.</param>
    /// <param name="allowNullData">When <see langword="true"/>, allows a null deserialized response.</param>
    /// <param name="displayUrls">When <see langword="true"/>, writes the resolved URL to the test log.</param>
    /// <returns>The TUF search response containing both the raw content and deserialized response model.</returns>
    public static async Task<Response<TufSearchResponse>> Search(
        TufSearchRequest searchRequest,
        bool suppressLogging = false,
        bool allowNullData = false,
        bool displayUrls = false)
    {
        ArgumentNullException.ThrowIfNull(searchRequest);

        var searchUrl = TestUserFinderSettings.TUF_SEARCH_API_URL;
        var missingSettings = new StringBuilder();

        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_SEARCH_API_URL), TestUserFinderSettings.TUF_SEARCH_API_URL);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OAUTH_BASE_URL), TestUserFinderSettings.TUF_OAUTH_BASE_URL);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OAUTH_CLIENT_ID), TestUserFinderSettings.TUF_OAUTH_CLIENT_ID);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OAUTH_POLICY_NAME), TestUserFinderSettings.TUF_OAUTH_POLICY_NAME);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OAUTH_PROMPT), TestUserFinderSettings.TUF_OAUTH_PROMPT);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OAUTH_SCOPE), TestUserFinderSettings.TUF_OAUTH_SCOPE);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OAUTH_TENANT_ID), TestUserFinderSettings.TUF_OAUTH_TENANT_ID);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_USERNAME), TestUserFinderSettings.TUF_USERNAME);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_PASSWORD), TestUserFinderSettings.TUF_PASSWORD);
        AppendMissingSetting(missingSettings, nameof(TestUserFinderSettings.TUF_OCP_APIM_SUBSCRIPTION_KEY), TestUserFinderSettings.TUF_OCP_APIM_SUBSCRIPTION_KEY);

        if (missingSettings.Length > 0)
        {
            TestLogs.Log.Info(new StringBuilder()
                .Append("The following Test User Finder settings are null or empty: ")
                .Append(missingSettings)
                .Append(". Double-check your runsettings, confirm the proper variable groups are referenced, ")
                .Append("and make sure the settings are applied during assembly or class initialization, then try again.")
                .ToString());
            return new Response<TufSearchResponse>();
        }

        var bearer = await OAuthToken.GetIdTokenB2C(new OAuthB2C
        {
            BaseUrl = TestUserFinderSettings.TUF_OAUTH_BASE_URL,
            ClientId = TestUserFinderSettings.TUF_OAUTH_CLIENT_ID,
            PolicyName = TestUserFinderSettings.TUF_OAUTH_POLICY_NAME,
            Prompt = TestUserFinderSettings.TUF_OAUTH_PROMPT,
            Scope = TestUserFinderSettings.TUF_OAUTH_SCOPE,
            TenantId = TestUserFinderSettings.TUF_OAUTH_TENANT_ID,
            UserName = TestUserFinderSettings.TUF_USERNAME,
            Password = TestUserFinderSettings.TUF_PASSWORD
        });

        if (string.IsNullOrWhiteSpace(bearer) || !TokenValidation.IsTokenValid(bearer))
        {
            TestLogs.Log.Info(new StringBuilder()
                .Append("The Test User Finder bearer token is null, empty, or expired. ")
                .Append("Double-check your runsettings, confirm the proper variable groups are referenced, ")
                .Append("and make sure the settings are applied during assembly or class initialization, then try again.")
                .ToString());
            return new Response<TufSearchResponse>();
        }

        var request = new ServiceRequest
        {
            AbsoluteUrl = searchUrl,
            Method = Method.Post,
            DataObject = searchRequest,
            Headers =
            {
                ["Authorization"] = $"Bearer {bearer}",
                ["Ocp-Apim-Subscription-Key"] = TestUserFinderSettings.TUF_OCP_APIM_SUBSCRIPTION_KEY
            },
            UseHttpClient = true
        };

        var response = await request.Execute<TufSearchResponse>(suppressLogging, allowNullData, displayUrls);
        var hasExpectedStatus = response.HttpStatusCode == HttpStatusCode.OK;
        var hasResults = response.Result?.Data?.Value is { Count: > 0 };

        if (hasExpectedStatus && hasResults)
        {
            return response;
        }

        TestLogs.Log.Info(new StringBuilder()
            .Append("TUF search returned no usable results. ")
            .Append("Status: ")
            .Append(response.HttpStatusCode)
            .Append("; Result count: ")
            .Append(response.Result?.Data?.Value?.Count ?? 0)
            .Append("; URL: ")
            .Append(response.FinalUrl)
            .ToString());

        response.Result ??= new Result<TufSearchResponse>(
            response.HttpResponseMessage ?? new HttpResponseMessage(response.HttpStatusCode),
            new TufSearchResponse(),
            allowNullData: true);
        response.Result.Data = new TufSearchResponse();

        return response;
    }

    private static void AppendMissingSetting(StringBuilder missingSettings, string settingName, string settingValue)
    {
        if (!string.IsNullOrWhiteSpace(settingValue))
        {
            return;
        }

        if (missingSettings.Length > 0)
        {
            missingSettings.Append(", ");
        }

        missingSettings.Append(settingName);
    }
}
