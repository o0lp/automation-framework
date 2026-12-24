
// ReSharper disable InconsistentNaming
using ResponseStatus = Upmc.Automation.Api.Enums.ResponseStatus;

namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents the response from a service request, including the RestSharp response, 
/// the original service request, execution time, and the RestSharp request object.
/// </summary>
public class Response<TResponse> where TResponse : class
{
    /// <summary>
    /// Gets or sets the textual content associated with this instance.
    /// </summary>
    public string Content;

    /// <summary>
    /// Gets or sets the RestSharp response object.
    /// </summary>
    public Result<TResponse> Result;

    /// <summary>
    /// Gets or sets the original service request.
    /// </summary>
    public ServiceRequest ServiceRequest;

    /// <summary>
    /// Gets or sets the execution time of the request in seconds.
    /// </summary>
    public double ExecutionTime;

    /// <summary>
    /// Gets or sets the HTTP status code of the response.
    /// </summary>
    public HttpStatusCode HttpStatusCode;

    /// <summary>
    /// Gets or sets the final URL of the request.
    /// </summary>
    public string FinalUrl;

    /// <summary>
    /// Whether the HTTP response status code indicates success
    /// </summary>
    public bool IsSuccessStatusCode { get; set; }

    /// <summary>
    /// Status of the request. Will return Error for transport errors.
    /// HTTP errors will still return ResponseStatus.Completed, check StatusCode instead
    /// </summary>
    public ResponseStatus ResponseStatus { get; set; }

    /// <summary>
    /// Whether the HTTP response status code indicates success and no other error occurred
    /// (deserialization, timeout, ...)
    /// </summary>
    public bool IsSuccessful => IsSuccessStatusCode && ResponseStatus == ResponseStatus.Completed;

    /// <summary>
    /// Gets or sets the headers included in the response as a dictionary of header names and values.
    /// </summary>
    public Dictionary<string, string> Headers { get; set; }

    /// <summary>
    /// Gets or sets the JSON string that was sent in the request body, if applicable.
    /// </summary>
    public string SentJson { get; set; }

    /// <summary>
    /// Gets or sets the HttpResponseMessage associated with this response, which contains the HTTP response details such as status code, headers, and content.
    /// </summary>
    public HttpResponseMessage HttpResponseMessage { get; set; }
}