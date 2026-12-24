namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Types of parameters that can be added to requests
/// </summary>
public enum ParameterType
{
    /// <summary>
    /// A <see cref="Parameter"/> that will add to the QueryString for GET, DELETE, OPTIONS and HEAD requests; and form for POST and PUT requests.
    /// </summary>
    /// <remarks>
    /// See <see><cref>GetOrPostParameter</cref></see>.
    /// </remarks>
    GetOrPost,

    /// <summary>
    /// A <see cref="Parameter"/> that will be added to part of the url by replacing a <c>{placeholder}</c> within the absolute path.
    /// </summary>
    /// <remarks>
    /// See <see><cref>UrlSegmentParameter</cref></see>.
    /// </remarks>
    UrlSegment,

    /// <summary>
    /// A <see cref="Parameter"/> that will be added as a request header
    /// </summary>
    /// <remarks>
    /// See <see><cref>HeaderParameter</cref></see>.
    /// </remarks>
    HttpHeader,

    /// <summary>
    /// A <see cref="Parameter"/> that will be added to the request body
    /// </summary>
    /// <remarks>
    /// See <see><cref>BodyParameter</cref></see>.
    /// </remarks>
    RequestBody,

    /// <summary>
    /// A <see cref="Parameter"/> that will be added to the query string
    /// </summary>
    /// <remarks>
    /// See <see><cref>QueryParameter</cref></see>.
    /// </remarks>
    QueryString
}