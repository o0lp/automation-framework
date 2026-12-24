#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Domain.Exceptions;
using Upmc.Automation.Domain.Logging;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.BaseTests;

[TestClass]
public class BaseTestTests : BaseTest
{
    private class TestableBaseTest : BaseTest;

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_Bool_ReturnsIAssertionsBool()
    {
        new TestableBaseTest().Verify(true).Should().BeAssignableTo<IAssertionsBool>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_String_ReturnsIAssertionsStrings()
    {
        new TestableBaseTest().Verify("abc").Should().BeAssignableTo<IAssertionsStrings>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_Int_ReturnsIAssertionsIntegers()
    {
        new TestableBaseTest().Verify(123).Should().BeAssignableTo<IAssertionsIntegers>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_ListOfListString_ReturnsIAssertionsCollections()
    {
        new TestableBaseTest().Verify([["a"]]).Should().BeAssignableTo<IAssertionsCollections>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_ListString_ReturnsIAssertionsLists()
    {
        new TestableBaseTest().Verify(["a"]).Should().BeAssignableTo<IAssertionsLists>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_Dynamic_ReturnsIAssertionsObjects()
    {
        new TestableBaseTest().Verify(new { Name = "Test" }).Should().BeAssignableTo<IAssertionsObjects>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Verify_HttpStatusCode_ReturnsIAssertionsStatusCodes()
    {
        new TestableBaseTest().Verify(HttpStatusCode.OK).Should().BeAssignableTo<IAssertionsStatusCodes>();
    }

    [TestMethod]
    [DataRow(UnitTestOutcome.Failed)]
    [DataRow(UnitTestOutcome.Error)]
    [DataRow(UnitTestOutcome.Timeout)]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Cleanup_ExistingFailure_DoesNotAddEmptyException(UnitTestOutcome outcome)
    {
        var test = new TestableBaseTest { TestContext = new DummyTestContext(outcome), Logging = new BaseLog([]) };

        test.RunTestCleanup();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Cleanup_PassedWithLoggedError_ReportsError()
    {
        var test = new TestableBaseTest { TestContext = new DummyTestContext(UnitTestOutcome.Passed), Logging = new BaseLog([]) };
        test.Logging.Error("LaunchDarkly request failed");

        var exception = Assert.ThrowsExactly<TestException>(() => test.RunTestCleanup());

        exception.Message.Should().Contain("LaunchDarkly request failed");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Cleanup_MissingContext_ReportsError()
    {
        var test = new TestableBaseTest { Logging = new BaseLog([]) };

        var exception = Assert.ThrowsExactly<TestException>(() => test.RunTestCleanup());

        exception.Message.Should().Contain("Test Context was not properly set");
    }

    private class DummyTestContext(UnitTestOutcome outcome) : TestContext
    {
        public override UnitTestOutcome CurrentTestOutcome => outcome;
        public override string TestName => "DummyTest";
        public override string FullyQualifiedTestClassName => typeof(TestableBaseTest).FullName!;
        public override IDictionary<string, object?> Properties { get; } = new Dictionary<string, object?>();
        public override void AddResultFile(string fileName) { }
        public override void Write(string? message) { }
        public override void Write(string message, params object?[] args) { }
        public override void WriteLine(string? message) { }
        public override void WriteLine(string message, params object?[] args) { }
        public override void DisplayMessage(MessageLevel messageLevel, string message) { }
    }
}