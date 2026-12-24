namespace Upmc.Automation.Domain.DataModels;

/// <summary>
/// retry result data model
/// </summary>
public class RetryResult
{
    /// <summary>
    /// success flag
    /// </summary>
    public bool Success { get; set; }
    /// <summary>
    /// last exception
    /// </summary>
    public Exception LastException { get; set; }
}