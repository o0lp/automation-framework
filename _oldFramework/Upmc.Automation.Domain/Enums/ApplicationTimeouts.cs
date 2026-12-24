namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Defines timeout values for application operations in milliseconds.
/// </summary>
public enum ApplicationTimeouts
{
    /// <summary>Ultra-fast timeout (25 ms).</summary>
    UltraFast = 25,
    /// <summary>Superfast timeout (175 ms).</summary>
    SuperFast = 175,
    /// <summary>Fast timeout (475 ms).</summary>
    Fast = 475,
    /// <summary>Quick timeout (775 ms).</summary>
    Quick = 775,
    /// <summary>Medium quick timeout (975 ms).</summary>
    MediumQuick = 975,
    /// <summary>Super short timeout (1275 ms).</summary>
    SuperShort = 1275,
    /// <summary>Short timeout (1875 ms).</summary>
    Short = 1875,
    /// <summary>Medium fast timeout (3275 ms).</summary>
    MediumFast = 3275,
    /// <summary>Medium short timeout (4275 ms).</summary>
    MediumShort = 4275,
    /// <summary>Intermediate timeout (7500 ms).</summary>
    Intermediate = 7500,
    /// <summary>Implicit wait timeout (15000 ms).</summary>
    Implicit = 15000,
    /// <summary>Medium timeout (25000 ms).</summary>
    Medium = 25000,
    /// <summary>Page load timeout (30000 ms).</summary>
    PageLoad = 30000,
    /// <summary>Medium long timeout (45000 ms).</summary>
    MediumLong = 45000,
    /// <summary>Long timeout (60000 ms).</summary>
    Long = 60000,
    /// <summary>Extra long timeout (75000 ms).</summary>
    ExtraLong = 75000,
    /// <summary>Extended timeout (90000 ms).</summary>
    Extended = 90000,
    /// <summary>Very long timeout (120000 ms).</summary>
    VeryLong = 120000,
    /// <summary>Super long timeout (180000 ms).</summary>
    SuperLong = 180000,
    /// <summary>Really long timeout (240000 ms).</summary>
    ReallyLong = 240000,
    /// <summary>Really extended timeout (300000 ms).</summary>
    ReallyExtended = 300000,
    /// <summary>Super extended timeout (480000 ms).</summary>
    SuperExtended = 480000
}