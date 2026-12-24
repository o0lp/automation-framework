using System.Text.Json.Serialization;

namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a writable post for the JSONPlaceholder API.
/// </summary>
public record PlaceholderPostWritable
{
    /// <summary>
    /// Gets or sets the body content of the post.
    /// </summary>
    [JsonPropertyName("body")]
    public string Body { get; set; }

    /// <summary>
    /// Gets or sets the user ID associated with the post.
    /// </summary>
    [JsonPropertyName("userId")]
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the title of the post.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; set; }
}