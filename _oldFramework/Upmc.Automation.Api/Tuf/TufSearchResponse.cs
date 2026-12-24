using Newtonsoft.Json;

namespace Upmc.Automation.Api.Tuf;

/// <summary>
/// Represents the Azure AI Search response returned by the Test User Finder API.
/// </summary>
public class TufSearchResponse
{
    /// <summary>
    /// Gets or sets the total number of matching users when count was requested.
    /// </summary>
    [JsonProperty("@odata.count")]
    public int? Count { get; set; }

    /// <summary>
    /// Gets or sets the matching test users.
    /// </summary>
    [JsonProperty("value")]
    public List<TufTestUser> Value { get; set; } = [];
}
