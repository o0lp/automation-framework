#nullable enable
// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Represents a GET request to retrieve all posts from the JSONPlaceholder API.
/// </summary>
[Route("/posts")]
public class GetPostsRequest : IGet, IReturn<List<PlaceholderPostResponse>>;