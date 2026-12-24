namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies back-off strategies for retry logic.
/// </summary>
public enum BackOffStrategy
{
    /// <summary>
    /// Linear back-off strategy.
    /// </summary>
    Linear = 1,

    /// <summary>
    /// Exponential back-off strategy.
    /// </summary>
    Exponential = 2
}