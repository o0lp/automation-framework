using System.Linq;
using System.Text.Json.Serialization;

namespace Upmc.Automation.Framework.Settings.TestData;

public record AppSettings
{
    [JsonPropertyName("credentials")]
    public List<Credential> Credentials { get; set; }

    [JsonPropertyName("environment")]
    public string Environment { get; set; }

    /// <summary>
    /// Gets a credential by name.
    /// </summary>
    /// <param name="name">The name of the credential to retrieve.</param>
    /// <returns>The credential with the specified name, or null if not found.</returns>
    public Credential GetCredentialByName(string name) =>
        Credentials?.FirstOrDefault(c => c.Name?.Equals(name, StringComparison.OrdinalIgnoreCase) == true);
}