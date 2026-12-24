#nullable enable
namespace Upmc.Automation.Playwright.Extensions;

using Domain.MockData.Core;
using Upmc.Automation.Domain.MockData.Extensions;

/// <summary>
/// Provides extension methods for generating mock payloads and fulfilling Playwright routes.
/// </summary>
public static class IPageMockDataExtensions
{
    extension(IPage page)
    {
        /// <summary>
        /// Generates mock response content and fulfills a GET route with that payload.
        /// </summary>
        /// <typeparam name="T">
        /// The model type to generate.
        /// </typeparam>
        /// <param name="route">
        /// The route pattern to intercept.
        /// </param>
        /// <param name="options">
        /// Optional mock route response options.
        /// </param>
        /// <returns>
        /// A result containing the raw generated data, response payload, and serialized JSON.
        /// </returns>
        public async Task<MockRouteResult<object>> MockDataGetRouteAsync<T>(
            string route,
            MockRouteResponseOptions? options = null)
            where T : new()
        {
            var normalizedOptions = options ?? new MockRouteResponseOptions();
            var result = GenerateMockRoutePayload<T>(normalizedOptions);

            await page.RouteAsync(route, async interceptedRoute =>
            {
                var delayMilliseconds = ResolveDelayMilliseconds(
                    normalizedOptions.DelayMilliseconds,
                    normalizedOptions.MinDelayMilliseconds,
                    normalizedOptions.MaxDelayMilliseconds);

                if (delayMilliseconds > 0)
                {
                    await delayMilliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync();
                }

                await interceptedRoute.FulfillAsync(new RouteFulfillOptions
                {
                    Status = normalizedOptions.Status,
                    ContentType = normalizedOptions.ContentType,
                    Headers = normalizedOptions.Headers,
                    Body = result.Json,
                });
            });

            return result;
        }

        /// <summary>
        /// Fulfills a route using a standardized error response payload.
        /// </summary>
        /// <param name="route">
        /// The route pattern to intercept.
        /// </param>
        /// <param name="status">
        /// The HTTP status code to return. Defaults to 500.
        /// </param>
        /// <param name="errorPayload">
        /// Optional custom error payload.
        /// </param>
        /// <param name="delayMilliseconds">
        /// Optional delay before route fulfillment.
        /// </param>
        /// <param name="minDelayMilliseconds"></param>
        /// <param name="maxDelayMilliseconds"></param>
        /// <returns>
        /// A result containing the error response payload and serialized JSON.
        /// </returns>
        public async Task<MockRouteResult<object>> MockErrorRouteAsync(
            string route,
            int status = (int)HttpStatusCode.InternalServerError,
            object? errorPayload = null,
            int delayMilliseconds = 0,
            int? minDelayMilliseconds = null,
            int? maxDelayMilliseconds = null)
        {
            var result = GenerateErrorRoutePayload(errorPayload);

            await page.RouteAsync(route, async interceptedRoute =>
            {
                var resolvedDelayMilliseconds = ResolveDelayMilliseconds(
                    delayMilliseconds,
                    minDelayMilliseconds,
                    maxDelayMilliseconds);

                if (resolvedDelayMilliseconds > 0)
                {
                    await resolvedDelayMilliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync();
                }

                await interceptedRoute.FulfillAsync(new RouteFulfillOptions
                {
                    Status = status,
                    ContentType = "application/json",
                    Body = result.Json,
                });
            });

            return result;
        }
    }

