#nullable enable
namespace Upmc.Automation.Playwright.Models;

using Domain.MockData.Configuration;
using Domain.MockData.Core;

/// <summary>
/// Defines options for generating and fulfilling mocked Playwright route responses.
/// </summary>
public sealed class MockRouteResponseOptions
{
    /// <summary>Gets or sets whether generated payload should be a list.</summary>
    public bool AsList { get; set; }

    /// <summary>Gets or sets the number of items to generate when <see cref="AsList"/> is true.</summary>
    public int Count { get; set; } = 1;

    /// <summary>Gets or sets the HTTP status code for the fulfilled route response.</summary>
    public int Status { get; set; } = (int)HttpStatusCode.OK;

    /// <summary>Gets or sets the response content type.</summary>
    public string ContentType { get; set; } = "application/json";

    /// <summary>Gets or sets optional response headers.</summary>
    public Dictionary<string, string> Headers { get; set; } = [];

    /// <summary>Gets or sets an optional delay in milliseconds before fulfilling the response.</summary>
    public int DelayMilliseconds { get; set; }

    /// <summary>Gets or sets the minimum jitter delay in milliseconds.</summary>
    public int? MinDelayMilliseconds { get; set; }

    /// <summary>Gets or sets the maximum jitter delay in milliseconds.</summary>
    public int? MaxDelayMilliseconds { get; set; }

    /// <summary>Gets or sets optional payload wrapper function.</summary>
    public Func<object, object>? Wrapper { get; set; }

    /// <summary>Gets or sets a fixed payload used directly for the response body.</summary>
    public object? ResponsePayload { get; set; }

    /// <summary>Gets or sets optional callback to customize the mock data registry.</summary>
    public Action<MockDataRegistry>? ConfigureRegistry { get; set; }

    /// <summary>Gets or sets optional callback to customize generation options.</summary>
    public Action<MockDataOptions>? ConfigureOptions { get; set; }
}
