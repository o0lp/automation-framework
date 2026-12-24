#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents a service request with various configuration options.
/// </summary>
public class ServiceRequest
{
    /// <summary>
    /// The base URL for the ServiceStack service.
    /// </summary>
    public string BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the complete absolute URL for the request.
    /// When set, this value takes precedence over <see cref="BaseUrl"/> and <see cref="Route"/>.
    /// </summary>
    public string AbsoluteUrl { get; set; }

    /// <summary>
    /// Gets or sets the textual content associated with this instance.
    /// </summary>
    public Dictionary<string, string> Content { get; set; }

    /// <summary>
    /// The route or endpoint for the request.
    /// </summary>
    public string Route { get; set; }

    /// <summary>
    /// The HTTP method (GET, POST, PUT, DELETE, etc.).
    /// </summary>
    public Method Method { get; set; }

    /// <summary>
    /// The payload or body for the request.
    /// </summary>
    public object DataObject { get; set; }

    /// <summary>
    /// The headers to include in the request.
    /// </summary>
    public Dictionary<string, string> Headers = SetDefaultRequestHeaders();

    /// <summary>
    /// The query parameters to include in the request.
    /// </summary>
    public Dictionary<string, string> QueryParams = new();

    /// <summary>
    /// The list of parameters to be included in the request.
    /// </summary>
    public List<Parameter> RequestParameters = [];

    /// <summary>
    /// The JSON payload for the request.
    /// </summary>
    public string Json { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the request should automatically follow HTTP redirection responses.
    /// </summary>
    /// <remarks>When set to <see langword="true"/>, the request will automatically follow HTTP 3xx
    /// redirection responses up to the maximum number of redirects allowed by the handler. Set this property to <see
    /// langword="false"/> to prevent automatic redirection and handle redirect responses manually.</remarks>
    public bool AllowAutoRedirect { get; set; }

    /// <summary>
    /// Optional cookie storage shared across HttpClient requests and their redirects.
    /// </summary>
    [Newtonsoft.Json.JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public CookieContainer? CookieContainer { get; set; }

    /// <summary>
    /// Sets default headers for the request.
    /// </summary>
    /// <returns>A list of default headers.</returns>
    public static Dictionary<string, string> SetDefaultRequestHeaders()
    {
        return new Dictionary<string, string>
        {
            { "Accept", "application/json, text/plain, */*" }
        };
    }

    /// <summary>
    /// Gets or sets a value indicating whether to use HttpClient for the request.
    /// </summary>
    public bool UseHttpClient { get; set; } = false;
}