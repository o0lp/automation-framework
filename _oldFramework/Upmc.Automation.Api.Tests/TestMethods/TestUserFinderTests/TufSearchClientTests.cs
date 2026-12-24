using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Tuf;

namespace Upmc.Automation.Api.Tests.TestMethods.TestUserFinderTests;

/// <summary>
/// References the Test User Finder helpers and verifies their UI-compatible request shapes.
/// </summary>
[TestClass]
[TestCategory<TestTrait>(TestTrait.TestUserFinder, TestTrait.Api, TestTrait.Unit)]
public class TufSearchClientTests : ApiBaseTest
{
    [TestMethod]
    [Description("Verifies that GetTestUsers returns the expected test users when searching by member ID using TufSearchOptions.")]
    public async Task GetTestUsersByMemberId_TufSearchOptions()
    {
        const string memberId = "00002342601";
        var testUsers = await TestUserFinder.GetTestUsers(new TufSearchOptions { MemberId = memberId });
        Verify(testUsers.Count).Equals(1, "Verify Test users from search");
        Verify(testUsers[0].MemberId).Equals(memberId, "Verify the member ID of the first test user.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByMemberId returns the expected test users when searching by member ID.")]
    public async Task GetTestUsersByMemberId()
    {
        const string memberId = "00002342601";
        var testUsers = await TestUserFinder.GetTestUsersByMemberId(memberId);
        Verify(testUsers.Count).Equals(1, "Verify Test users from search");
        Verify(testUsers[0].MemberId).Equals(memberId, "Verify the member ID of the first test user.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsers returns the expected test users when performing a free search.")]
    public async Task GetTestUsersFreeSearch()
    {
        var testUsers = await TestUserFinder.GetTestUsers();
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByFirstName returns the expected test users when searching by first name.")]
    public async Task GetTestUsersByFirstName()
    {
        var testUsers = await TestUserFinder.GetTestUsersByFirstName("EMILY");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
        Verify(testUsers[0].FirstName).Equals("EMILY", "Verify the first name of the first test user.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByLastName returns the expected test users when searching by last name.")]
    public async Task GetTestUsersByLastName()
    {
        var testUsers = await TestUserFinder.GetTestUsersByLastName("TEST");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
        Verify(testUsers[0].LastName).Contains("TEST", "Verify the last name of the first test user.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByLineOfBusiness returns the expected test users when searching by line of business.")]
    public async Task GetTestUsersByLineOfBusiness()
    {
        var testUsers = await TestUserFinder.GetTestUsersByLineOfBusiness("Behavioral Health");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
        Verify(testUsers[0].LineOfBusiness).Equals("Behavioral Health", "Verify the line of business of the first test user.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByPlanCode returns the expected test users when searching by plan code.")]
    public async Task GetTestUsersByPlanCode()
    {
        var testUsers = await TestUserFinder.GetTestUsersByPlanCode("998");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByAge returns the expected test users when searching by age.")]
    public async Task GetTestUsersByAge()
    {
        var testUsers = await TestUserFinder.GetTestUsersByAge(100);
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
        Verify(DateTimeOffset.UtcNow.Year - testUsers[0].DateOfBirth!.Value.Year)
            .Equals(100, "Verify the first test user is 100 years old.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByEligibilityStatus returns the expected test users when searching by eligibility status.")]
    public async Task GetTestUsersByEligibilityStatus()
    {
        var testUsers = await TestUserFinder.GetTestUsersByEligibilityStatus();
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
        Verify(testUsers[0].MemberStatus)
            .Equals("Termed", "Verify the first test user is termed.");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByGroupNumber returns the expected test users when searching by group number.")]
    public async Task GetTestUsersByGroupNumber()
    {
        var testUsers = await TestUserFinder.GetTestUsersByGroupNumber("MA0034");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersByCorpId returns the expected test users when searching by corp ID.")]
    public async Task GetTestUsersByCorpId()
    {
        var testUsers = await TestUserFinder.GetTestUsersByCorpId("U135");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
    }

    [TestMethod]
    [Description("Verifies that GetTestUsersBySubgroupNumber returns the expected test users when searching by subgroup number.")]
    public async Task GetTestUsersBySubgroupNumber()
    {
        var testUsers = await TestUserFinder.GetTestUsersBySubgroupNumber("100");
        Verify(testUsers.Count > 0).IsTrue("Verify Test users from search");
    }
}