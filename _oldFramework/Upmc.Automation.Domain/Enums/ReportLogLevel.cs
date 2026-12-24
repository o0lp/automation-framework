// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies log levels for reporting in the automation framework.
/// </summary>
public enum ReportLogLevel
{
    /// <summary>Debug log level.</summary>
    DEBUG = 6,
    /// <summary>Error log level.</summary>
    ERROR = 9,
    /// <summary>Exception log level.</summary>
    EXCEPTION = 7,
    /// <summary>Fail log level.</summary>
    FAIL = 3,
    /// <summary>Fatal log level.</summary>
    FATAL = 8,
    /// <summary>Inconclusive log level.</summary>
    INCONCLUSIVE = 10,
    /// <summary>Information log level.</summary>
    INFORMATION = 11,
    /// <summary>General log level.</summary>
    LOG = 0,
    /// <summary>Pass log level.</summary>
    PASS = 1,
    /// <summary>Screenshot log level.</summary>
    SCREENSHOT = 12,
    /// <summary>Test step log level.</summary>
    TESTSTEP = 4,
    /// <summary>Warning log level.</summary>
    WARN = 2
}