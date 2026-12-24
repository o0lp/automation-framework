namespace Upmc.Automation.Logins.Web.Tests.TestExtensions;

internal static class MemberSiteExtensions
{
    public static void WaitForRequiredElement(
        this By by,
        SeleniumBase seleniumBase,
        string view = null,
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
    {
        var logEvent = view.IsNullOrEmpty()
            ? $"The current view has finished loading!"
            : $"The {view} has finished loading!";

        by.WaitUntilEnabled(seleniumBase, timeout, pollingInterval);
        seleniumBase.WriteEvent(LogEventType.Information, logEvent);
    }
}