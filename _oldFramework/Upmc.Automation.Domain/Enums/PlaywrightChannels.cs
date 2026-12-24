using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported Playwright browser channels.
/// </summary>
public enum PlaywrightChannels
{
    /// <summary>
    /// Google Chrome stable channel.
    /// </summary>
    [Description("chrome")]
    Chrome,

    /// <summary>
    /// Microsoft Edge stable channel.
    /// </summary>
    [Description("msedge")]
    MsEdge,

    /// <summary>
    /// Google Chrome Beta channel.
    /// </summary>
    [Description("chrome-beta")]
    ChromeBeta,

    /// <summary>
    /// Microsoft Edge Beta channel.
    /// </summary>
    [Description("msedge-beta")]
    MsEdgeBeta,

    /// <summary>
    /// Google Chrome Dev channel.
    /// </summary>
    [Description("chrome-dev")]
    ChromeDev,

    /// <summary>
    /// Microsoft Edge Dev channel.
    /// </summary>
    [Description("msedge-dev")]
    MsEdgeDev,

    /// <summary>
    /// Google Chrome Canary channel.
    /// </summary>
    [Description("chrome-canary")]
    ChromeCanary,

    /// <summary>
    /// Microsoft Edge Canary channel.
    /// </summary>
    [Description("msedge-canary")]
    MsEdgeCanary
}