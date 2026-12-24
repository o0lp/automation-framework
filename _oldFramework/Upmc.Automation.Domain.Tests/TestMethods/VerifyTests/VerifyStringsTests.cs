using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.VerifyTests;

[TestClass]
public class VerifyStringsTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_Equals_ShouldPass_1()
    {
        const string expected = "1";
        const string actual = "1";
        Verify(actual).Equals(expected, "Verifies that the actual string value equals the expected value '1'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_ToHaveText_ShouldPass_2()
    {
        const string expected = "2";
        const string actual = "2";
        Verify(actual).Equals(expected, "Verifies that the actual string value equals the expected value '2'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_ToHaveText_ShouldFail()
    {
        const string expected = "1";
        const string actual = "2";
        Verify(actual).Contains(expected, "Verifies that the actual string value contains the expected substring '1'.");
        Verify(actual).Equals(expected, "Verifies that the actual string value equals the expected value '1'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_ToNotHaveText_ShouldPass()
    {
        const string expected = "1";
        const string actual = "2";
        Verify(actual).DoesNotEqual(expected, "Verifies that the actual string value does not equal the expected value '1'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_ToNotHaveText_ShouldFail()
    {
        const string expected = "1";
        const string actual = "1";
        Verify(actual).DoesNotEqual(expected, "Verifies that the actual string value does not equal the expected value '1'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_ToContainText_ShouldPass()
    {
        const string expected = "FullString";
        const string actual = "llS";
        Verify(actual).Contains(expected, "Verifies that the actual string value contains the expected substring 'FullString'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Strings, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Strings_ToContainText_ShouldFail()
    {
        const string expected = "111";
        const string actual = "222";
        Verify(actual).Contains(expected, "Verifies that the actual string value contains the expected substring '111'.");
    }
}