using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;

/// <summary>
/// Represents the model for updating an existing URL record.
/// </summary>
public class UrlsUpdate
{
    /// <summary>
    /// Gets or sets the name of the repository associated with the URL (maps to SQL [RepositoryName]).
    /// </summary>
    [Required]
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the URL (maps to SQL [Environment]).
    /// </summary>
    [Required]
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the service URI for the URL (maps to SQL [ServiceUri]).
    /// </summary>
    public string ServiceUri { get; set; }

    /// <summary>
    /// Gets or sets the URL value (maps to SQL [Url]).
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the token URI for authentication (maps to SQL [TokenUri]).
    /// </summary>
    public string TokenUri { get; set; }

    /// <summary>
    /// Gets or sets the Swagger documentation URL (maps to SQL [SwaggerUrl]).
    /// </summary>
    public string SwaggerUrl { get; set; }

    /// <summary>
    /// Gets or sets the Monolith JSON location (maps to SQL [MonolithJsonLocation]).
    /// </summary>
    public string MonolithJsonLocation { get; set; }

    /// <summary>
    /// Gets or sets the Monolith Admin JSON location (maps to SQL [MonolithAdminJsonLocation]).
    /// </summary>
    public string MonolithAdminJsonLocation { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the URL record is archived.
    /// </summary>
    [Required]
    public bool IsArchived { get; set; } = false;
}