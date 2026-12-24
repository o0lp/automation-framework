using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;

/// <summary>
/// Represents a URL record, including repository, environment, service URIs, and archival status.
/// </summary>
public class UrlsModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the URL record (maps to SQL [Id]).
    /// </summary>
    [Range(1, int.MaxValue)]
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the URL (maps to SQL [RepositoryName]).
    /// </summary>
    [Required]
    [StringLength(100)]
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the URL (maps to SQL [Environment]).
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the service URI for the URL (maps to SQL [ServiceUri]).
    /// </summary>
    [StringLength(500)]
    public string ServiceUri { get; set; }

    /// <summary>
    /// Gets or sets the URL value (maps to SQL [Url]).
    /// </summary>
    [StringLength(500)]
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the token URI for authentication (maps to SQL [TokenUri]).
    /// </summary>
    [StringLength(500)]
    public string TokenUri { get; set; }

    /// <summary>
    /// Gets or sets the Swagger documentation URL (maps to SQL [SwaggerUrl]).
    /// </summary>
    [StringLength(500)]
    public string SwaggerUrl { get; set; }

    /// <summary>
    /// Gets or sets the Monolith JSON location (maps to SQL [MonolithJsonLocation]).
    /// </summary>
    [StringLength(500)]
    public string MonolithJsonLocation { get; set; }

    /// <summary>
    /// Gets or sets the Monolith Admin JSON location (maps to SQL [MonolithAdminJsonLocation]).
    /// </summary>
    [StringLength(500)]
    public string MonolithAdminJsonLocation { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the URL record is archived (maps to SQL [IsArchived]).
    /// </summary>
    [Required]
    public bool IsArchived { get; set; }
}