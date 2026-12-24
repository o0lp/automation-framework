namespace Upmc.Automation.Api.Reporting.Runner;

/// <summary>
/// Represents the data returned in a response, including messages and dynamic data content.
/// </summary>
public class DataResponse
{
    /// <summary>
    /// List of error messages.
    /// </summary>
    public List<Messages> ErrorMessages = [];

    /// <summary>
    /// List of warning messages.
    /// </summary>
    public List<Messages> WarningMessages = [];

    /// <summary>
    /// List of informational messages.
    /// </summary>
    public List<Messages> InformationMessages = [];

    /// <summary>
    /// List of success messages.
    /// </summary>
    public List<Messages> SuccessMessages = [];

    /// <summary>
    /// Gets or sets the dynamic content of the data.
    /// </summary>
    public dynamic Data { get; set; }
}