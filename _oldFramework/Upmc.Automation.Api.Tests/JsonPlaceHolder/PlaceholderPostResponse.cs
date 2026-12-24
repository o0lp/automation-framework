using System.Text.Json.Serialization;

namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents the response for a post from the JSONPlaceholder API.
/// </summary>
public record PlaceholderPostResponse
{
    /// <summary>
    /// Gets or sets the user ID associated with the post.
    /// </summary>
    [JsonPropertyName("userId")]
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the post.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the post.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the body content of the post.
    /// </summary>
    [JsonPropertyName("body")]
    public string Body { get; set; }
}