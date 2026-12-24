namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Models;

/// <summary>
/// Represents an API request with documentation and method information.
/// </summary>
public class ApiRequest
{
    /// <summary>
    /// Gets or sets the API documentation.
    /// </summary>
    public string ApiDocumentation { get; set; }

    /// <summary>
    /// Gets or sets the HTTP method for the API request.
    /// </summary>
    public string Method { get; set; }
}