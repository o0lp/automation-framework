using System.Net.Http;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// web extension methods
/// </summary>
public static class WebExtensions
{
    extension(Uri uri)
    {
        /// <summary>
        /// gets the response status code for a given link
        /// </summary>
        /// <returns></returns>
        public HttpStatusCode GetLinkResponseStatusCode() => GetResponseStatusCode(uri).Result.StatusCode;

        private async Task<HttpResponseMessage> GetResponseStatusCode()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            return await Client.SendAsync(request);
        }
    }

    private static readonly HttpClient Client = new();
}
