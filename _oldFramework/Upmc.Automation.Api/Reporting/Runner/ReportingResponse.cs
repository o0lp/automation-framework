namespace Upmc.Automation.Api.Reporting.Runner;

/// <summary>
/// Represents the response from a reporting service request,
/// including status, request details, response data, and serialized data.
/// </summary>
public class ReportingResponse
{
    /// <summary>
    /// Gets or sets a value indicating whether the request was successful.
    /// </summary>
    public bool IsPassed { get; set; }

    /// <summary>
    /// Gets or sets the URL of the request.
    /// </summary>
    public string RequestUrl { get; set; }

    /// <summary>
    /// Gets or sets the original service request.
    /// </summary>
    public ServiceRequest Request { get; set; }

    /// <summary>
    /// Gets or sets the parsed data response.
    /// </summary>
    public DataResponse DataResponse { get; set; }

    /// <summary>
    /// Gets or sets the serialized representation of the data.
    /// </summary>
    public string DataSerialized { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code of the response.
    /// </summary>
    public HttpStatusCode HttpStatusCode { get; set; }
}