namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a GET request to retrieve a specific post from the JSONPlaceholder API.
/// </summary>
[Route("/posts/{Id}")]
public class GetPostRoute : IGet, IReturn<PlaceholderPostResponse>
{
    /// <summary>
    /// Gets the ID of the post to retrieve.
    /// </summary>
    public int Id { get; init; }
}