using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global

namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class ThrowIfExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can throw and exception if the argument is null")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ThrowIfExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ThrowIfArgumentIsNull()
    {
        Sa.ShouldThrowException<ArgumentNullException>(() => ThrowIf.Argument.IsNull<object>(null));
    }

    [TestMethod, Description("Can throw and exception if the argument is null or empty")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ThrowIfExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ThrowIfArgumentIsNullOrEmpty()
    {
        Sa.ShouldThrowException<ArgumentNullException>(() => ThrowIf.Argument.IsNullOrEmpty(string.Empty));
    }
}
