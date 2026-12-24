// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Represents the status of a response from an API request, indicating whether
/// the request was successful, encountered an error, timed out, or was aborted
/// for other reasons.
/// </summary>
public enum ResponseStatus
{
    /// <summary>
    /// Not Applicable, for when the Request has not yet been made
    /// </summary>
    None,

    /// <summary>
    /// <see cref="ResponseStatus"/> for when the request is passes as a result
    /// of <see cref="HttpResponseMessage.IsSuccessStatusCode"/> being true, or
    /// when the response is <see cref="HttpStatusCode.NotFound"/>
    /// </summary>
    Completed,

    /// <summary>
    /// <see cref="ResponseStatus"/> for when the request fails due as a result
    /// of <see cref="HttpResponseMessage.IsSuccessStatusCode"/> being false except
    /// for the case when the response is <see cref="HttpStatusCode.NotFound"/>
    /// </summary>
    Error,

    /// <summary>
    /// <see cref="ResponseStatus"/> for when the Operation is cancelled due to
    /// the request taking longer than the length of time allowed or due to
    /// the <see cref="HttpClient"/> timing out.
    /// </summary>
    TimedOut,

    /// <summary>
    /// <see cref="ResponseStatus"/> for when the Operation is cancelled, due
    /// to reasons other than <see cref="TimedOut"/>
    /// </summary>
    Aborted
}