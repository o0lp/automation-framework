#nullable enable
// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Provides extension methods for Playwright <see cref="IPage"/> objects to simplify and standardize element selection by test id, role, node type, and attributes for automated UI testing.
/// </summary>
public static class IResponseExtensions
{
    extension(IResponse? response)
    {
        /// <summary>
        /// Checks the <see cref="IResponse"/> object from UI tracing and throws an exception if the response is null or not 200.
        /// </summary>
        /// <param name="urlOrPredicate">The URL or predicate used for tracing.</param>
        /// <param name="url">The page URL for context in error messages.</param>
        public void CheckIResponse(string urlOrPredicate, string url)
        {
            var errorMessage = new StringBuilder();

            if (response == null)
            {
                errorMessage.AppendLine($"On Page {url}");
                errorMessage.AppendLine($"Unable to find service request for {urlOrPredicate}");
                throw new TestException(errorMessage.ToString());
            }

            if (response.Status == 200)
            {
                return;
            }

            errorMessage.AppendLine($"Expecting a 200 response from {response.Url}");
            errorMessage.AppendLine($"Actual response {response.Status}");
            errorMessage.AppendLine(response.StatusText);
            throw new TestException(errorMessage.ToString());
        }
    }
}