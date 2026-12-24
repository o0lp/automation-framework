namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a request to retrieve comments for a specific post from the API.
/// </summary>
[Route("/posts/{Id}/comments")]
public class GetCommentsRequest : IGet, IReturn<List<CommentsResponse>>
{
    /// <summary>
    /// Gets the ID of the post for which to retrieve comments.
    /// </summary>
    public int Id { get; init; }
}