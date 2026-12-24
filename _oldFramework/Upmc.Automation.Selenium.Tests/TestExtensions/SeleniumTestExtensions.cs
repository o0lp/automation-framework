namespace Upmc.Automation.Selenium.Tests.TestExtensions;

internal static class SeleniumTestExtensions
{
    extension(AvailablePageLinks link)
    {
        /// <summary>
        /// Gets the file path to the HTML source file for the specified available page link.
        /// </summary>
        /// <returns>The full file path to the HTML source file.</returns>
        public string GetAvailablePageHtmlSourceFilePath()
        {
            var folder = $@"\Assets\Html\{link.RelativePath}";
            return Directory.GetCurrentDirectory().CombineWith(folder, string.Empty);
        }

        /// <summary>
        /// Gets the URI for the specified page link based on the automation base's application base URI.
        /// </summary>
        /// <returns>The constructed URI for the page link.</returns>
        /// <exception cref="Exception">Thrown if a valid URI cannot be created.</exception>
        public Uri GetUri()
        {
            var baseUri = new Uri(DomainSettings.URL);

            if (link.RelativePath.IsNullOrEmpty())
            {
                return baseUri;
            }

            var relativeUri = new Uri(link.RelativePath, UriKind.Relative);

            return !Uri.TryCreate(baseUri, relativeUri, out var uri)
                ? throw new Exception($"Could not create a valid Url for base uri \"{baseUri}\" [relative uri: \"{relativeUri}\"]")
                : uri;
        }
    }
}
