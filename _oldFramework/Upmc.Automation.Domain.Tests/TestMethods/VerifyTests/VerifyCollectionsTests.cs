using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.VerifyTests;

[TestClass]
public class VerifyCollectionsTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Collections, TestTrait.Domain, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Collections_Equals_ShouldPass()
    {
        var expected = new List<List<string>>
        {
            new() { "a", "b" },
            new() { "c", "d" }
        };
        var actual = new List<List<string>>
        {
            new() { "a", "b" },
            new() { "c", "d" }
        };

        Verify(actual).Equals(expected, "Verifies that the actual collection of string lists matches the expected collection.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Collections, TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Collections_Equals_ShouldFail()
    {
        var expected = new List<List<string>>
        {
            new() { "a", "b" },
            new() { "c", "d" }
        };
        var actual = new List<List<string>>
        {
            new() { "e", "f" },
            new() { "g", "h" }
        };

        Verify(actual).Equals(expected, "Verifies that the actual collection of string lists does not match the expected collection.");
    }
}