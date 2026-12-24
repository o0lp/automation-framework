namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents generated route-mock output including raw and response payloads.
/// </summary>
/// <typeparam name="TRawData">
/// Type of the unwrapped raw generated data.
/// </typeparam>
public sealed class MockRouteResult<TRawData>
{
    /// <summary>Gets or sets the unwrapped generated data.</summary>
    public TRawData RawData { get; set; } = default!;

    /// <summary>Gets or sets the response payload after optional wrapper application.</summary>
    public object ResponsePayload { get; set; } = default!;

    /// <summary>Gets or sets the serialized JSON body used for route fulfillment.</summary>
    public string Json { get; set; } = string.Empty;
}
