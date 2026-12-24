namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents a generic result for an operation, including status, messages, and contextual data.
/// </summary>
public class GenericOperationResult : GenericModelBase
{
    /// <summary>
    /// An additional message associated with the response.
    /// </summary>
    public object AdditionalMessage { get; set; }

    /// <summary>
    /// The contextual entity involved in the response.
    /// </summary>
    public object ContextualEntity { get; set; }

    /// <summary>
    /// The contextual event action related to the response.
    /// </summary>
    public object ContextualEventAction { get; set; }

    /// <summary>
    /// A collection of debug text messages for troubleshooting.
    /// </summary>
    public List<string> DebugText = [];

    /// <summary>
    /// A collection of error messages related to the response.
    /// </summary>
    public List<string> ErrorMessages = [];

    /// <summary>
    /// The execution time of the response process.
    /// </summary>
    public string ExecutionTime { get; set; }

    /// <summary>
    /// A collection of informational messages related to the response.
    /// </summary>
    public List<string> InformationMessages = [];

    /// <summary>
    /// Indicates whether a success message is required.
    /// </summary>
    public bool NeedsSuccessMessage { get; set; }

    /// <summary>
    /// The serialized JSON body of the response.
    /// </summary>
    public object SerializedJSONBody { get; set; }

    /// <summary>
    /// The string representation of the serialized JSON body.
    /// </summary>
    public string SerializedJSONBodySerialized { get; set; }

    /// <summary>
    /// The status of the response.
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// The reason for the response status.
    /// </summary>
    public string StatusReason { get; set; }

    /// <summary>
    /// A collection of success messages related to the response.
    /// </summary>
    public List<string> SuccessMessages = [];

    /// <summary>
    /// Indicates whether entity descriptions should be pluralized.
    /// </summary>
    public bool UsePluralizedEntityDescription { get; set; }

    /// <summary>
    /// A collection of warning messages related to the response.
    /// </summary>
    public List<string> WarningMessages = [];
}