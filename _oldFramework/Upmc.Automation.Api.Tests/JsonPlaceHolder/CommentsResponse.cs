using System.Runtime.Serialization;

namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a comment response from the JSONPlaceholder API.
/// </summary>
[DataContract]
public record CommentsResponse
{
    /// <summary>
    /// Gets or sets the ID of the post associated with the comment.
    /// </summary>
    [DataMember(Name = "postId")]
    public int PostId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the comment.
    /// </summary>
    [DataMember(Name = "id")]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the comment author.
    /// </summary>
    [DataMember(Name = "name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the email address of the comment author.
    /// </summary>
    [DataMember(Name = "email")]
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the body content of the comment.
    /// </summary>
    [DataMember(Name = "body")]
    public string Body { get; set; }
}