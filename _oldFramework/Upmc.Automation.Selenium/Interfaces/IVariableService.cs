namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Provides a service for setting up variables from a specified path.
/// </summary>
public interface IVariableService
{
    /// <summary>
    /// Sets up a variable using the specified path.
    /// </summary>
    /// <param name="path">The path to use for setting up the variable.</param>
    void SetupVariable(string path);
}