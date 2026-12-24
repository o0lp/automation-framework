#nullable enable
using AwesomeAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
[TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Playwright, TestTrait.Mocks)]
public sealed class NavigationErrorTests
{
    private const string Url = "https://example.test/";
    private Mock<IPage> _page = null!;
    private BaseLog _logging = null!;
    private PageBase _pageBase = null!;

    [TestInitialize]
    public void Setup()
    {
        _page = new Mock<IPage>();
        _page.SetupGet(page => page.Url).Returns("about:blank");
        _page.Setup(page => page.Locator(It.IsAny<string>(), It.IsAny<PageLocatorOptions>()))
            .Returns(Mock.Of<ILocator>());
        _page.Setup(page => page.ScreenshotAsync(It.IsAny<PageScreenshotOptions>())).ReturnsAsync([]);
        _logging = new BaseLog([]);
        _pageBase = new PageBase(_page.Object, _logging);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task GotoAsync_NavigationThrows_PreservesCauseAndContext(bool timeout)
    {
        Exception cause = timeout
            ? new TimeoutException("Timeout 30000ms exceeded while navigating.")
            : new PlaywrightException("net::ERR_NAME_NOT_RESOLVED");
        _page.Setup(page => page.GotoAsync(Url, It.IsAny<PageGotoOptions>())).ThrowsAsync(cause);

        var exception = await Assert.ThrowsExactlyAsync<TestException>(() => _pageBase.GotoAsync(Url));

        exception.InnerException.Should().BeSameAs(cause);
        exception.Message.Should().Contain(Url)
            .And.Contain(nameof(WaitUntilState.DOMContentLoaded))
            .And.Contain("about:blank")
            .And.Contain(cause.GetType().Name)
            .And.Contain(cause.Message);
        _logging.LogEntries.Should().Contain(entry => entry.LogLevel == LogLevel.Error && entry.Message.Contains(cause.Message));
    }

    [TestMethod]
    public async Task GotoAsync_NoResponse_ExplainsFailureWithoutNullReferenceException()
    {
        _page.Setup(page => page.GotoAsync(Url, It.IsAny<PageGotoOptions>())).ReturnsAsync((IResponse?)null);

        var exception = await Assert.ThrowsExactlyAsync<TestException>(() => _pageBase.GotoAsync(Url));

        exception.InnerException.Should().BeNull();
        exception.Message.Should().Contain(Url).And.Contain("No HTTP response was returned.");
        _logging.ErrorCount.Should().Be(1);
    }

    [TestMethod]
    [DataRow(200)]
    [DataRow(201)]
    [DataRow(204)]
    [DataRow(299)]
    public async Task GotoAsync_Success_ReturnsResponseAndPreservesWaitState(int status)
    {
        var response = new Mock<IResponse>();
        response.SetupGet(value => value.Status).Returns(status);
        response.SetupGet(value => value.Url).Returns(Url);
        _page.Setup(page => page.GotoAsync(Url, It.IsAny<PageGotoOptions>())).ReturnsAsync(response.Object);

        var result = await _pageBase.GotoAsync(Url, WaitUntilState.NetworkIdle);

        result.Should().BeSameAs(response.Object);
        _logging.ErrorCount.Should().Be(0);
        _page.Verify(page => page.GotoAsync(Url,
            It.Is<PageGotoOptions>(options => options.WaitUntil == WaitUntilState.NetworkIdle)), Times.Once);
    }

    [TestMethod]
    [DataRow(199)]
    [DataRow(300)]
    [DataRow(404)]
    [DataRow(500)]
    public async Task GotoAsync_UnsuccessfulStatus_ReportsStatusAndCapturesScreenshot(int status)
    {
        var response = new Mock<IResponse>();
        response.SetupGet(value => value.Status).Returns(status);
        response.SetupGet(value => value.Url).Returns(Url);
        _page.Setup(page => page.GotoAsync(Url, It.IsAny<PageGotoOptions>())).ReturnsAsync(response.Object);

        var exception = await Assert.ThrowsExactlyAsync<TestException>(() => _pageBase.GotoAsync(Url));

        exception.Message.Should().Contain(Url).And.Contain($"Expected 2xx status but got {status}");
        _page.Verify(page => page.ScreenshotAsync(It.IsAny<PageScreenshotOptions>()), Times.Once);
    }

    [TestMethod]
    public async Task GotoAsync_Failure_RedactsSensitiveQueryParametersInMessageAndLogs()
    {
        const string url = Url + "?password=password-value&client_secret=client-secret-value&pw=pw-value";
        _page.SetupGet(page => page.Url).Returns(url);
        _page.Setup(page => page.GotoAsync(url, It.IsAny<PageGotoOptions>()))
            .ThrowsAsync(new TimeoutException($"Timeout navigating to {url}"));

        var exception = await Assert.ThrowsExactlyAsync<TestException>(() => _pageBase.GotoAsync(url));

        exception.Message.Should().Contain("?password=*****&client_secret=*****&pw=*****")
            .And.NotContain("password-value").And.NotContain("client-secret-value").And.NotContain("pw-value");
        foreach (var entry in _logging.LogEntries)
        {
            entry.Message.Should().NotContain("password-value").And.NotContain("client-secret-value").And.NotContain("pw-value");
        }
        _page.Verify(page => page.GotoAsync(url, It.IsAny<PageGotoOptions>()), Times.Once);
    }
}
