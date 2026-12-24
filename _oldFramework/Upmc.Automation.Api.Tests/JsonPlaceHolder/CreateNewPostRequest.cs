namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a POST request to create a new post in the JSONPlaceholder API.
/// </summary>
[Route("/posts")]
public class CreateNewPostRequest : IPost, IReturn<PlaceholderPostResponse>
{
    /// <summary>
    /// Gets or sets the user ID associated with the new post.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the title of the new post.
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Gets or sets the body content of the new post.
    /// </summary>
    public string Body { get; set; } = null!;
}