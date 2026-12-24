using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.LaunchDarkly;
using Upmc.Automation.Api.LaunchDarkly.Extensions;

// ReSharper disable ClassNeverInstantiated.Local
// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.FeatureFlagTests;

/// <summary>
/// Integration tests for the LaunchDarkly feature flag helpers in
/// <see cref="FeatureFlagExtensions"/>.
/// </summary>
/// <remarks>
/// <para>
/// These tests call the real LaunchDarkly REST API v2 using credentials configured in
/// <c>LaunchDarklySettings</c>. They run against the <c>app-services-sandbox</c> project,
/// <c>ci</c> environment, and require a valid API key to pass.
/// </para>
/// <para>
/// <b>What is being tested:</b>
/// <list type="bullet">
/// <item><description><see cref="FeatureFlagExtensions.GetFeatureFlag"/> — raw API fetch</description></item>
/// <item><description><see cref="FeatureFlagExtensions.IsFlagOn"/> / <see cref="FeatureFlagExtensions.IsFlagOff"/> — on/off state evaluation</description></item>
/// <item><description><see cref="FeatureFlagExtensions.GetBoolValue"/> — boolean variation</description></item>
/// <item><description><see cref="FeatureFlagExtensions.GetStringValue"/> — string variation</description></item>
/// <item><description><see cref="FeatureFlagExtensions.GetIntValue"/> — integer variation</description></item>
/// <item><description><see cref="FeatureFlagExtensions.GetJsonValue{T}"/> — JSON object variation</description></item>
/// <item><description><see cref="ServiceRequestExtensions.SetFeatureFlagOverrideHeader"/> — request header injection</description></item>
/// </list>
/// </para>
/// <para>
/// <b>Error/default-value behaviour:</b> tests with invalid <c>ProjectKey</c>, <c>FlagKey</c>,
/// or <c>Environment</c> verify that the helpers return safe defaults rather than throwing.
/// </para>
/// </remarks>
[TestClass]
[TestCategory<TestTrait>(TestTrait.Api, TestTrait.PR, TestTrait.Unit, TestTrait.LaunchDarkly, TestTrait.FeatureFlags)]
public class FeatureFlagTests : ApiBaseTest
{
    /// <summary>
    /// Verifies that <see cref="FeatureFlagExtensions.GetFeatureFlag"/> returns the correct
    /// flag record, and that <see cref="FeatureFlagExtensions.IsFlagOn"/> /
    /// <see cref="FeatureFlagExtensions.IsFlagOff"/> reflect the live enabled state
    /// for a valid flag in the <c>ci</c> environment.
    /// </summary>
    /// <remarks>
    /// Flag: <c>BC-PipelinePOC_BoolVariation</c> — expected to be ON in <c>ci</c>.
    /// </remarks>
    [TestMethod]
    public async Task GetFeatureFlag_ValidFlag_ReturnsResponseAndIsOn()
    {
        var flag = new FeatureFlag
        {
            ProjectKey = "app-services-sandbox",
            FlagKey = "BC-PipelinePOC_BoolVariation",
            Environment = "ci"
        };
        var featureFlagResponse = await flag.GetFeatureFlag();
        var isOn = await flag.IsFlagOn();
        var isOff = await flag.IsFlagOff();

        Verify(featureFlagResponse.IsSuccessStatusCode).IsTrue($"LaunchDarkly request must succeed; HTTP status: {featureFlagResponse.HttpStatusCode}, response: {featureFlagResponse.Content}");
        Verify(featureFlagResponse.key).Equals(flag.FlagKey, "Verify flag key matches");
        Verify(isOn).IsTrue("Verify flag is on");
        Verify(isOff).IsFalse("Verify flag is not off");
    }

    /// <summary>
    /// Verifies that an invalid <c>ProjectKey</c> causes <see cref="FeatureFlagExtensions.GetFeatureFlag"/>
    /// to return an unsuccessful response, and that <see cref="FeatureFlagExtensions.IsFlagOn"/> /
    /// <see cref="FeatureFlagExtensions.IsFlagOff"/> fall back to their safe defaults
    /// (<see langword="false"/> / <see langword="true"/> respectively).
    /// </summary>
    /// <remarks>
    /// The LaunchDarkly API returns a 404 for an unknown project key.
    /// The helpers must not throw — they log a warning and return the default value.
    /// </remarks>
    [TestMethod]
    public async Task GetFeatureFlag_InvalidProjectKey_ReturnsFailureAndDefaultsToOff()
    {
        var flag = new FeatureFlag
        {
            ProjectKey = "INVALID",
            FlagKey = "BC-PipelinePOC_BoolVariation"
        };
        var featureFlagResponse = await flag.GetFeatureFlag();
        var isOn = await flag.IsFlagOn();
        var isOff = await flag.IsFlagOff();

        Verify(featureFlagResponse.IsSuccessStatusCode).IsFalse("Verify request failed when ProjectKey is invalid");
        Verify((HttpStatusCode)featureFlagResponse.HttpStatusCode).Equals(HttpStatusCode.NotFound, "Verify the invalid project returns 404");
        Verify(isOn).IsFalse("Verify flag is on defaults to FALSE when ProjectKey is Invalid");
        Verify(isOff).IsTrue("Verify flag is not off defaults to TRUE when ProjectKey is Invalid");
    }

