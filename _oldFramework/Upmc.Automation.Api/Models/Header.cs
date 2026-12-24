namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents an HTTP header with a name and value.
/// </summary>
public class Header
{
    /// <summary>
    /// Gets or sets the name of the header.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the value of the header.
    /// </summary>
    public string Value { get; set; }
}