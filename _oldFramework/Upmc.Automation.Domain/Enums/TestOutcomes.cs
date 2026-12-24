namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Represents possible outcomes for a test case.
/// </summary>
public enum TestOutcomes
{
    /// <summary>
    /// Test passed.
    /// </summary>
    Pass,

    /// <summary>
    /// Test failed.
    /// </summary>
    Fail,

    /// <summary>
    /// Test completed with warnings.
    /// </summary>
    Warning
}