    /// <summary>
    /// Verifies that an invalid <c>Environment</c> key causes
    /// <see cref="FeatureFlagExtensions.IsFlagOn"/> to return <see langword="false"/>
    /// (default) while the flag record itself is still returned successfully.
    /// </summary>
    /// <remarks>
    /// The API call succeeds because the flag key and project are valid; however, the
    /// <c>environments</c> dictionary in the response will not contain the invalid key,
    /// so <c>IsFlagOn</c> logs a warning and returns the default value.
    /// </remarks>
    [TestMethod]
    public async Task GetFeatureFlag_InvalidEnvironment_ReturnsResponseAndDefaultsToOff()
    {
        var flag = new FeatureFlag
        {
            Environment = "INVALID",
            FlagKey = "BC-PipelinePOC_BoolVariation"
        };
        var featureFlagResponse = await flag.GetFeatureFlag();
        var isOn = await flag.IsFlagOn();
        var isOff = await flag.IsFlagOff();

        Verify(featureFlagResponse.key).Equals(flag.FlagKey, "Verify flag key matches");
        Verify(isOn).IsFalse("Verify flag is on defaults to FALSE when Environment is Invalid");
        Verify(isOff).IsTrue("Verify flag is not off defaults to TRUE when Environment is Invalid");
    }

    /// <summary>
    /// Verifies that an invalid <c>FlagKey</c> causes <see cref="FeatureFlagExtensions.GetFeatureFlag"/>
    /// to return an unsuccessful response, and that the on/off helpers fall back to their safe defaults.
    /// </summary>
    /// <remarks>
    /// The LaunchDarkly API returns a 404 for an unknown flag key.
    /// The helpers must not throw — they log a warning and return the default value.
    /// </remarks>
    [TestMethod]
    public async Task GetFeatureFlag_InvalidFlagKey_ReturnsFailureAndDefaultsToOff()
    {
        var flag = new FeatureFlag
        {
            FlagKey = "INVALID"
        };
        var featureFlagResponse = await flag.GetFeatureFlag();
        var isOn = await flag.IsFlagOn();
        var isOff = await flag.IsFlagOff();

        Verify(featureFlagResponse.IsSuccessStatusCode).IsFalse("Verify request failed when FlagKey is invalid");
        Verify((HttpStatusCode)featureFlagResponse.HttpStatusCode).Equals(HttpStatusCode.NotFound, "Verify the invalid flag returns 404");
        Verify(isOn).IsFalse("Verify flag is on defaults to FALSE when FlagKey is Invalid");
        Verify(isOff).IsTrue("Verify flag is not off defaults to TRUE when FlagKey is Invalid");
    }

    /// <summary>
    /// Verifies that <see cref="FeatureFlagExtensions.GetBoolValue"/> returns the correct
    /// boolean variation value for a boolean-type flag.
    /// </summary>
    /// <remarks>
    /// Flag: <c>BC-PipelinePOC_BoolVariation</c> — <c>ci</c> environment fallthrough
    /// variation is expected to be <see langword="true"/>.
    /// </remarks>
    [TestMethod]
    public async Task GetBoolValue_BoolFlag_ReturnsExpectedTrueVariation()
    {
        var flag = new FeatureFlag
        {
            ProjectKey = "app-services-sandbox",
            FlagKey = "BC-PipelinePOC_BoolVariation",
            Environment = "ci"
        };
        var boolValue = await flag.GetBoolValue();

        Verify(boolValue).IsTrue("Verify boolean value matches expected");
    }

    /// <summary>
    /// Verifies that <see cref="FeatureFlagExtensions.GetStringValue"/> returns the correct
    /// string variation value for a string-type flag.
    /// </summary>
    /// <remarks>
    /// Flag: <c>FF-Demo_ui-theme</c> — <c>ci</c> environment fallthrough variation
    /// is expected to be <c>"dark"</c>.
    /// </remarks>
    [TestMethod]
    public async Task GetStringValue_StringFlag_ReturnsExpectedDarkThemeVariation()
    {
        var flag = new FeatureFlag
        {
            ProjectKey = "app-services-sandbox",
            FlagKey = "FF-Demo_ui-theme",
            Environment = "ci"
        };
        var themeStringValue = await flag.GetStringValue();

        Verify(themeStringValue).Equals("dark", "Verify theme string value matches expected");
    }

