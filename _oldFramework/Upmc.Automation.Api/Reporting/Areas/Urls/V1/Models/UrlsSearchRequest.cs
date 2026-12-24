using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;

/// <summary>
/// Represents a search request for filtering and locating URL records.
/// </summary>
public class UrlsSearchRequest
{
    /// <summary>
    /// Gets or sets the name of the repository to filter URLs by (maps to SQL [RepositoryName]).
    /// </summary>
    [Required]
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment to filter URLs by (maps to SQL [Environment]).
    /// </summary>
    [Required]
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the service URI to filter URLs by (maps to SQL [ServiceUri]).
    /// </summary>
    public string ServiceUri { get; set; }

    /// <summary>
    /// Gets or sets the URL value to filter URLs by (maps to SQL [Url]).
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the token URI to filter URLs by (maps to SQL [TokenUri]).
    /// </summary>
    public string TokenUri { get; set; }

    /// <summary>
    /// Gets or sets the Swagger documentation URL to filter URLs by (maps to SQL [SwaggerUrl]).
    /// </summary>
    public string SwaggerUrl { get; set; }

    /// <summary>
    /// Gets or sets the Monolith JSON location to filter URLs by (maps to SQL [MonolithJsonLocation]).
    /// </summary>
    public string MonolithJsonLocation { get; set; }

    /// <summary>
    /// Gets or sets the Monolith Admin JSON location to filter URLs by (maps to SQL [MonolithAdminJsonLocation]).
    /// </summary>
    public string MonolithAdminJsonLocation { get; set; }
}