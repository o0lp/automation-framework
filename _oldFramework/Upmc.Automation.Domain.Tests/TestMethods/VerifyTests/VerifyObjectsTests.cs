using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.VerifyTests;

[TestClass]
public class VerifyObjectsTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Objects, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Objects_AreEqual_ShouldPass()
    {
        var expected = new DatabaseConnections
        {
            Database = "Database1",
            Server = "Server1"
        };
        var actual = new DatabaseConnections
        {
            Database = "Database1",
            Server = "Server1"
        };
        Verify(actual).Equals(expected, "Verifies that the actual DatabaseConnections object matches the expected object.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Fail, TestTrait.Objects, TestTrait.PR, TestTrait.Unit, TestTrait.Verify)]
    public void Verify_Objects_AreEqual_ShouldFail()
    {
        var expected = new DatabaseConnections
        {
            Database = "Database1",
            Server = "Server1"
        };
        var actual = new DatabaseConnections
        {
            Database = "Database2",
            Server = "Server2"
        };
        Verify(actual).Equals(expected, "Verifies that the actual DatabaseConnections object does not match the expected object.");
    }
}