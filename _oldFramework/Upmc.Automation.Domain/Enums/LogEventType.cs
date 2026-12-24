namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Defines event types for logging in the automation framework.
/// </summary>
public enum LogEventType
{
    /// <summary>
    /// Indicates an assertion in the automation framework.
    /// </summary>
    Assertion,

    /// <summary>
    /// Indicates a failed assertion in the automation framework.
    /// </summary>
    AssertionFailed,

    /// <summary>
    /// Indicates a debug event in the automation framework.
    /// </summary>
    Debug,

    /// <summary>
    /// Indicates an exception event in the automation framework.
    /// </summary>
    Exception,

    /// <summary>
    /// Indicates an error event in the automation framework.
    /// </summary>
    Error,

    /// <summary>
    /// Indicates a general event in the automation framework.
    /// </summary>
    Event,

    /// <summary>
    /// Indicates a fatal event in the automation framework.
    /// </summary>
    Fatal,

    /// <summary>
    /// Indicates an inconclusive event in the automation framework.
    /// </summary>
    Inconclusive,

    /// <summary>
    /// Indicates an informational event in the automation framework.
    /// </summary>
    Information,

    /// <summary>
    /// Indicates a screenshot event in the automation framework.
    /// </summary>
    ScreenShot,

    /// <summary>
    /// Indicates a test step event in the automation framework.
    /// </summary>
    TestStep,

    /// <summary>
    /// Indicates a warning event in the automation framework.
    /// </summary>
    Warning
}