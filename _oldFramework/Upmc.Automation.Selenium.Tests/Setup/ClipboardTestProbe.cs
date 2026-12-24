using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.Setup;

internal static class ClipboardTestProbe
{
    public static void Attach(IJavaScriptExecutor driver, IWebElement element, string expected, string copyEvent)
    {
        RequireClipboard(driver);
        driver.ExecuteScript("""
            const input = arguments[0], expected = arguments[1], copyEvent = arguments[2];
            window.clipboardTest = { copied: false, selected: false, pasted: false, pasteMatches: false };
            input.addEventListener(copyEvent, () => {
                window.clipboardTest.copied = true;
                window.clipboardTest.selected = input.value.substring(input.selectionStart, input.selectionEnd) === expected;
            });
            input.addEventListener('paste', e => {
                window.clipboardTest.pasted = true;
                window.clipboardTest.pasteMatches = e.clipboardData?.getData('text/plain') === expected;
            });
            """, element, expected, copyEvent);
    }

    private static void RequireClipboard(IJavaScriptExecutor driver)
    {
        var expected = Guid.NewGuid().ToString();
        var activeElement = driver.ExecuteScript("return document.activeElement;");
        var probe = (IWebElement)driver.ExecuteScript("""
            const input = document.createElement('textarea');
            input.style.cssText = 'position:fixed;top:0;left:0;width:200px;height:40px;z-index:2147483647';
            input.value = arguments[0];
            document.body.appendChild(input);
            input.focus();
            input.select();
            return input;
            """, expected);
        try
        {
            probe.Click();
            var copied = (bool)driver.ExecuteScript("arguments[0].select(); return document.execCommand('copy');", probe);
            driver.ExecuteScript("arguments[0].value = ''; arguments[0].focus();", probe);
            probe.SendKeys(Keys.Control + "v" + Keys.Null);
            AssertAvailable(copied, probe.GetDomProperty("value"), expected, DomainSettings.IS_AGENT);
        } finally
        {
            driver.ExecuteScript("arguments[0].remove(); if (arguments[1]?.isConnected) arguments[1].focus();", probe, activeElement);
        }
    }

    internal static void AssertAvailable(bool copied, string actual, string expected, bool isAgent)
    {
        if (isAgent && (!copied || string.IsNullOrEmpty(actual)))
        {
            Assert.Inconclusive("The agent browser could not complete an independent clipboard availability check. " +
                "Run clipboard tests on an interactive agent with clipboard access; check browser policy and competing clipboard users. " +
                "The framework copy/cut/paste action was not tested.");
        }

        Assert.IsTrue(copied && actual == expected,
            "The independent clipboard availability check failed before testing framework actions. " +
            "Check browser clipboard access and interference from other processes.");
    }

    public static void AssertRoundTrip(IJavaScriptExecutor driver, string actual, string expected, string copyEvent)
    {
        var copied = (bool)driver.ExecuteScript("return window.clipboardTest.copied;");
        var selected = (bool)driver.ExecuteScript("return window.clipboardTest.selected;");
        var pasted = (bool)driver.ExecuteScript("return window.clipboardTest.pasted;");
        var pasteMatches = (bool)driver.ExecuteScript("return window.clipboardTest.pasteMatches;");
        Assert.IsTrue(copied && selected && pasted && pasteMatches && actual == expected,
            $"Clipboard round trip failed. {copyEvent} event: {copied}; expected text selected: {selected}; " +
            $"paste event: {pasted}; clipboard contained expected text: {pasteMatches}; pasted value matches: {actual == expected}. " +
            "Verify that the browser session has access to a clipboard and that no other process changes it during the test.");
    }
}
