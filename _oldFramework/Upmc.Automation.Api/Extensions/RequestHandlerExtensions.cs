using System.Net.Mime;
using System.Threading;

namespace Upmc.Automation.Api.Extensions;

/// <summary>
/// Provides extension methods for handling HTTP requests and responses for API testing.
/// </summary>
public static class RequestHandlerExtensions
{
    extension(Uri apiBaseUri)
    {
        /// <summary>
        /// Sends a DELETE request and returns the result.
        /// </summary>
        /// <typeparam name="TResponse">The response type.</typeparam>
        /// <param name="request">The DELETE request object.</param>
        /// <returns>A <see cref="Result{TResponse}"/> containing the HTTP response and deserialized content.</returns>
        public async Task<Result<TResponse>> DeleteAsync<TResponse>(
            IDelete request) where TResponse : class
        {
            using var response = await CreateIServiceClient(apiBaseUri).SendAsync<HttpResponseMessage>(request).ConfigureAwait(false);
            return new Result<TResponse>(response, await response.DeserializeResponseContent<TResponse>()!);
        }

        /// <summary>
        /// Sends a GET request and returns the result.
        /// </summary>
        /// <typeparam name="TResponse">The response type.</typeparam>
        /// <param name="request">The GET request object.</param>
        /// <returns>A <see cref="Result{TResponse}"/> containing the HTTP response and deserialized content.</returns>
        public async Task<Result<TResponse>> GetAsync<TResponse>(
            IGet request) where TResponse : class
        {
            using var response = await CreateIServiceClient(apiBaseUri).SendAsync<HttpResponseMessage>(request).ConfigureAwait(false);
            return new Result<TResponse>(response, await response.DeserializeResponseContent<TResponse>()!);
        }

        /// <summary>
        /// Sends a POST request and returns the result.
        /// </summary>
        /// <typeparam name="TResponse">The response type.</typeparam>
        /// <param name="request">The POST request object.</param>
        /// <returns>A <see cref="Result{TResponse}"/> containing the HTTP response and deserialized content.</returns>
        public async Task<Result<TResponse>> PostAsync<TResponse>(
            IPost request) where TResponse : class
        {
            using var response = await CreateIServiceClient(apiBaseUri).SendAsync<HttpResponseMessage>(request).ConfigureAwait(false);
            return new Result<TResponse>(response, response.DeserializeResponseContent<TResponse>().GetAwaiter().GetResult()!);
        }

        /// <summary>
        /// Sends a PATCH request and returns the result, with an optional timeout.
        /// </summary>
        /// <typeparam name="TResponse">The response type.</typeparam>
        /// <param name="request">The PATCH request object.</param>
        /// <param name="timeout">The timeout for the request.</param>
        /// <returns>A <see cref="Result{TResponse}"/> containing the HTTP response and deserialized content.</returns>
        public async Task<Result<TResponse>> PatchAsync<TResponse>(
            IPatch request,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium) where TResponse : class
        {
            var token = new CancellationTokenSource(timeout.TimeoutToInt()).Token;
            using var response = await CreateIServiceClient(apiBaseUri).SendAsync<HttpResponseMessage>(request, token).ConfigureAwait(false);
            return new Result<TResponse>(response, await response.DeserializeResponseContent<TResponse>()!);
        }

        /// <summary>
        /// Sends a PUT request and returns the result.
        /// </summary>
        /// <typeparam name="TResponse">The response type.</typeparam>
        /// <param name="request">The PUT request object.</param>
        /// <returns>A <see cref="Result{TResponse}"/> containing the HTTP response and deserialized content.</returns>
        public async Task<Result<TResponse>> PutAsync<TResponse>(
            IPut request) where TResponse : class
        {
            using var response = await CreateIServiceClient(apiBaseUri).SendAsync<HttpResponseMessage>(request).ConfigureAwait(false);
            return new Result<TResponse>(response, response.DeserializeResponseContent<TResponse>().GetAwaiter().GetResult()!);
        }
    }

    /// <summary>
    /// Deserializes the HTTP response content to the specified type.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="response">The HTTP response message.</param>
    /// <returns>The deserialized response content, or default if not applicable.</returns>
    public static async Task<T> DeserializeResponseContent<T>(this HttpResponseMessage response)
    {
        if (response is { IsSuccessStatusCode: false, StatusCode: not HttpStatusCode.Conflict })
        {
            return default;
        }

        var content = await response.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(content)
            ? default
            : Serializer.Deserialize<T>(content);
    }

    private const string ApplicationJson = "application/json";

    /// <summary>
    /// Creates an <see cref="IServiceClient"/> for the specified base URI and media type.
    /// </summary>
    /// <param name="baseUri">The base URI for the service client.</param>
    /// <param name="mediaType">The media type to accept (default is application/json).</param>
    /// <returns>An initialized <see cref="IServiceClient"/>.</returns>
    private static IServiceClient CreateIServiceClient(
        Uri baseUri,
        string mediaType = MediaTypeNames.Application.Json) => JsonServiceClientExtensions.InitJsonApiClient(baseUri, headers: new NameValueCollection { { "accept", mediaType } });
}