    /// <summary>
    /// Verifies that <see cref="FeatureFlagExtensions.GetIntValue"/> returns the correct
    /// integer variation value for a multivariate integer flag.
    /// </summary>
    /// <remarks>
    /// Flag: <c>BC-PipelinePOC_IntVariation</c> — variations are UPMC (1), CHS (4), VP (9).
    /// The <c>ci</c> environment fallthrough points to variation index 2 (VP = 9).
    /// Note: this flag has a prerequisite (<c>BC-PipelinePOC_EnableLabelFlag</c>).
    /// If the prerequisite is not met, the off-variation (UPMC = 1) is served instead.
    /// </remarks>
    [TestMethod]
    public async Task GetIntValue_IntFlagWithPrerequisite_ReturnsExpectedVpVariation()
    {
        var flag = new FeatureFlag
        {
            ProjectKey = "app-services-sandbox",
            FlagKey = "BC-PipelinePOC_IntVariation",
            Environment = "ci"
        };
        var intValue = await flag.GetIntValue();

        Verify(intValue).Equals(9, "Verify integer 9 matches VP when BC-PipelinePOC_IntVariation is on");
    }

    /// <summary>
    /// Verifies that <see cref="FeatureFlagExtensions.GetJsonValue{T}"/> correctly deserializes
    /// a JSON-type flag variation into a typed C# model.
    /// </summary>
    /// <remarks>
    /// Flag: <c>FeatureFlagDemo.Api_discount-config</c> — variations are Spring Sale and Regular Sale.
    /// The <c>ci</c> environment is ON with fallthrough pointing to variation index 0 (Spring Sale).
    /// Spring Sale discounts: clothing = 0.5, electronics = 0.3.
    /// <para>
    /// <b>Implementation note:</b> ServiceStack encodes nested JSON objects as JSV (unquoted property
    /// names) in <c>object</c>-typed model fields, so <see cref="FeatureFlagExtensions.GetJsonValue{T}"/>
    /// reads directly from the raw HTTP response body using <c>System.Text.Json.JsonDocument</c>
    /// rather than the deserialized <c>variation.value</c> property.
    /// </para>
    /// </remarks>
    [TestMethod]
    public async Task GetJsonValue_JsonFlag_ReturnsDeserializedSpringSaleDiscounts()
    {
        var flag = new FeatureFlag
        {
            ProjectKey = "app-services-sandbox",
            FlagKey = "FeatureFlagDemo.Api_discount-config",
            Environment = "ci"
        };
        var jsonValue = await flag.GetJsonValue<DiscountConfig>();

        Verify(jsonValue.Discounts["clothing"]).Equals(0.5, "Verify clothing discount is 0.5 for Spring Sale");
        Verify(jsonValue.Discounts["electronics"]).Equals(0.3, "Verify electronics discount is 0.3 for Spring Sale");
    }

    /// <summary>
    /// Verifies that <see cref="ServiceRequestExtensions.SetFeatureFlagOverrideHeader"/> injects
    /// the <c>ITPA-Feature-Flag-Overrides</c> header into an outgoing HTTP request with all
    /// specified flag keys present in the header value.
    /// </summary>
    /// <remarks>
    /// This header is used by ITPA services to override flag evaluations at the service layer
    /// during automated testing — without needing to change the flag configuration in LaunchDarkly.
    /// The header accepts a dictionary of flag keys mapped to their override values
    /// (supports <see cref="bool"/>, <see cref="int"/>, and <see cref="string"/>).
    /// </remarks>
    [TestMethod]
    public async Task SetFeatureFlagOverrideHeader_SendsOverrideHeadersWithRequest()
    {
        const string headerKey = "ITPA-Feature-Flag-Overrides";
        var postsExpected = new Posts
        {
            userId = 1,
            id = 101,
            title = "Test Title",
            body = "Test Body"
        };
        var request = new ServiceRequest
        {
            Route = "/posts",
            DataObject = postsExpected,
            Method = Method.Post,
            BaseUrl = FrameworkTestingSettings.JSON_PLACEHOLDER_URL
        };
        var flags = new Dictionary<string, object>
        {
            ["MyApp_new-ui"] = true,
            ["MyApp_advanced-filtering"] = false,
            ["MyApp_audit-logging"] = "verbose"
        };

        request.SetFeatureFlagOverrideHeader(flags);

        var response = await request.Execute<Posts>();

        Verify(response.IsSuccessStatusCode).IsTrue("Verify request succeeded");
        Verify(response.ServiceRequest.Headers.ContainsKey(headerKey)).IsTrue("Verify feature flag override header was sent");

        var sentHeaderValue = response.ServiceRequest.Headers[headerKey];

        flags.ForEach(flag => Verify(sentHeaderValue).Contains(flag.Key, $"Verify flag key '{flag.Key}' is present in the sent header"));
    }

    /// <summary>
    /// Local model used by <see cref="GetJsonValue_JsonFlag_ReturnsDeserializedSpringSaleDiscounts"/>
    /// to deserialize the <c>FeatureFlagDemo.Api_discount-config</c> JSON variation value.
    /// </summary>
    /// <param name="Discounts"></param>
    /// <remarks>
    /// Maps to the LaunchDarkly flag variation JSON shape:
    /// <code>
    /// {
    ///   "Discounts": {
    ///     "clothing": 0.5,
    ///     "electronics": 0.3
    ///   }
    /// }
    /// </code>
    /// </remarks>
    private sealed record DiscountConfig(Dictionary<string, double> Discounts);
}