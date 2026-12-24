using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.VerifyTests;

[TestClass]
public class VerifyIntegersTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Integers, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Integers_AreEqual_ShouldPass()
    {
        const int expected = 1;
        const int actual = 1;
        Verify(actual).Equals(expected, "Verifies that the actual integer matches the expected value '1'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Integers, TestTrait.Fail, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Integers_AreEqual_ShouldFail()
    {
        const int expected = 1;
        const int actual = 2;
        Verify(actual).Equals(expected, "Verifies that the actual integer matches the expected value '1', but it does not.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Integers, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Integers_AreNotEqual_ShouldPass()
    {
        const int expected = 1;
        const int actual = 2;
        Verify(actual).DoesNotEqual(expected, "Verifies that the actual integer does not match the expected value '1'.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Integers, TestTrait.Fail, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Integers_AreNotEqual_ShouldFail()
    {
        const int expected = 1;
        const int actual = 1;
        Verify(actual).DoesNotEqual(expected, "Verifies that the actual integer does not match the expected value '1', but it does.");
    }
}