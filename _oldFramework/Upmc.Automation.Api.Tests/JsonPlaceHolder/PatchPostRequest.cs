// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a PATCH request to update a post in the JSONPlaceholder API.
/// </summary>
[Route("/posts/{Id}")]
public class PatchPostRequest : JsonPatchElementList, IPatch, IReturn<PlaceholderPostResponse>
{
    /// <summary>
    /// Gets the ID of the post to update.
    /// </summary>
    public required int Id { get; init; }
}