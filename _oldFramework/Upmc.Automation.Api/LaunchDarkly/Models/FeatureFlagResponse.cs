// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the full response from GET /api/v2/flags/{projectKey}/{featureFlagKey}.
/// </summary>
public class FeatureFlagResponse
{
    /// <summary>
    /// Gets or sets the content of api response, which may include error details if the request was unsuccessful.
    /// </summary>
    public string Content { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status of the LaunchDarkly request, or null when the response was not fetched by the framework.
    /// </summary>
    public HttpStatusCode? HttpStatusCode { get; set; }

    /// <summary>
    /// Gets whether the LaunchDarkly request returned a successful HTTP status.
    /// </summary>
    public bool IsSuccessStatusCode => (int?)HttpStatusCode is >= 200 and < 300;

    /// <summary>
    /// Gets or sets the display name of the flag.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the kind of flag (e.g. "boolean", "multivariate").
    /// </summary>
    public string kind { get; set; }

    /// <summary>
    /// Gets or sets the flag key.
    /// </summary>
    public string key { get; set; }

    /// <summary>
    /// Gets or sets the current version of this flag record.
    /// </summary>
    public int _version { get; set; }

    /// <summary>
    /// Gets or sets the Unix millisecond timestamp when the flag was created.
    /// </summary>
    public long creationDate { get; set; }

    /// <summary>
    /// Gets or sets the list of variations for this flag.
    /// </summary>
    public FeatureFlagVariation[] variations { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this is a temporary flag.
    /// </summary>
    public bool temporary { get; set; }

    /// <summary>
    /// Gets or sets the tags associated with this flag.
    /// </summary>
    public string[] tags { get; set; }

    /// <summary>
    /// Gets or sets the hypermedia links for this flag.
    /// </summary>
    public FeatureFlagLinks _links { get; set; }

    /// <summary>
    /// Gets or sets the experiments configuration for this flag.
    /// </summary>
    public FeatureFlagExperiments experiments { get; set; }

    /// <summary>
    /// Gets or sets the custom properties attached to this flag.
    /// </summary>
    public object customProperties { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this flag is archived.
    /// </summary>
    public bool archived { get; set; }

    /// <summary>
    /// Gets or sets the Unix millisecond timestamp when the flag was archived (if archived).
    /// </summary>
    public long? archivedDate { get; set; }

    /// <summary>
    /// Gets or sets the description of this flag.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets client-side availability settings for this flag.
    /// </summary>
    public object clientSideAvailability { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the maintainer member.
    /// </summary>
    public string maintainerId { get; set; }

    /// <summary>
    /// Gets or sets the maintainer member details.
    /// </summary>
    public FeatureFlagMaintainer _maintainer { get; set; }

    /// <summary>
    /// Gets or sets the key of the team that maintains this flag.
    /// </summary>
    public string maintainerTeamKey { get; set; }

    /// <summary>
    /// Gets or sets the maintainer team details.
    /// </summary>
    public FeatureFlagMaintainerTeam _maintainerTeam { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this flag is deprecated.
    /// </summary>
    public bool deprecated { get; set; }

    /// <summary>
    /// Gets or sets the Unix millisecond timestamp when the flag was deprecated (if deprecated).
    /// </summary>
    public long? deprecatedDate { get; set; }

    /// <summary>
    /// Gets or sets the default on/off variation indices.
    /// </summary>
    public FeatureFlagDefaults defaults { get; set; }

    /// <summary>
    /// Gets or sets the migration settings for this flag.
    /// </summary>
    public FeatureFlagMigrationSettings migrationSettings { get; set; }

    /// <summary>
    /// Gets or sets the per-environment configuration, keyed by environment key.
    /// </summary>
    public Dictionary<string, FeatureFlagEnvironment> environments { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the flag is included in the JavaScript snippet.
    /// </summary>
    public bool includeInSnippet { get; set; }

    /// <summary>
    /// Gets or sets the list of goal IDs associated with this flag.
    /// </summary>
    public string[] goalIds { get; set; }

    /// <summary>
    /// Gets or sets the purpose description of this flag.
    /// </summary>
    public string _purpose { get; set; }
}
