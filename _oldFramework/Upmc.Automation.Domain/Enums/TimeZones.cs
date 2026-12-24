using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported time zones for automation.
/// </summary>
public enum TimeZones
{
    /// <summary>Arizona time zone (America/Phoenix).</summary>
    [Description("America/Phoenix")] Arizona,
    /// <summary>Central time zone (America/Chicago).</summary>
    [Description("America/Chicago")] Central,
    /// <summary>Eastern time zone (America/New_York).</summary>
    [Description("America/New_York")] Eastern,
    /// <summary>Hawaii time zone (America/Honolulu).</summary>
    [Description("America/Honolulu")] Hawaii,
    /// <summary>Indiana Marengo time zone (Indiana/Marengo).</summary>
    [Description("Indiana/Marengo")] IndianaMarengo,
    /// <summary>Indiana Indianapolis time zone (Indiana/Indianapolis).</summary>
    [Description("Indiana/Indianapolis")] IndianaIndianapolis,
    /// <summary>Indiana Starke time zone (Indiana/Knox).</summary>
    [Description("Indiana/Knox")] IndianaStarke,
    /// <summary>Indiana Pike time zone (Indiana/Petersburg).</summary>
    [Description("Indiana/Petersburg")] IndianaPike,
    /// <summary>Indiana Tell City time zone (Indiana/Tell_City).</summary>
    [Description("Indiana/Tell_City")] IndianaTellCity,
    /// <summary>Indiana Switzerland time zone (Indiana/Vevay).</summary>
    [Description("Indiana/Vevay")] IndianaSwitzerland,
    /// <summary>Indiana Vincennes time zone (Indiana/Vincennes).</summary>
    [Description("Indiana/Vincennes")] IndianaVincennes,
    /// <summary>Indiana Pulaski time zone (Indiana/Winamac).</summary>
    [Description("Indiana/Winamac")] IndianaPulaski,
    /// <summary>Kentucky time zone (Kentucky/Louisville).</summary>
    [Description("Kentucky/Louisville")] Kentucky,
    /// <summary>Kentucky Jefferson time zone (Kentucky/Louisville).</summary>
    [Description("Kentucky/Louisville")] KentuckyJefferson,
    /// <summary>Kentucky Wayne time zone (Kentucky/Monticello).</summary>
    [Description("Kentucky/Monticello")] KentuckyWayne,
    /// <summary>Mountain time zone (America/Denver).</summary>
    [Description("America/Denver")] Mountain,
    /// <summary>North Dakota Oliver County time zone (North_Dakota/Center).</summary>
    [Description("North_Dakota/Center")] NorthDakotaOliverCounty,
    /// <summary>North Dakota Morton time zone (North_Dakota/New_Salem).</summary>
    [Description("North_Dakota/New_Salem")] NorthDakotaMorton,
    /// <summary>North Dakota Mercer time zone (North_Dakota/Beulah).</summary>
    [Description("North_Dakota/Beulah")] NorthDakotaMercer,
    /// <summary>Oregon time zone (America/Boise).</summary>
    [Description("America/Boise")] Oregon,
    /// <summary>Pacific time zone (America/Los_Angeles).</summary>
    [Description("America/Los_Angeles")] Pacific,
    /// <summary>Puerto Rico time zone (America/Puerto_Rico).</summary>
    [Description("America/Puerto_Rico")] PuertoRico,
    /// <summary>Virgin Islands time zone (America/St_Thomas).</summary>
    [Description("America/St_Thomas")] VirginIslands
}