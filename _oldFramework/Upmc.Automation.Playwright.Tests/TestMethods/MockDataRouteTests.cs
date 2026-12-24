#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

// ReSharper disable UnusedAutoPropertyAccessor.Local
// ReSharper disable UnusedMember.Local
namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
[TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Playwright, TestTrait.Mocks)]
public sealed class MockDataRouteTests : PlaywrightBaseTest
{
    [TestMethod]
    public void GenerateMockRoutePayload_DefaultSingle_ReturnsModelAndJson()
    {
        var result = IPageMockDataExtensions.GenerateMockRoutePayload<MockPersonModel>();

        Verify(result.RawData is MockPersonModel).IsTrue("Verifies default payload returns the expected model type.");
        Verify(result.Json).IsNotNullOrEmpty("Verifies generated JSON payload is not null or empty.");

        var person = (MockPersonModel)result.RawData;
        Verify(person.Email).Contains("@", "Verifies generated email contains '@'.");
    }

    [TestMethod]
    public void GenerateMockRoutePayload_AsList_ReturnsConfiguredCount()
    {
        var result = IPageMockDataExtensions.GenerateMockRoutePayload<MockPersonModel>(new MockRouteResponseOptions
        {
            AsList = true,
            Count = 3,
            ConfigureOptions = options => options.Seed = 42,
        });

        Verify(result.RawData is List<MockPersonModel>).IsTrue("Verifies list payload returns a list of expected model type.");
        var people = (IReadOnlyList<MockPersonModel>)result.RawData;
        Verify(people.Count).Equals(3, "Verifies generated list count matches requested count.");
    }

    [TestMethod]
    public void GenerateMockRoutePayload_WithWrapper_AppliesEnvelope()
    {
        var result = IPageMockDataExtensions.GenerateMockRoutePayload<MockPersonModel>(new MockRouteResponseOptions
        {
            Wrapper = payload => new MockEnvelope
            {
                Data = payload,
                ErrorMessages = [],
            },
        });

        Verify(result.ResponsePayload is MockEnvelope).IsTrue("Verifies wrapper transforms response payload to expected envelope type.");
        Verify(result.Json).Contains("\"Data\"", "Verifies wrapped JSON contains Data property.");
        Verify(result.Json).Contains("\"ErrorMessages\"", "Verifies wrapped JSON contains ErrorMessages property.");
    }

    [TestMethod]
    public void GenerateErrorRoutePayload_Default_ReturnsStandardErrorEnvelope()
    {
        var result = IPageMockDataExtensions.GenerateErrorRoutePayload();

        Verify(result.Json).Contains("\"ErrorMessages\"", "Verifies default error payload contains ErrorMessages key.");
        Verify(result.Json).Contains("Simulated error response from mock route", "Verifies default error payload contains simulated error message.");
    }

    [TestMethod]
    public void GenerateMockRoutePayload_WithResponsePayload_UsesStaticPayload()
    {
        var payload = new { Code = "BAD_REQUEST", Message = "Invalid input" };

        var result = IPageMockDataExtensions.GenerateMockRoutePayload<MockPersonModel>(new MockRouteResponseOptions
        {
            ResponsePayload = payload,
            Status = (int)HttpStatusCode.BadRequest,
        });

        Verify(result.ResponsePayload is not null).IsTrue("Verifies response payload is populated.");
        Verify(result.Json).Contains("BAD_REQUEST", "Verifies static payload contents are used in response JSON.");
    }

    [TestMethod]
    public void ResolveDelayMilliseconds_WithJitter_ReturnsValueWithinRange()
    {
        for (var index = 0; index < 20; index++)
        {
            var delay = IPageMockDataExtensions.ResolveDelayMilliseconds(minDelayMilliseconds: 10, maxDelayMilliseconds: 20);
            Verify(delay is >= 10 and <= 20).IsTrue("Verifies jitter delay is within configured bounds.");
        }
    }

