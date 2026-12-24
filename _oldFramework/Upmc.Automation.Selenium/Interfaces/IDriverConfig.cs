namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Provides configuration methods for WebDriver binaries and browser versions.
/// </summary>
public interface IDriverConfig
{
    /// <summary>
    /// Gets the driver name.
    /// </summary>
    /// <returns>The driver name.</returns>
    string DriverName();

    /// <summary>
    /// Gets the URL for the driver binary.
    /// </summary>
    /// <returns>The URL for the driver binary.</returns>
    string GetUrl();

    /// <summary>
    /// Gets the binary name for the driver.
    /// </summary>
    /// <returns>The binary name.</returns>
    string GetBinaryName();

    /// <summary>
    /// Gets the latest version of the driver.
    /// </summary>
    /// <returns>The latest version string.</returns>
    string GetLatestVersion();

    /// <summary>
    /// Gets the browser version that matches the driver.
    /// </summary>
    /// <returns>The matching browser version string.</returns>
    string GetMatchingBrowserVersion();

    /// <summary>
    /// Gets a specific version of the driver.
    /// </summary>
    /// <param name="version">The version to get.</param>
    /// <returns>The specific version string.</returns>
    string GetSpecificVersion(string version);
}