// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a GET request to retrieve filtered posts from the JSONPlaceholder API.
/// </summary>
[Route("/posts")]
public class GetFilteredPostsRequest : IGet, IReturn<List<PlaceholderPostResponse>>
{
    /// <summary>
    /// Gets the user ID to filter posts by.
    /// </summary>
    public int UserId { get; init; }
}