#nullable enable
using System.Net.Http.Headers;

namespace Upmc.Automation.Api.Extensions;

/// <summary>
/// json service client extension methods
/// </summary>
public static class JsonServiceClientExtensions
{
    extension(Uri uri)
    {
        /// <summary>
        /// Wrapper method that provides a quick means of submitting a GET
        /// request to the specified Uri and returns a boolean value
        /// to indicate success or failure
        /// </summary>
        /// <returns>A <see cref="bool"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public async Task<bool> CheckLinkUri()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            using var response = await new HttpClient().SendAsync(request);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Wrapper method to allow reuse of a single instance of an HttpClient which provides
        /// a class for sending HTTP requests and receiving HTTP responses from a resource
        /// identified by a URI.
        /// </summary>
        /// <returns>An instance of the <see cref="HttpClient"/></returns>
        public HttpClient InitHttpClient(
            string? authToken = null)
        {
            var client = new HttpClient();

            client.BaseAddress = uri;

            if (authToken is not null)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
            }

            return client;
        }

        /// <summary>
        /// Strongly-typed generic service client that provides an
        /// end-to-end type-safe communication gateway from client to server
        /// </summary>
        /// <param name="authToken"></param>
        /// <param name="headers"></param>
        /// <returns><see cref="IServiceClient"/></returns>
        public IServiceClient InitJsonApiClient(
            string? authToken = null,
            NameValueCollection? headers = null)
        {
            var client = new JsonApiClient(uri.AbsoluteUri);

            if (authToken is not null)
            {
                client.BearerToken = authToken;
            }

            if (headers is null)
            {
                return client;
            }

            foreach (var key in headers.AllKeys)
            {
                client.AddHeader(key!, headers[key]!);
            }
            return client;
        }

        /// <summary>
        /// Strongly-typed generic service client that provides an
        /// end-to-end type-safe communication gateway from client to server
        /// </summary>
        /// <param name="authToken"></param>
        /// <param name="timeout"></param>
        /// <param name="readWriteTimeout"></param>
        /// <returns><see cref="IServiceClient"/></returns>
        public IServiceClient InitJsonServiceClient(
            string? authToken = null,
            ApplicationTimeouts? timeout = null,
            ApplicationTimeouts? readWriteTimeout = null)
        {
            using var client = new JsonServiceClient(uri.AbsoluteUri);

            if (authToken is not null)
            {
                client.BearerToken = authToken;
            }

            return true switch
            {
                { } when timeout != null && readWriteTimeout != null => ServiceClientTimeouts(client, timeout.Value, readWriteTimeout.Value),
                _ => client
            };
        }
    }

    extension(string baseUrl)
    {
        /// <summary>
        /// Extension method where the 'this' modifier will extend the type of
        /// the first parameter, Uniform Resource Indicator (uri) in this case
        /// </summary>
        /// <param name="timeoutMs"></param>
        /// <param name="readWriteTimeoutMs"></param>
        /// <returns><see cref="IServiceClient"/></returns>
        public IServiceClient InitJsonServiceClient(
            ApplicationTimeouts? timeoutMs = null,
            ApplicationTimeouts? readWriteTimeoutMs = null)
        {
            using var client = new JsonServiceClient(baseUrl);
            return true switch
            {
                { } when timeoutMs is not null && readWriteTimeoutMs is not null => ServiceClientTimeouts(client, timeoutMs.Value, readWriteTimeoutMs.Value),
                _ => client
            };
        }
    }

    /// <summary>
    /// Wrapper method to allow reuse of a single instance of an HttpClient which provides
    /// a class for sending HTTP requests and receiving HTTP responses from a resource
    /// identified by a URI.
    /// </summary>
    /// <returns>An instance of the <see cref="System.Net.Http.HttpClient"/></returns>
    public static HttpClient InitHttpClient(
        string? authToken = null,
        HttpClientHandler? handler = null)
    {
        var client = new HttpClient();

        client = handler != null
            ? new HttpClient(handler)
            : client;

        if (authToken is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
        }

        return client;
    }

    private static JsonServiceClient ServiceClientTimeouts(
        JsonServiceClient client,
        ApplicationTimeouts timeoutMs,
        ApplicationTimeouts readWriteTimeoutMs)
    {
        client.Timeout = TimeSpan.FromMilliseconds(timeoutMs.TimeoutToInt());
        client.ReadWriteTimeout = TimeSpan.FromMilliseconds(readWriteTimeoutMs.TimeoutToInt());
        return client;
    }
}