    [TestMethod]
    public async Task MockDataGetRouteAsync_WithOptions_FulfillsRouteWithGeneratedPayload()
    {
        const string routePattern = "**/api/people";
        var responseHeaders = new Dictionary<string, string> { ["x-test"] = "mock" };

        var pageMock = new Mock<IPage>();
        Func<IRoute, Task>? routeHandler = null;
        pageMock
            .Setup(page => page.RouteAsync(
                It.IsAny<string>(),
                It.IsAny<Func<IRoute, Task>>(),
                It.IsAny<PageRouteOptions?>()))
            .Callback<string, Func<IRoute, Task>, PageRouteOptions?>((_, handler, _) => routeHandler = handler)
            .ReturnsAsync(Mock.Of<IAsyncDisposable>());

        RouteFulfillOptions? fulfillOptions = null;
        var routeMock = new Mock<IRoute>();
        routeMock
            .Setup(route => route.FulfillAsync(It.IsAny<RouteFulfillOptions>()))
            .Callback<RouteFulfillOptions>(options => fulfillOptions = options)
            .Returns(Task.CompletedTask);

        var result = await pageMock.Object.MockDataGetRouteAsync<MockPersonModel>(
            routePattern,
            new MockRouteResponseOptions
            {
                Status = (int)HttpStatusCode.Accepted,
                ContentType = "application/vnd.mock+json",
                Headers = responseHeaders,
            });

        Verify(routeHandler is not null).IsTrue("Verifies route handler is registered.");
        await routeHandler!(routeMock.Object);

        Verify(fulfillOptions is not null).IsTrue("Verifies route fulfill options are provided.");
        Verify(fulfillOptions!.Status == (int)HttpStatusCode.Accepted).IsTrue("Verifies fulfilled status matches configured status.");
        Verify(fulfillOptions.ContentType!).Equals("application/vnd.mock+json", "Verifies fulfilled content type matches configured content type.");
        Verify(ReferenceEquals(fulfillOptions.Headers, responseHeaders)).IsTrue("Verifies fulfilled headers use configured response headers.");
        Verify(fulfillOptions.Body!).Equals(result.Json, "Verifies fulfilled body matches generated route payload JSON.");
    }

    [TestMethod]
    public async Task MockErrorRouteAsync_WithCustomPayload_FulfillsRouteWithErrorPayload()
    {
        const string routePattern = "**/api/error";
        var errorPayload = new { Code = "FAILED", Message = "Something went wrong." };

        var pageMock = new Mock<IPage>();
        Func<IRoute, Task>? routeHandler = null;
        pageMock
            .Setup(page => page.RouteAsync(
                It.IsAny<string>(),
                It.IsAny<Func<IRoute, Task>>(),
                It.IsAny<PageRouteOptions?>()))
            .Callback<string, Func<IRoute, Task>, PageRouteOptions?>((_, handler, _) => routeHandler = handler)
            .ReturnsAsync(Mock.Of<IAsyncDisposable>());

        RouteFulfillOptions? fulfillOptions = null;
        var routeMock = new Mock<IRoute>();
        routeMock
            .Setup(route => route.FulfillAsync(It.IsAny<RouteFulfillOptions>()))
            .Callback<RouteFulfillOptions>(options => fulfillOptions = options)
            .Returns(Task.CompletedTask);

        var result = await pageMock.Object.MockErrorRouteAsync(
            routePattern,
            status: (int)HttpStatusCode.BadGateway,
            errorPayload: errorPayload);

        Verify(routeHandler is not null).IsTrue("Verifies error route handler is registered.");
        await routeHandler!(routeMock.Object);

        Verify(fulfillOptions is not null).IsTrue("Verifies error route fulfill options are provided.");
        Verify(fulfillOptions!.Status == (int)HttpStatusCode.BadGateway).IsTrue("Verifies fulfilled status matches configured error status.");
        Verify(fulfillOptions.ContentType!).Equals("application/json", "Verifies fulfilled error content type is JSON.");
        Verify(fulfillOptions.Body!).Equals(result.Json, "Verifies fulfilled body matches generated error payload JSON.");
        Verify(result.Json).Contains("FAILED", "Verifies generated error payload JSON contains custom error code.");
    }

    [TestMethod]
    public void ResolveDelayMilliseconds_InvalidJitterRange_Throws()
    {
        try
        {
            _ = IPageMockDataExtensions.ResolveDelayMilliseconds(minDelayMilliseconds: 50, maxDelayMilliseconds: 10);
            Verify(false).IsTrue("Verifies invalid jitter bounds throw an ArgumentOutOfRangeException.");
        } catch (ArgumentOutOfRangeException)
        {
            Verify(true).IsTrue("Verifies invalid jitter bounds throw an ArgumentOutOfRangeException.");
        }
    }

    private sealed class MockPersonModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email value.
        /// </summary>
        [FakerAlias(Alias.Contact.Email)]
        public string Email { get; set; } = string.Empty;
    }

    private sealed class MockEnvelope
    {
        /// <summary>
        /// Gets or sets the payload.
        /// </summary>
        public object Data { get; set; } = null!;

        /// <summary>
        /// Gets or sets error messages.
        /// </summary>
        public object[] ErrorMessages { get; set; } = [];
    }
}
