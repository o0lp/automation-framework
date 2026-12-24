namespace Upmc.Automation.Api.LaunchDarkly.Extensions;

using Models;
using System.Text.Json;

/// <summary>
/// Provides extension methods on <see cref="FeatureFlag"/> for fetching and evaluating LaunchDarkly feature flags.
/// </summary>
/// <remarks>
/// <para>
/// All methods call the LaunchDarkly REST API v2 (<c>GET /api/v2/flags/{projectKey}/{flagKey}</c>)
/// and derive their result from the returned <see cref="FeatureFlagResponse"/> model.
/// Authentication and base URL are read from <see cref="LaunchDarklySettings"/>.
/// </para>
/// <para>
/// These methods use the C# 14 extension block syntax so they appear directly on <see cref="FeatureFlag"/>
/// instances without requiring an import of this namespace at the call site — as long as the
/// using directive for <c>Upmc.Automation.Api.LaunchDarkly.Extensions</c> is present.
/// </para>
/// <para>
/// <b>Variation resolution:</b> all value-getter methods (<see cref="GetBoolValue"/>,
/// <see cref="GetStringValue"/>, <see cref="GetIntValue"/>, <see cref="GetJsonValue{T}"/>)
/// derive the served variation from the environment-scoped configuration, following
/// the same evaluation order as LaunchDarkly:
/// <list type="number">
/// <item><description>If <see cref="FeatureFlagEnvironment.on"/> is <see langword="false"/>, the
/// <c>offVariation</c> is served immediately.</description></item>
/// <item><description>If any prerequisite flag is not serving its required variation
/// (checked via <c>environments[env].fallthrough.variation</c>), the <c>offVariation</c>
/// is served.</description></item>
/// <item><description>Otherwise, <c>environments[env].fallthrough.variation</c> is served
/// as the on-variation.</description></item>
/// </list>
/// These methods do <em>not</em> independently check the enabled/disabled state before
/// reading a value; call <see cref="IsFlagOn"/> separately when that guard is needed.
/// </para>
/// <para>
/// <b>Typical usage:</b>
/// <code>
/// var flag = new FeatureFlag { FlagKey = "my-feature-flag" };
///
/// // Is it on?
/// bool isOn = await flag.IsFlagOn();
///
/// // Read typed values
/// bool   boolVal   = await flag.GetBoolValue();
/// string strVal    = await flag.GetStringValue();
/// int    intVal    = await flag.GetIntValue();
/// MyDto  jsonVal   = await flag.GetJsonValue&lt;MyDto&gt;();
/// </code>
/// </para>
/// </remarks>
public static class FeatureFlagExtensions
{
    extension(FeatureFlag flag)
    {
        /// <summary>
        /// Fetches the full <see cref="FeatureFlagResponse"/> record for this flag from the LaunchDarkly API.
        /// </summary>
        /// <param name="expands">
        /// A comma-separated list of additional fields to include in the response.
        /// Supported values include <c>migrationSettings</c>. Defaults to <c>"migrationSettings"</c>.
        /// </param>
        /// <param name="filterEnvironment">
        /// When <see langword="true"/> (default), the response is scoped to <see cref="FeatureFlag.Environment"/>
        /// (falling back to <see cref="LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY"/> when empty),
        /// so only that environment's configuration is included in <see cref="FeatureFlagResponse.environments"/>.
        /// When <see langword="false"/>, all environments are returned.
        /// </param>
        /// <param name="suppressLogging">
        /// When <see langword="true"/> (default), request and response details are not written to the
        /// test log. Set to <see langword="false"/> to see full HTTP diagnostics. A warning is still
        /// logged if LaunchDarkly reports an invalid API key.
        /// </param>
        /// <returns>
        /// The deserialized response on success. On an unsuccessful HTTP status, returns a non-null response
        /// with <see cref="FeatureFlagResponse.IsSuccessStatusCode"/> false, the status and raw content,
        /// false boolean properties, and empty environments and collections. Other fields may be null.
        /// Check the status before treating the response as flag data.
        /// </returns>
        /// <example>
        /// <code>
        /// var ff = new FeatureFlag { FlagKey = "checkout-v2", Environment = "ci" };
        /// FeatureFlagResponse response = await ff.GetFeatureFlag();
        /// Console.WriteLine(response.name);   // "Checkout V2"
        /// Console.WriteLine(response.kind);   // "boolean"
        /// </code>
        /// </example>
        public async Task<FeatureFlagResponse> GetFeatureFlag(
            string expands = "migrationSettings",
            bool filterEnvironment = true,
            bool suppressLogging = true) => await GetFeatureFlagByFlagKey(flag, expands, filterEnvironment, suppressLogging);

