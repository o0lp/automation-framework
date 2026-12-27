#if (NUNIT)
using NUnit.Framework;
#elif (MSTEST)
using Microsoft.VisualStudio.TestTools.UnitTesting;
#endif
using Softly.Extensions;
#if (XUNIT)
using Xunit;
#endif

namespace Company.Tests;

#if (MSTEST)
[TestClass]
#endif
#if (XUNIT)
public sealed class SettingsAppTests(ITestOutputHelper output) : AppTests(output)
#else
public sealed class SettingsAppTests : AppTests
#endif
{
#if (NUNIT)
    [Test]
#elif (MSTEST)
    [TestMethod]
#else
    [Fact]
#endif
    public void ShowsTheSettings()
    {
        using var driver = OpenApp();
        var settings = new SettingsScreen(driver, IsIOS);

        settings.Accessibility.Displayed.IsTrue();
        settings.Accessibility.Text.IsEqualTo("Accessibility");
    }
}
