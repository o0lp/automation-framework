namespace Upmc.Automation.Api.Reporting.Runner;

/// <summary>
/// Represents a message with a title, text content, and debug information.
/// </summary>
public class Messages
{
    /// <summary>
    /// Gets or sets the title of the message.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the content of the message.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Gets or sets the debug information related to the message.
    /// </summary>
    public string DebugText { get; set; }
}