    /// <summary>
    /// Generates mock payload output that can be used for route fulfillment.
    /// </summary>
    /// <typeparam name="T">
    /// The model type to generate.
    /// </typeparam>
    /// <param name="options">
    /// Optional generation and response options.
    /// </param>
    /// <returns>
    /// A result containing raw generated data, wrapped response payload, and serialized JSON.
    /// </returns>
    public static MockRouteResult<object> GenerateMockRoutePayload<T>(MockRouteResponseOptions? options = null)
        where T : new()
    {
        var normalizedOptions = options ?? new MockRouteResponseOptions();

        if (normalizedOptions.ResponsePayload != null)
        {
            return BuildResult(normalizedOptions.ResponsePayload, normalizedOptions.ResponsePayload);
        }

        if (normalizedOptions.Count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Count must be greater than zero.");
        }

        var registry = MockDataRegistry.CreateDefault();
        normalizedOptions.ConfigureRegistry?.Invoke(registry);

        object? rawData = normalizedOptions.AsList
            ? registry.GenerateMockMany<T>(normalizedOptions.Count, normalizedOptions.ConfigureOptions)
            : registry.GenerateMock<T>(normalizedOptions.ConfigureOptions);

        if (rawData == null)
        {
            throw new InvalidOperationException("Failed to generate mock route payload.");
        }

        var responsePayload = normalizedOptions.Wrapper != null
            ? normalizedOptions.Wrapper(rawData)
            : rawData;

        if (responsePayload == null)
        {
            throw new InvalidOperationException("Failed to generate mock route payload.");
        }

        return BuildResult(rawData, responsePayload);
    }

    /// <summary>
    /// Generates a standardized error response payload for route fulfillment.
    /// </summary>
    /// <param name="errorPayload">
    /// Optional custom payload. When null, a default envelope is returned.
    /// </param>
    /// <returns>
    /// A result containing error payload and serialized JSON.
    /// </returns>
    public static MockRouteResult<object> GenerateErrorRoutePayload(object? errorPayload = null)
    {
        var payload = errorPayload ?? new
        {
            ErrorMessages = new[] { "Simulated error response from mock route." },
            WarningMessages = Array.Empty<object>(),
            InformationMessages = Array.Empty<object>(),
            SuccessMessages = Array.Empty<object>(),
        };

        return BuildResult(payload, payload);
    }

    /// <summary>
    /// Resolves an effective delay value using fixed delay or jitter range settings.
    /// </summary>
    /// <param name="delayMilliseconds">
    /// Fixed delay in milliseconds.
    /// </param>
    /// <param name="minDelayMilliseconds">
    /// Optional minimum jitter delay in milliseconds.
    /// </param>
    /// <param name="maxDelayMilliseconds">
    /// Optional maximum jitter delay in milliseconds.
    /// </param>
    /// <returns>
    /// A delay value in milliseconds.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when any delay is negative, when only one jitter bound is provided, or when max is less than min.
    /// </exception>
    public static int ResolveDelayMilliseconds(
        int delayMilliseconds = 0,
        int? minDelayMilliseconds = null,
        int? maxDelayMilliseconds = null)
    {
        if (delayMilliseconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(delayMilliseconds), "Delay must be greater than or equal to zero.");
        }

        if ((minDelayMilliseconds.HasValue && !maxDelayMilliseconds.HasValue) ||
            (!minDelayMilliseconds.HasValue && maxDelayMilliseconds.HasValue))
        {
            throw new ArgumentOutOfRangeException(nameof(minDelayMilliseconds), "Both min and max jitter delays must be provided together.");
        }

        if (!minDelayMilliseconds.HasValue || !maxDelayMilliseconds.HasValue)
        {
            return delayMilliseconds;
        }

        if (minDelayMilliseconds.Value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minDelayMilliseconds), "Minimum jitter delay must be greater than or equal to zero.");
        }

        if (maxDelayMilliseconds.Value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDelayMilliseconds), "Maximum jitter delay must be greater than or equal to zero.");
        }

        if (maxDelayMilliseconds.Value < minDelayMilliseconds.Value)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDelayMilliseconds), "Maximum jitter delay must be greater than or equal to minimum jitter delay.");
        }

        return Random.Shared.Next(minDelayMilliseconds.Value, maxDelayMilliseconds.Value + 1);
    }

    private static MockRouteResult<object> BuildResult(object rawData, object responsePayload)
    {
        var json = JsonSerializer.Serialize(
            responsePayload,
            new JsonSerializerOptions { WriteIndented = true });

        return new MockRouteResult<object>
        {
            RawData = rawData,
            ResponsePayload = responsePayload,
            Json = json,
        };
    }
}
