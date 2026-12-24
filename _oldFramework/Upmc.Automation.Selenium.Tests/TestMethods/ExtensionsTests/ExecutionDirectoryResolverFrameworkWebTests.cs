using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global

namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class ExecutionDirectoryResolverTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check if collection contains any non-null elements")]
    [TestCategory<TestTrait>(TestTrait.ExecutionDirectoryResolver, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetDriverExecutablePath()
    {
        Sa.ShouldNotThrowException(() => ExecutionDirectoryResolver.GetDriverExecutablePath());
    }

    [TestMethod, Description("Can check if collection contains any non-null elements")]
    [TestCategory<TestTrait>(TestTrait.ExecutionDirectoryResolver, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetExecutablePathDirectoryInfo()
    {
        var expected = TestContext.TestRunDirectory;

        Sa.ShouldNotThrowException(() => ExecutionDirectoryResolver.GetExecutablePathDirectoryInfo(expected));
    }
}