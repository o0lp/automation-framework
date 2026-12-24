using System.ComponentModel;

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Defines types of automation tests supported by the framework.
/// </summary>
public enum AutomationTestTypes
{
    /// <summary>
    /// API test type.
    /// </summary>
    [Description("API")] API,

    /// <summary>
    /// Mobile test type.
    /// </summary>
    [Description("Mobile")] MOBILE,

    /// <summary>
    /// Unit test type.
    /// </summary>
    [Description("Unit")] UNIT,

    /// <summary>
    /// Web test type.
    /// </summary>
    [Description("Web")] WEB,

    /// <summary>
    /// Web test type with no assembly initialization.
    /// </summary>
    [Description("Web - No Assembly Initialization")] WEB_NO_ASSEM_INIT
}