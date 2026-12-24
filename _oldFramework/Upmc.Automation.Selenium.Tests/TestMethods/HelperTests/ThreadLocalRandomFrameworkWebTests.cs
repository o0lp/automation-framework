#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class ThreadLocalRandomTests : SeleniumBaseTest
{
    [TestMethod, Description("Can use ThreadLocalRandom to initialize randomization")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.ThreadLocalRandom, TestTrait.Selenium, TestTrait.PR)]
    public void Instance()
    {
        Random? actual = null;
        Sa.ShouldNotThrowException(() => actual = ThreadLocalRandom.Instance);
        Sa.ShouldBeOfType(actual!, typeof(Random));
    }
}