using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.VerifyTests;

[TestClass]
public class VerifyBoolTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Bool, TestTrait.Domain, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    [TestCategory("Custom")]
    public void Verify_Bool_ToBeTrue_ShouldPass_1()
    {
        const bool actual = true;
        Verify(actual).IsTrue("Verifies that the actual boolean value is true.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Bool, TestTrait.Domain, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Bool_ToBeTrue_ShouldPass_2()
    {
        const bool actual = true;
        Verify(actual).IsTrue("Verifies that the actual boolean value is true.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Bool, TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Bool_ToBeTrue_ShouldFail_1()
    {
        const bool actual = false;
        Verify(actual).IsTrue("Verifies that the actual boolean value is true, but it is false.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Bool, TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Bool_ToBeTrue_ShouldFail_2()
    {
        const bool actual = false;
        Verify(actual).IsTrue("Verifies that the actual boolean value is true, but it is false.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Bool, TestTrait.Domain, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Bool_ToBeFalse_ShouldPass()
    {
        const bool actual = false;
        Verify(actual).IsFalse("Verifies that the actual boolean value is false.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Bool, TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Bool_ToBeFalse_ShouldFail()
    {
        const bool actual = true;
        Verify(actual).IsFalse("Verifies that the actual boolean value is false, but it is true.");
    }
}