        /// <summary>
        /// Determines whether this flag is enabled (on) in its configured environment.
        /// </summary>
        /// <param name="defaultValue">
        /// The value returned when any error occurs (API failure, missing environments map).
        /// Defaults to <see langword="false"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when <see cref="FeatureFlagEnvironment.on"/> is <see langword="true"/>
        /// for <see cref="FeatureFlag.Environment"/>; <see langword="false"/> when the flag is off, the
        /// environment key is not present in the response, or the environments map is <see langword="null"/>;
        /// or <paramref name="defaultValue"/> if any exception is encountered.
        /// </returns>
        /// <remarks>
        /// This method calls <see cref="GetFeatureFlag"/> with <c>filterEnvironment: true</c>,
        /// so the API request is scoped to <see cref="FeatureFlag.Environment"/> automatically.
        /// All exceptions are caught internally; set <c>suppressLogging: false</c> on
        /// <see cref="GetFeatureFlag"/> to surface HTTP diagnostics when diagnosing failures.
        /// </remarks>
        /// <example>
        /// <code>
        /// var ff = new FF { FlagKey = "dark-mode", Environment = "production" };
        /// if (await ff.IsFlagOn(defaultValue: false))
        ///     Console.WriteLine("Dark mode is enabled in production.");
        /// </code>
        /// </example>
        public async Task<bool> IsFlagOn(bool defaultValue = false)
        {
            try
            {
                var featureFlag = await flag.GetFeatureFlag();

                if (featureFlag?.environments != null && featureFlag.environments.ContainsKey(flag.Environment))
                {
                    return featureFlag.environments.TryGetValue(flag.Environment, out var env) && env.on;
                }

                var available = featureFlag?.environments == null
                    ? "none (environments map is null)"
                    : string.Join(", ", featureFlag.environments.Keys.Select(k => $"'{k}'"));

                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.IsFlagOn]")
                    .AppendLine($"  Flag       : '{flag.FlagKey}'")
                    .AppendLine($"  Project    : '{flag.ProjectKey}'")
                    .AppendLine($"  Env        : '{flag.Environment}' was not found in the flag's environments.")
                    .AppendLine($"  Available  : {available}")
                    .AppendLine($"  Default    : {defaultValue}")
                    .ToString());
                return defaultValue;
            } catch (Exception ex)
            {
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.IsFlagOn]")
                    .AppendLine($"  Flag    : '{flag.FlagKey}'")
                    .AppendLine($"  Project : '{flag.ProjectKey}'")
                    .AppendLine($"  Env     : '{flag.Environment}'")
                    .AppendLine($"  Default : {defaultValue}")
                    .AppendLine($"  Error   : {ex.Message}")
                    .ToString());
                return defaultValue;
            }
        }

        /// <summary>
        /// Determines whether this flag is disabled (off) in its configured environment.
        /// </summary>
        /// <param name="defaultValue">
        /// The value returned when any error occurs (API failure, missing environments map).
        /// Defaults to <see langword="false"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when the flag is off or absent; <see langword="false"/> when it is on;
        /// or <paramref name="defaultValue"/> if any exception is encountered.
        /// This is the logical inverse of <see cref="IsFlagOn"/>.
        /// </returns>
        /// <remarks>
        /// All exceptions are caught internally via <see cref="IsFlagOn"/>;
        /// set <c>suppressLogging: false</c> on <see cref="GetFeatureFlag"/> to surface
        /// HTTP diagnostics when diagnosing failures.
        /// </remarks>
        /// <example>
        /// <code>
        /// var ff = new FF { FlagKey = "maintenance-mode" };
        /// if (await ff.IsFlagOff(defaultValue: true))
        ///     Console.WriteLine("Site is operating normally.");
        /// </code>
        /// </example>
        public async Task<bool> IsFlagOff(bool defaultValue = true) => !await flag.IsFlagOn(!defaultValue);

        /// <summary>
        /// Gets the on-variation value of this flag as a <see cref="bool"/>.
        /// </summary>
        /// <param name="defaultValue">
        /// The value returned when any error occurs (API failure, missing variations,
        /// or invalid conversion). Defaults to <see langword="false"/>.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> value of the variation resolved for <see cref="FeatureFlag.Environment"/>
        /// (via <c>environments[env].fallthrough.variation</c>, accounting for <c>env.on</c> and
        /// prerequisites), or <paramref name="defaultValue"/> if any exception is encountered.
        /// </returns>
        /// <remarks>
        /// Evaluation follows the LaunchDarkly order: off-state → prerequisites → fallthrough.
        /// All exceptions are caught internally; set <c>suppressLogging: false</c> on
        /// <see cref="GetFeatureFlag"/> to surface HTTP diagnostics when diagnosing failures.
        /// </remarks>
        /// <example>
        /// <code>
        /// var ff = new FF { FlagKey = "new-checkout-flow" };
        /// bool enabled = await ff.GetBoolValue(defaultValue: false);
        /// </code>
        /// </example>
        public async Task<bool> GetBoolValue(bool defaultValue = false)
        {
            try
            {
                var featureFlag = await flag.GetFeatureFlag();
                var raw = await ResolveVariationValue(featureFlag, flag);
                return Convert.ToBoolean(raw);
            } catch (Exception ex)
            {
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.GetBoolValue]")
                    .AppendLine($"  Flag    : '{flag.FlagKey}'")
                    .AppendLine($"  Project : '{flag.ProjectKey}'")
                    .AppendLine($"  Default : {defaultValue}")
                    .AppendLine($"  Error   : {ex.Message}")
                    .ToString());
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets the on-variation value of this flag as a <see cref="string"/>.
        /// </summary>
        /// <param name="defaultValue">
        /// The value returned when any error occurs (API failure, missing variations).
        /// Defaults to <see cref="string.Empty"/>.
        /// </param>
        /// <returns>
        /// The <see cref="string"/> value of the variation resolved for <see cref="FeatureFlag.Environment"/>
        /// (via <c>environments[env].fallthrough.variation</c>, accounting for <c>env.on</c> and
        /// prerequisites), or <paramref name="defaultValue"/> if any exception is encountered.
        /// </returns>
        /// <remarks>
        /// Evaluation follows the LaunchDarkly order: off-state → prerequisites → fallthrough.
        /// All exceptions are caught internally; set <c>suppressLogging: false</c> on
        /// <see cref="GetFeatureFlag"/> to surface HTTP diagnostics when diagnosing failures.
        /// </remarks>
        /// <example>
        /// <code>
        /// var ff = new FF { FlagKey = "api-version-override" };
        /// string version = await ff.GetStringValue(defaultValue: "v1");  // e.g. "v3"
        /// </code>
        /// </example>
        public async Task<string> GetStringValue(string defaultValue = "")
        {
            try
            {
                var featureFlag = await flag.GetFeatureFlag();
                var raw = await ResolveVariationValue(featureFlag, flag);
                return raw?.ToString() ?? defaultValue;
            } catch (Exception ex)
            {
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.GetStringValue]")
                    .AppendLine($"  Flag    : '{flag.FlagKey}'")
                    .AppendLine($"  Project : '{flag.ProjectKey}'")
                    .AppendLine($"  Default : \"{defaultValue}\"")
                    .AppendLine($"  Error   : {ex.Message}")
                    .ToString());
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets the on-variation value of this flag as an <see cref="int"/>.
        /// </summary>
        /// <param name="defaultValue">
        /// The value returned when any error occurs (API failure, missing variations,
        /// or invalid conversion). Defaults to <c>0</c>.
        /// </param>
        /// <returns>
        /// The <see cref="int"/> value of the variation resolved for <see cref="FeatureFlag.Environment"/>
        /// (via <c>environments[env].fallthrough.variation</c>, accounting for <c>env.on</c> and
        /// prerequisites), or <paramref name="defaultValue"/> if any exception is encountered.
        /// </returns>
        /// <remarks>
        /// Evaluation follows the LaunchDarkly order: off-state → prerequisites → fallthrough.
        /// All exceptions are caught internally; set <c>suppressLogging: false</c> on
        /// <see cref="GetFeatureFlag"/> to surface HTTP diagnostics when diagnosing failures.
        /// </remarks>
        /// <example>
        /// <code>
        /// var ff = new FF { FlagKey = "max-retry-count" };
        /// int retries = await ff.GetIntValue(defaultValue: 1);  // e.g. 3
        /// </code>
        /// </example>
        public async Task<int> GetIntValue(int defaultValue = 0)
        {
            try
            {
                var featureFlag = await flag.GetFeatureFlag();
                var raw = await ResolveVariationValue(featureFlag, flag);
                return Convert.ToInt32(raw);
            } catch (Exception ex)
            {
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.GetIntValue]")
                    .AppendLine($"  Flag    : '{flag.FlagKey}'")
                    .AppendLine($"  Project : '{flag.ProjectKey}'")
                    .AppendLine($"  Default : {defaultValue}")
                    .AppendLine($"  Error   : {ex.Message}")
                    .ToString());
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets the on-variation value of this flag deserialized as <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">
        /// The target type to deserialize the JSON variation value into.
        /// Must be a type that <see cref="System.Text.Json.JsonSerializer"/> can deserialize.
        /// </typeparam>
        /// <param name="defaultValue">
        /// The value returned when any error occurs (API failure, missing variations,
        /// or deserialization failure).
        /// </param>
        /// <returns>
        /// A <typeparamref name="T"/> instance deserialized from the raw JSON value stored in
        /// <c>variations[resolvedIndex].value</c>, read directly from the HTTP response body
        /// via <see cref="System.Text.Json.JsonDocument"/>.
        /// Returns <paramref name="defaultValue"/> if any exception is encountered or the
        /// resolved variation index is out of range.
        /// </returns>
        /// <remarks>
        /// Use this method for flags whose variation type is set to <c>json</c> in LaunchDarkly.
        /// The variation index is resolved using the same LaunchDarkly evaluation order as all
        /// other value-getters: off-state → prerequisites → fallthrough.
        /// The variation value is read directly from the raw HTTP response body (<c>featureFlag.Content</c>)
        /// rather than the ServiceStack-deserialized model, because ServiceStack encodes nested
        /// JSON objects as JSV (unquoted property names) in <c>object</c>-typed fields, which
        /// <see cref="System.Text.Json.JsonSerializer"/> cannot parse.
        /// All exceptions are caught internally; set <c>suppressLogging: false</c> on
        /// <see cref="GetFeatureFlag"/> to surface HTTP diagnostics when diagnosing failures.
        /// </remarks>
        /// <example>
        /// <code>
        /// var ff = new FF { FlagKey = "payment-config" };
        /// PaymentConfig config = await ff.GetJsonValue&lt;PaymentConfig&gt;(defaultValue: new PaymentConfig());
        /// Console.WriteLine(config.Provider);   // e.g. "Stripe"
        /// </code>
        /// </example>
        public async Task<T> GetJsonValue<T>(T defaultValue = default)
        {
            try
            {
                var featureFlag = await flag.GetFeatureFlag();

                // ServiceStack uses JSV (not JSON) when deserializing object-typed properties,
                // so variation.value for a JSON-type flag arrives as an unquoted JSV string
                // (e.g. {Discounts:{clothing:0.5}}) which System.Text.Json cannot parse.
                // We bypass the already-deserialized model entirely and read the variation
                // value directly from the raw HTTP response JSON stored in featureFlag.Content.
                var variationIndex = await ResolveVariationIndex(featureFlag, flag);

                using var doc = JsonDocument.Parse(featureFlag.Content);
                var root = doc.RootElement;
                var variations = root.GetProperty("variations");

                if (variationIndex < 0 || variationIndex >= variations.GetArrayLength())
                {
                    TestLogs.Log?.Warning(new StringBuilder()
                        .AppendLine($"[FeatureFlagExtensions.GetJsonValue<{typeof(T).Name}>]")
                        .AppendLine($"  Flag    : '{flag.FlagKey}'")
                        .AppendLine($"  Project : '{flag.ProjectKey}'")
                        .AppendLine($"  Env     : '{flag.Environment}'")
                        .AppendLine($"  Index   : {variationIndex}")
                        .AppendLine($"  Error   : Variation index is out of range.")
                        .ToString());
                    return defaultValue;
                }

                var valueElement = variations[variationIndex].GetProperty("value");
                var json = valueElement.GetRawText();

                TestLogs.Log?.Info(new StringBuilder()
                    .AppendLine($"[FeatureFlagExtensions.GetJsonValue<{typeof(T).Name}>]")
                    .AppendLine($"  Flag    : '{flag.FlagKey}'")
                    .AppendLine($"  Project : '{flag.ProjectKey}'")
                    .AppendLine($"  Env     : '{flag.Environment}'")
                    .AppendLine($"  Index   : {variationIndex}")
                    .AppendLine($"  Value   : {json}")
                    .ToString());

                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            } catch (Exception ex)
            {
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine($"[FeatureFlagExtensions.GetJsonValue<{typeof(T).Name}>]")
                    .AppendLine($"  Flag    : '{flag.FlagKey}'")
                    .AppendLine($"  Project : '{flag.ProjectKey}'")
                    .AppendLine($"  Error   : {ex.Message}")
                    .ToString());
                return defaultValue;
            }
        }
    }

    /// <summary>
    /// Issues a <c>GET /api/v2/flags/{projectKey}/{flagKey}</c> request to the LaunchDarkly API
    /// and returns the deserialized <see cref="FeatureFlagResponse"/>.
    /// </summary>
    /// <param name="flag">
    /// The <see cref="FeatureFlag"/> instance that supplies <see cref="FeatureFlag.ProjectKey"/>,
    /// <see cref="FeatureFlag.FlagKey"/>, and <see cref="FeatureFlag.Environment"/>.
    /// </param>
    /// <param name="expands">
    /// Comma-separated fields to expand in the response (e.g. <c>"migrationSettings"</c>).
    /// Passed as the <c>expand</c> query parameter.
    /// </param>
    /// <param name="filterEnvironment">
    /// When <see langword="true"/>, the <c>env</c> query parameter is set to
    /// <see cref="FeatureFlag.Environment"/> (falling back to
    /// <see cref="LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY"/> when empty),
    /// scoping the response to a single environment.
    /// When <see langword="false"/>, the <c>env</c> parameter is omitted and all
    /// environments are returned.
    /// </param>
    /// <param name="suppressLogging">
    /// Forwarded to <c>Execute&lt;FeatureFlag&gt;</c> to control request/response logging.
    /// </param>
    /// <returns>The <see cref="FeatureFlagResponse"/> from the API response.</returns>
    private static async Task<FeatureFlagResponse> GetFeatureFlagByFlagKey(
        FeatureFlag flag,
        string expands,
        bool filterEnvironment,
        bool suppressLogging)
    {
        var environment = true switch
        {
            { } when filterEnvironment && flag.Environment.IsNullOrEmpty() => LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY,
            { } when filterEnvironment => flag.Environment,
            _ => ""
        };
        var flagKey = flag.FlagKey;
        var projectKey = flag.ProjectKey;
        var request = new ServiceRequest
        {
            Route = $"flags/{projectKey}/{flagKey}",
            Method = Method.Get,
            BaseUrl = LaunchDarklySettings.LAUNCH_DARKLY_API_URL,
            Headers = new Dictionary<string, string>
            {
                { "Authorization", LaunchDarklySettings.LAUNCH_DARKLY_API_KEY }
            },
            QueryParams = new Dictionary<string, string>
            {
                {"env", environment},
                {"expand", expands}
            }
        };
        var response = await request.Execute<FeatureFlagResponse>(suppressLogging: suppressLogging);

        if (response.HttpStatusCode == HttpStatusCode.Unauthorized && IsInvalidApiKeyResponse(response.Content))
        {
            TestLogs.Log.Warning(new StringBuilder()
                .AppendLine("LaunchDarkly rejected the API key (401 Unauthorized: Invalid key). ")
                .AppendLine(
                    "Double-check LAUNCH_DARKLY_API_KEY and compare it with the key in LaunchDarkly authorization settings: ")
                .AppendLine("https://app.launchdarkly.com/settings/authorization/. Do not share or log the API key.")
                .ToString());
        }

        switch (true)
        {
            case { } when !response.IsSuccessStatusCode:
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.GetFeatureFlagByFlagKey]")
                    .AppendLine($"  Flag       : '{flagKey}'")
                    .AppendLine($"  Project    : '{projectKey}'")
                    .AppendLine($"  Environment: '{environment}'")
                    .AppendLine($"  HTTP Status: {(int)response.HttpStatusCode} {response.HttpStatusCode}")
                    .AppendLine($"  URL        : {response.FinalUrl}")
                    .AppendLine($"  Status     : {response.ResponseStatus}")
                    .AppendLine($"  Body       : {response.Content}")
                    .ToString());

                return new FeatureFlagResponse
                {
                    Content = response.Content,
                    HttpStatusCode = response.HttpStatusCode,
                    key = flagKey,
                    environments = new Dictionary<string, FeatureFlagEnvironment>(),
                    variations = [],
                    tags = [],
                    goalIds = []
                };
            default:
                var featureFlagByFlagKey = response.Result.Data
                    ?? throw new TestException($"LaunchDarkly returned HTTP {(int)response.HttpStatusCode} for flag '{flagKey}', but the response did not contain usable flag data.");

                featureFlagByFlagKey.Content = response.Content;
                featureFlagByFlagKey.HttpStatusCode = response.HttpStatusCode;
                return featureFlagByFlagKey;
        }
    }

    private static bool IsInvalidApiKeyResponse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;
            return root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("code", out var code)
                && code.ValueKind == JsonValueKind.String
                && code.GetString() == "unauthorized"
                && root.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                && message.GetString() == "Invalid key";
        } catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>
    /// Resolves the zero-based variation index for a flag in a specific environment,
    /// following the same rules as LaunchDarkly: off-state, prerequisites, then fallthrough.
    /// Used by <see cref="GetJsonValue{T}"/> so it can read the variation value directly
    /// from the raw JSON string, bypassing ServiceStack's JSV-encoded <c>object</c> field.
    /// </summary>
    /// <param name="flagResponse">The fetched <see cref="FeatureFlagResponse"/>.</param>
    /// <param name="flag">The <see cref="FeatureFlag"/> being evaluated.</param>
    /// <returns>The zero-based index into <c>variations[]</c> that should be served.</returns>
    private static async Task<int> ResolveVariationIndex(
        FeatureFlagResponse flagResponse,
        FeatureFlag flag)
    {
        if (flagResponse?.environments == null
            || !flagResponse.environments.TryGetValue(flag.Environment, out var env))
        {
            return flagResponse?.environments?
                .Values.FirstOrDefault()?.fallthrough?.variation ?? 0;
        }

        if (!env.on)
        {
            return env.offVariation;
        }

        if (env.prerequisites is { Length: > 0 })
        {
            var prereqsMet = await ArePrerequisitesMet(flag, env, suppressLogging: true);
            if (!prereqsMet)
            {
                return env.offVariation;
            }
        }

        return env.fallthrough?.variation ?? 0;
    }

    /// <summary>
    /// Resolves the correct variation value to return for a flag, following the LaunchDarkly
    /// evaluation order for the configured environment:
    /// <list type="number">
    /// <item><description>If <see cref="FeatureFlagEnvironment.on"/> is <see langword="false"/>,
    /// returns the <c>offVariation</c> value immediately.</description></item>
    /// <item><description>If prerequisites are defined and any is not met, returns the
    /// <c>offVariation</c> value.</description></item>
    /// <item><description>Otherwise, returns the <c>fallthrough.variation</c> value.</description></item>
    /// </list>
    /// </summary>
    /// <param name="flagResponse">The fetched <see cref="FeatureFlagResponse"/>.</param>
    /// <param name="flag">The <see cref="FeatureFlag"/> being evaluated.</param>
    /// <returns>
    /// The <see cref="object"/> variation value for the resolved path.
    /// </returns>
    private static async Task<object> ResolveVariationValue(
        FeatureFlagResponse flagResponse,
        FeatureFlag flag)
    {
        TestLogs.Log?.Info(new StringBuilder()
            .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
            .AppendLine($"  Flag    : '{flag.FlagKey}'")
            .AppendLine($"  Project : '{flag.ProjectKey}'")
            .AppendLine($"  Env     : '{flag.Environment}'")
            .AppendLine("  Status  : Evaluating flag variation...")
            .ToString());

        if (flagResponse?.environments == null
            || !flagResponse.environments.TryGetValue(flag.Environment, out var env))
        {
            TestLogs.Log?.Info(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
                .AppendLine($"  Flag    : '{flag.FlagKey}'")
                .AppendLine($"  Env     : '{flag.Environment}'")
                .AppendLine("  Status  : Environment not found in response — serving onVariation.")
                .ToString());
            return GetOnVariationValue(flagResponse, flag);
        }

        // env.on = false means the flag is disabled in this environment.
        // LaunchDarkly serves offVariation immediately — no prerequisite or fallthrough evaluation.
        if (!env.on)
        {
            TestLogs.Log?.Info(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
                .AppendLine($"  Flag    : '{flag.FlagKey}'")
                .AppendLine($"  Project : '{flag.ProjectKey}'")
                .AppendLine($"  Env     : '{flag.Environment}'")
                .AppendLine("  Status  : Flag is OFF in this environment — serving offVariation.")
                .ToString());
            return GetOffVariationValue(flagResponse, flag, env);
        }

        if (env.prerequisites is not { Length: > 0 })
        {
            TestLogs.Log?.Info(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
                .AppendLine($"  Flag    : '{flag.FlagKey}'")
                .AppendLine("  Prereqs : None — serving onVariation.")
                .ToString());
            return GetOnVariationValue(flagResponse, flag);
        }

        TestLogs.Log?.Info(new StringBuilder()
            .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
            .AppendLine($"  Flag    : '{flag.FlagKey}'")
            .AppendLine($"  Prereqs : {env.prerequisites.Length} prerequisite(s) found — evaluating...")
            .ToString());

        var prereqsMet = await ArePrerequisitesMet(flag, env, suppressLogging: true);

        if (!prereqsMet)
        {
            TestLogs.Log?.Info(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
                .AppendLine($"  Flag    : '{flag.FlagKey}'")
                .AppendLine("  Prereqs : Not all met — serving offVariation.")
                .ToString());
            return GetOffVariationValue(flagResponse, flag, env);
        }

        TestLogs.Log?.Info(new StringBuilder()
            .AppendLine("[FeatureFlagExtensions.ResolveVariationValue]")
            .AppendLine($"  Flag    : '{flag.FlagKey}'")
            .AppendLine("  Prereqs : All met — serving onVariation.")
            .ToString());
        return GetOnVariationValue(flagResponse, flag);
    }

    /// <summary>
    /// Checks whether all prerequisites defined for this flag in the given environment are met.
    /// For each prerequisite, fetches the prerequisite flag and verifies that its
    /// <c>environments[env].fallthrough.variation</c> matches the required variation index
    /// specified in <see cref="FeatureFlagPrerequisite.variation"/>.
    /// </summary>
    /// <param name="flag">The <see cref="FeatureFlag"/> whose prerequisites should be evaluated.</param>
    /// <param name="env">The resolved <see cref="FeatureFlagEnvironment"/> for the flag.</param>
    /// <param name="suppressLogging">Forwarded to inner flag fetches to control HTTP logging.</param>
    /// <returns>
    /// <see langword="true"/> when all prerequisites are met or there are none;
    /// <see langword="false"/> when any prerequisite is not met.
    /// </returns>
    private static async Task<bool> ArePrerequisitesMet(
        FeatureFlag flag,
        FeatureFlagEnvironment env,
        bool suppressLogging)
    {
        if (env.prerequisites == null || env.prerequisites.Length == 0)
        {
            return true;
        }

        TestLogs.Log?.Info(new StringBuilder()
            .AppendLine("[FeatureFlagExtensions.ArePrerequisitesMet]")
            .AppendLine($"  Flag    : '{flag.FlagKey}'")
            .AppendLine($"  Project : '{flag.ProjectKey}'")
            .AppendLine($"  Env     : '{flag.Environment}'")
            .AppendLine($"  Prereqs : Checking {env.prerequisites.Length} prerequisite(s)...")
            .ToString());

        foreach (var prereq in env.prerequisites)
        {
            var prereqFlag = new FeatureFlag
            {
                FlagKey = prereq.key,
                ProjectKey = flag.ProjectKey,
                Environment = flag.Environment
            };

            var prereqResponse = await GetFeatureFlagByFlagKey(
                flag: prereqFlag,
                expands: "migrationSettings",
                filterEnvironment: true,
                suppressLogging: suppressLogging);

            if (!prereqResponse.IsSuccessStatusCode || prereqResponse.environments == null ||
                !prereqResponse.environments.TryGetValue(flag.Environment, out var prereqEnv) ||
                prereqEnv?.fallthrough == null)
            {
                TestLogs.Log?.Warning(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.ArePrerequisitesMet]")
                    .AppendLine($"  Flag       : '{flag.FlagKey}'")
                    .AppendLine($"  Project    : '{flag.ProjectKey}'")
                    .AppendLine($"  Env        : '{flag.Environment}'")
                    .AppendLine($"  Prereq     : '{prereq.key}' — could not be fetched or has no environment fallthrough.")
                    .ToString());
                return false;
            }

            var prereqOnVariation = prereqEnv.fallthrough.variation;

            if (prereqOnVariation == prereq.variation)
            {
                TestLogs.Log?.Info(new StringBuilder()
                    .AppendLine("[FeatureFlagExtensions.ArePrerequisitesMet]")
                    .AppendLine($"  Prereq              : '{prereq.key}' is met.")
                    .AppendLine($"  Project             : '{flag.ProjectKey}'")
                    .AppendLine($"  Env                 : '{flag.Environment}'")
                    .AppendLine($"  fallthrough.variation: {prereqOnVariation} (required: {prereq.variation})")
                    .ToString());
                continue;
            }

            TestLogs.Log?.Warning(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.ArePrerequisitesMet]")
                .AppendLine($"  Flag                 : '{flag.FlagKey}'")
                .AppendLine($"  Project              : '{flag.ProjectKey}'")
                .AppendLine($"  Env                  : '{flag.Environment}'")
                .AppendLine($"  Prereq               : '{prereq.key}' is NOT met.")
                .AppendLine($"  Required             : variation {prereq.variation}")
                .AppendLine($"  fallthrough.variation : {prereqOnVariation}")
                .AppendLine($"  Result               : offVariation will be served instead of onVariation.")
                .ToString());
            return false;
        }

        return true;
    }

    /// <summary>
    /// Extracts the raw value of the off-variation from a <see cref="FeatureFlagResponse"/>
    /// for the given environment. Used when the flag is disabled (<c>env.on = false</c>)
    /// or when one or more prerequisites are not met.
    /// </summary>
    /// <param name="flagResponse">The fully populated <see cref="FeatureFlagResponse"/>.</param>
    /// <param name="flag">The <see cref="FeatureFlag"/> associated with the response.</param>
    /// <param name="env">The resolved <see cref="FeatureFlagEnvironment"/> for the flag.</param>
    /// <returns>The <see cref="object"/> value of <c>variations[env.offVariation]</c>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the off-variation index is out of range.
    /// </exception>
    private static object GetOffVariationValue(
        FeatureFlagResponse flagResponse,
        FeatureFlag flag,
        FeatureFlagEnvironment env)
    {
        var index = env.offVariation;

        if (index >= flagResponse.variations.Length)
        {
            TestLogs.Log?.Warning(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.GetOffVariationValue]")
                .AppendLine($"  Flag         : '{flag.FlagKey}'")
                .AppendLine($"  Project      : '{flag.ProjectKey}'")
                .AppendLine($"  Env          : '{flag.Environment}'")
                .AppendLine($"  offVariation : {index}")
                .AppendLine($"  Variations   : {flagResponse.variations.Length}")
                .AppendLine("  Error        : offVariation index is out of range.")
                .ToString());
            throw new InvalidOperationException(
                $"Flag '{flag.FlagKey}': offVariation index {index} is out of range (variations count: {flagResponse.variations.Length}).");
        }

        var offVariation = flagResponse.variations[index];
        TestLogs.Log?.Info(new StringBuilder()
            .AppendLine("[FeatureFlagExtensions.GetOffVariationValue]")
            .AppendLine($"  Flag    : '{flag.FlagKey}'")
            .AppendLine($"  Project : '{flag.ProjectKey}'")
            .AppendLine($"  Env     : '{flag.Environment}'")
            .AppendLine($"  Index   : {index} (offVariation)")
            .AppendLine($"  Name    : '{offVariation.name}'")
            .AppendLine($"  Value   : {offVariation.value}")
            .ToString());
        return offVariation.value;
    }

    /// <summary>
    /// Extracts the raw value of the on-variation from a <see cref="FeatureFlagResponse"/>.
    /// The variation index is read from <c>environments[flag.Environment].fallthrough.variation</c>
    /// — the index LaunchDarkly actually serves in that environment when the flag is on
    /// and no targeting rule matches.
    /// </summary>
    /// <param name="flagResponse">The fully populated <see cref="FeatureFlagResponse"/> to read from.</param>
    /// <param name="flag">The <see cref="FeatureFlag"/> associated with the response.</param>
    /// <returns>
    /// The <see cref="object"/> value stored in
    /// <c>variations[environments[flag.Environment].fallthrough.variation].value</c>.
    /// The caller is responsible for converting this to the desired type.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <paramref name="flagResponse"/> is <see langword="null"/>,
    /// <see cref="FeatureFlagResponse.variations"/> is <see langword="null"/> or empty,
    /// or when the fallthrough variation index is out of range.
    /// Each condition is logged via <see cref="TestLogs.Log"/> before throwing.
    /// </exception>
    private static object GetOnVariationValue(
        FeatureFlagResponse flagResponse,
        FeatureFlag flag)
    {
        if (flagResponse == null)
        {
            TestLogs.Log?.Warning(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.GetOnVariationValue]")
                .AppendLine($"  Flag    : '{flag.FlagKey}'")
                .AppendLine($"  Project : '{flag.ProjectKey}'")
                .AppendLine($"  Env     : '{flag.Environment}'")
                .AppendLine("  Error   : flagResponse is null — the API may have returned an empty body.")
                .ToString());
            throw new InvalidOperationException("Feature flag response is null.");
        }

        if (flagResponse.variations == null || flagResponse.variations.Length == 0)
        {
            TestLogs.Log?.Warning(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.GetOnVariationValue]")
                .AppendLine($"  Flag    : '{flag.FlagKey}'")
                .AppendLine($"  Project : '{flag.ProjectKey}'")
                .AppendLine($"  Env     : '{flag.Environment}'")
                .AppendLine("  Error   : Flag has no variations defined.")
                .ToString());
            throw new InvalidOperationException($"Flag '{flag.FlagKey}' has no variations.");
        }

        var env = flagResponse.environments?[flag.Environment];
        var index = env?.fallthrough?.variation ?? 0;

        if (index < flagResponse.variations.Length)
        {
            var variation = flagResponse.variations[index];
            TestLogs.Log?.Info(new StringBuilder()
                .AppendLine("[FeatureFlagExtensions.GetOnVariationValue]")
                .AppendLine($"  Flag                 : '{flag.FlagKey}'")
                .AppendLine($"  Project              : '{flag.ProjectKey}'")
                .AppendLine($"  Env                  : '{flag.Environment}'")
                .AppendLine($"  fallthrough.variation : {index}")
                .AppendLine($"  Name                 : '{variation.name}'")
                .AppendLine($"  Value                : {variation.value}")
                .ToString());
            return variation.value;
        }

        TestLogs.Log?.Warning(new StringBuilder()
            .AppendLine("[FeatureFlagExtensions.GetOnVariationValue]")
            .AppendLine($"  Flag                 : '{flag.FlagKey}'")
            .AppendLine($"  Project              : '{flag.ProjectKey}'")
            .AppendLine($"  Env                  : '{flag.Environment}'")
            .AppendLine($"  fallthrough.variation : {index}")
            .AppendLine($"  Variations           : {flagResponse.variations.Length}")
            .AppendLine("  Error                : fallthrough.variation index is out of range.")
            .ToString());
        throw new InvalidOperationException(
            $"Flag '{flag.FlagKey}': fallthrough.variation index {index} is out of range (variations count: {flagResponse.variations.Length}).");

    }
}
