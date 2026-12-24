namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents a single JSON Patch operation (RFC 6902) for partial updates.
/// </summary>
public class JsonPatchElement
{
    /// <summary>
    /// Gets or sets the operation type (e.g., "add", "remove", "replace", "move", "copy").
    /// </summary>
    public string op { get; set; }

    /// <summary>
    /// Gets or sets the JSON path to apply the operation to.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the value to use in the operation.
    /// </summary>
    public object value { get; set; }
}