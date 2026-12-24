namespace Upmc.Automation.Api.Enums;

/// <summary>
/// HTTP method to use when making requests
/// </summary>
public enum Method
{
    /// <summary>
    /// The GET HTTP method.
    /// </summary>
    Get,

    /// <summary>
    /// The POST HTTP method.
    /// </summary>
    Post,

    /// <summary>
    /// The PUT HTTP method.
    /// </summary>
    Put,

    /// <summary>
    /// The DELETE HTTP method.
    /// </summary>
    Delete,

    /// <summary>
    /// The HEAD HTTP method.
    /// </summary>
    Head,

    /// <summary>
    /// The OPTIONS HTTP method.
    /// </summary>
    Options,

    /// <summary>
    /// The PATCH HTTP method.
    /// </summary>
    Patch,

    /// <summary>
    /// The MERGE HTTP method.
    /// </summary>
    Merge,

    /// <summary>
    /// The COPY HTTP method.
    /// </summary>
    Copy,

    /// <summary>
    /// The SEARCH HTTP method.
    /// </summary>
    Search
}