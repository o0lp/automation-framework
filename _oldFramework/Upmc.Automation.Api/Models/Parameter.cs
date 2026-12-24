namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents a parameter used in a service request.
/// </summary>
public class Parameter
{
    /// <summary>
    /// The name of the parameter.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The value associated with the parameter.
    /// </summary>
    public string Value { get; set; }

    /// <summary>
    /// The type of the parameter (e.g., header, query, body).
    /// </summary>
    public ParameterType ParameterType { get; set; }
}