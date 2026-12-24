namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Provides binary setup services for downloading and extracting binaries.
/// </summary>
public interface IBinaryService
{
    /// <summary>
    /// Downloads and sets up a binary from a URL, extracting it to the specified destinations.
    /// </summary>
    /// <param name="url">The URL to download the binary from.</param>
    /// <param name="zipDestination">The destination path for the downloaded zip file.</param>
    /// <param name="binDestination">The destination path for the extracted binary.</param>
    /// <returns>The path to the setup binary.</returns>
    string SetupBinary(string url, string zipDestination, string binDestination);
}