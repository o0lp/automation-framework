using System.Text.Json.Serialization;

namespace Upmc.Automation.Framework.Settings.TestData;

public record Credential
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("apimOcpSubscriptionKey")]
    public string ApimOcpSubscriptionKey { get; set; }

    [JsonPropertyName("clientId")]
    public string ClientId { get; set; }

    [JsonPropertyName("baseUrl")]
    public string BaseUrl { get; set; }

    [JsonPropertyName("clientSecret")]
    public string ClientSecret { get; set; }

    [JsonPropertyName("credentialType")]
    public CredentialType CredentialType { get; set; }

    [JsonPropertyName("host")]
    public string Host { get; set; }

    [JsonPropertyName("password")]
    public string Password { get; set; }

    [JsonPropertyName("policy")]
    public string Policy { get; set; }

    [JsonPropertyName("prompt")]
    public string Prompt { get; set; }

    [JsonPropertyName("redirectUri")]
    public string RedirectUri { get; set; }

    [JsonPropertyName("route")]
    public string Route { get; set; }

    [JsonPropertyName("scope")]
    public string Scope { get; set; }

    [JsonPropertyName("tenantId")]
    public string TenantId { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; }
}