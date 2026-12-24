namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

/// <summary>
/// Provides extension methods for interacting with the JSONPlaceholder API.
/// </summary>
public static class JsonPlaceHolderServices
{
    /// <summary>
    /// Creates a new post in the JSONPlaceholder API.
    /// </summary>
    /// <param name="baseUri">The base URI of the API.</param>
    /// <param name="userId">The user ID for the new post.</param>
    /// <param name="title">The title of the new post.</param>
    /// <param name="body">The body content of the new post.</param>
    /// <returns>A <see cref="Result{PlaceholderPostResponse}"/> representing the API response.</returns>
    public static async Task<Result<PlaceholderPostResponse>> AddPlaceholderPost(
        this Uri baseUri,
        int userId,
        string title,
        string body) => await baseUri.PostAsync<PlaceholderPostResponse>(new CreateNewPostRequest
        {
            Title = title,
            Body = body,
            UserId = userId
        });

    /// <summary>
    /// Deletes a post from the JSONPlaceholder API.
    /// </summary>
    /// <param name="baseUri">The base URI of the API.</param>
    /// <param name="id">The ID of the post to delete.</param>
    /// <returns>A <see cref="Result{NoContentResponse}"/> representing the API response.</returns>
    public static async Task<Result<NoContentResponse>> DeletePlaceholderPost(
        this Uri baseUri,
        int id) => await baseUri.DeleteAsync<NoContentResponse>(new DeletePostRequest
        {
            Id = id
        });

    /// <summary>
    /// Retrieves posts filtered by user ID from the JSONPlaceholder API.
    /// </summary>
    /// <param name="baseUri">The base URI of the API.</param>
    /// <param name="userId">The user ID to filter posts by.</param>
    /// <returns>A <see cref="Result{List{PlaceholderPostResponse}}"/> representing the API response.</returns>
    public static async Task<Result<List<PlaceholderPostResponse>>> FilterPlaceholderPosts(
        this Uri baseUri,
        int userId) => await baseUri
        .GetAsync<List<PlaceholderPostResponse>>(new GetFilteredPostsRequest
        {
            UserId = userId
        });

    /// <summary>
    /// Retrieves comments for a specific post from the JSONPlaceholder API.
    /// </summary>
    /// <param name="baseUri">The base URI of the API.</param>
    /// <param name="id">The ID of the post to get comments for.</param>
    /// <returns>A <see cref="Result{List{CommentsResponse}}"/> representing the API response.</returns>
    public static async Task<Result<List<CommentsResponse>>> GetComments(
        this Uri baseUri,
        int id) => await baseUri.GetAsync<List<CommentsResponse>>(new GetCommentsRequest
        {
            Id = id
        });

    /// <summary>
    /// Retrieves a specific post from the JSONPlaceholder API.
    /// </summary>
    /// <param name="uri">The base URI of the API.</param>
    /// <param name="id">The ID of the post to retrieve.</param>
    /// <returns>A <see cref="Result{PlaceholderPostResponse}"/> representing the API response.</returns>
    public static async Task<Result<PlaceholderPostResponse>> GetPlaceholderPost(this Uri uri, int id) => await uri.GetAsync<PlaceholderPostResponse>(new GetPostRoute
    {
        Id = id
    });

    /// <summary>
    /// Retrieves all posts from the JSONPlaceholder API.
    /// </summary>
    /// <param name="uri">The base URI of the API.</param>
    /// <returns>A <see>
    ///         <cref>Result{List{PlaceholderPostResponse}}</cref>
    ///     </see>
    ///     representing the API response.</returns>
    public static async Task<Result<List<PlaceholderPostResponse>>> GetPlaceholderPosts(this Uri uri) => await uri
        .GetAsync<List<PlaceholderPostResponse>>(new GetPostsRequest());

    /// <summary>
    /// Applies a JSON Patch document to a post in the JSONPlaceholder API.
    /// </summary>
    /// <param name="uri">The base URI of the API.</param>
    /// <param name="patchDoc">The JSON Patch document to apply.</param>
    /// <param name="request">The patch request object.</param>
    /// <returns>A <see cref="Result{PlaceholderPostResponse}"/> representing the API response.</returns>
    public static async Task<Result<PlaceholderPostResponse>> PatchPlaceholderPost(
        this Uri uri,
        Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<PlaceholderPostWritable> patchDoc,
        PatchPostRequest request)
    {
        patchDoc
            .Operations
            .ForEach(op =>
            {
                request.Add(new JsonPatchElement
                {
                    op = op.op,
                    path = op.path,
                    value = op.value
                });
            });
        return await uri.PatchAsync<PlaceholderPostResponse>(request);
    }

    /// <summary>
    /// Updates a post in the JSONPlaceholder API.
    /// </summary>
    /// <param name="baseUri">The base URI of the API.</param>
    /// <param name="id">The ID of the post to update.</param>
    /// <param name="userId">The user ID associated with the post.</param>
    /// <param name="title">The new title for the post.</param>
    /// <param name="body">The new body content for the post.</param>
    /// <returns>A <see cref="Result{PlaceholderPostResponse}"/> representing the API response.</returns>
    public static async Task<Result<PlaceholderPostResponse>> UpdatePlaceholderPost(
        this Uri baseUri,
        int id,
        int userId,
        string title,
        string body)
    {
        var request = new PutPostRequest
        {
            id = id,
            title = title,
            body = body,
            userId = userId
        };
        return await baseUri.PutAsync<PlaceholderPostResponse>(request);
    }
}
