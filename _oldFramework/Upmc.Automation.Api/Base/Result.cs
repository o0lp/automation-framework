#nullable enable
namespace Upmc.Automation.Api.Base;

/// <summary>
/// Represents the result of an HTTP request, containing the raw HTTP response.
/// </summary>
public class Result
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class with the specified HTTP response.
    /// </summary>
    /// <param name="response">The HTTP response message.</param>
    public Result(HttpResponseMessage response)
    {
        Response = response ?? throw new ArgumentNullException(nameof(response));
    }

    /// <summary>
    /// Gets the HTTP response message.
    /// </summary>
    public HttpResponseMessage Response { get; }
}

/// <summary>
/// Represents the result of an HTTP request, containing the raw HTTP response and deserialized data.
/// </summary>
/// <typeparam name="T">The type of the deserialized data.</typeparam>
public class Result<T> : Result where T : class
{
    /// <summary>
    /// Gets the deserialized data from the HTTP response, or null if not applicable.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Gets the raw content of the HTTP response as a string, or null if not applicable.
    /// </summary>
    public string? Content { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{T}"/> class with the specified HTTP response and data.
    /// </summary>
    /// <param name="response">The HTTP response message.</param>
    /// <param name="data">The deserialized data, or null if deserialization failed or was not applicable.</param>
    /// <param name="allowNullData">If true, allows null data without throwing an exception. Default is false.</param>
    public Result(HttpResponseMessage response, T? data, bool allowNullData = false) : base(response)
    {
        // Process responses that are considered "successful" or expected scenarios where we need to handle data/content appropriately.
        // This includes:
        //   - IsSuccessStatusCode: Any 2xx status code (200 OK, 201 Created, 204 No Content, etc.)
        //   - 304 Not Modified: Resource hasn't changed since last request (typically has no body)
        //   - 409 Conflict: May contain error details in the response body that need to be captured
        switch (true)
        {
            case { } when response.IsSuccessStatusCode:
            case { } when response.StatusCode is HttpStatusCode.NotModified:
            case { } when response.StatusCode is HttpStatusCode.Conflict:
                // Determine whether to set Data to null or use the deserialized data based on response characteristics.
                // The following conditions allow null data without throwing an exception:
                //   1. NoContentResponse type: Explicitly indicates no content is expected
                //   2. PDF responses (application/pdf): Binary content that shouldn't be deserialized to JSON
                //   3. HTML responses (text/html): HTML content returned instead of JSON (e.g., error pages, login redirects)
                //   4. Plain text responses (text/plain): Simple text content like "pong", "OK", etc.
                //   5. 204 No Content or 304 Not Modified: Status codes that semantically indicate no response body
                //   6. Empty response body (Content-Length: 0): Server returned success but no data (common for PATCH/PUT/DELETE)
                //   7. allowNullData flag: Caller explicitly allows null data for this specific request
                //   8. Default case: If data is null and none of the above conditions are met, throw an exception with detailed diagnostics
                Data = true switch
                {
                    { } when typeof(T).Name.Equals(nameof(NoContentResponse)) => null,
                    { } when response.Content.Headers.ContentType is { MediaType: ApplicationPdf } => null,
                    { } when response.Content.Headers.ContentType is { MediaType: TextHtml } => null,
                    { } when response.Content.Headers.ContentType is { MediaType: TextPlain } && data is null => null,
                    { } when response.StatusCode is HttpStatusCode.NoContent or HttpStatusCode.NotModified => null,
                    { } when response.Content.Headers.ContentLength is 0 => null,
                    { } when allowNullData => data,
                    _ => data ?? throw new ArgumentNullException(nameof(data),
                        message: $"Data deserialization failed.\n\n" +
                                 $"Request URL: {response.RequestMessage?.RequestUri}\n" +
                                 $"Request Method: {response.RequestMessage?.Method}\n\n" +
                                 $"Response Content:\n{response.Content.ReadAsStringAsync().GetAwaiter().GetResult()}\n\n" +
                                 $"Response Metadata:\n{response.GetJsonFromModel()}")
                };

                // For HTML and plain text responses, preserve the raw content for inspection.
                // This allows tests to verify HTML pages were returned or check plain text responses like "pong", "OK", etc.
                if (response.Content.Headers.ContentType is { MediaType: TextHtml or TextPlain })
                {
                    Content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                }
                break;
            default:
                // For non-success responses (4xx, 5xx, etc.), capture the raw response content for error analysis.
                // This content typically contains error messages, validation details, or stack traces from the server.
                Content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                break;
        }
    }

    private const string ApplicationPdf = "application/pdf";
    private const string TextHtml = "text/html";
    private const string TextPlain = "text/plain";
}
