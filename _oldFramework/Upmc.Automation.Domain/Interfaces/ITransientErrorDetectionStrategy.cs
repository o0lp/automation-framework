namespace Upmc.Automation.Domain.Interfaces;

/// <summary>
/// Provides a strategy for detecting transient errors.
/// </summary>
public interface ITransientErrorDetectionStrategy
{
    /// <summary>
    /// Determines whether the specified exception is considered transient.
    /// </summary>
    /// <param name="ex">The exception to evaluate.</param>
    /// <returns>True if the exception is transient; otherwise, false.</returns>
    bool IsTransient(Exception ex);
}