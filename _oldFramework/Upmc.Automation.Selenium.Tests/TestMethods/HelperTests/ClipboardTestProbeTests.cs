using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class ClipboardTestProbeTests
{
    [TestMethod]
    [DataRow(true, "")]
    [DataRow(false, "")]
    public void UnavailableAgentClipboard_IsInconclusive(bool copied, string actual)
    {
        Assert.ThrowsExactly<AssertInconclusiveException>(() => ClipboardTestProbe.AssertAvailable(copied, actual, "expected", true));
    }

    [TestMethod]
    [DataRow(true, "different", true)]
    [DataRow(true, "", false)]
    [DataRow(false, "", false)]
    public void ClipboardMismatchOrLocalFailure_IsNotSkipped(bool copied, string actual, bool isAgent)
    {
        Assert.ThrowsExactly<AssertFailedException>(() => ClipboardTestProbe.AssertAvailable(copied, actual, "expected", isAgent));
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void AvailableClipboard_Proceeds(bool isAgent)
    {
        ClipboardTestProbe.AssertAvailable(true, "expected", "expected", isAgent);
    }
}
