namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a DELETE request to remove a post in the JSONPlaceholder API.
/// </summary>
[Route("/posts/{Id}")]
public class DeletePostRequest : IDelete, IReturnVoid
{
    /// <summary>
    /// Gets the ID of the post to delete.
    /// </summary>
    public int Id { get; init; }
}