namespace Upmc.Automation.Api.Models;
/// <summary>
/// Represents a test model with date/time information.
/// </summary>
public class TestModelWithDateTime
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the created date.
    /// </summary>
    public DateTime CreatedDate { get; set; }
}