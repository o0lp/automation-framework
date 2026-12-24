namespace Upmc.Automation.Api.Models;

/// <summary>
/// Represents a message with a title, main text, and debug information.
/// </summary>
public class MessageModel
{
    /// <summary>
    /// The title of the message.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// The main text content of the message.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Additional debug information related to the message.
    /// </summary>
    public string DebugText { get; set; }
}