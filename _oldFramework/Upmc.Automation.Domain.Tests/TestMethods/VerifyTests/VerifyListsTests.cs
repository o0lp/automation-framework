using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.VerifyTests;

[TestClass]
public class VerifyListsTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Lists, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Lists_AreEqual_ShouldPass()
    {
        var expected = new List<string>
        {
            "a", "b"
        };
        var actual = new List<string>
        {
            "a", "b"
        };
        Verify(expected).Equals(actual, "Verifies that the actual list matches the expected list of strings.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Lists, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Lists_Sort_AreEqual_ShouldPass()
    {
        var expected = new List<string>
        {
            "a", "b"
        };
        var actual = new List<string>
        {
            "b", "a"
        };
        Verify(expected).Equals(actual, "Verifies that the actual list matches the expected list of strings, regardless of order.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Fail, TestTrait.Lists, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Lists_AreEqual_ShouldFail()
    {
        var expected = new List<string>
        {
            "a", "b"
        };
        var actual = new List<string>
        {
            "c", "d"
        };
        Verify(expected).Equals(actual, "Verifies that the actual list does not match the expected list of strings.");
    }
}