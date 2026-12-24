using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class EnumHelpersTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get an IEnumerable list of the specified type")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    [TestCategory<TestTraits>(TestTraits.CustomTraitForTesting)] // This is a custom trait for testing purposes
    public void AsEnumerable()
    {
        IEnumerable<ExpectedResults> actual = null;
        var expected = typeof(ExpectedResults);

        Sa.ShouldNotThrowException(TestActions);

        var type = actual.GetType();
        var isEnumerable = type
            .GetInterfaces()
            //.Append(type)
            .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        Sa.ShouldBeTrue(isEnumerable);
        Sa.ShouldBeOfType(actual.PickRandom(), expected);
        return;
        void TestActions() => actual = expected.AsEnumerable<ExpectedResults>();
    }

    [TestMethod, Description("Can get the Description of an enumeration")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void Description()
    {
        var value = EnumHelpers.ToListOf<ExpectedResults>().PickRandom();
        var actual = string.Empty;
        var testStep = $"because the description \"{actual}\" was expected to be of type {nameof(String)}";

        FluentActions.Invoking(() => actual = value.Description())
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual, typeof(string), testStep);
    }

    [TestMethod, Description("Can convert an enumeration to a dictionary")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void EnumToDictionary()
    {
        var expected = typeof(ExpectedResults);
        var actual = expected.EnumToDictionary<ExpectedResults>();
        var type = actual.GetType();
        var isEnumerable = type
            .GetInterfaces()
            .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        Sa.ShouldBeTrue(isEnumerable);
    }

    [TestMethod, Description("Can get an IEnumerable list of the specified type")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void EnumToList()
    {
        IEnumerable<ExpectedResults> actual = null;
        var expected = typeof(ExpectedResults);

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();

        var type = actual.GetType();
        var isEnumerable = type
            .GetInterfaces()
            //.Append<ExpectedResults>()
            .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        Sa.ShouldBeTrue(isEnumerable);
        Sa.ShouldBeOfType(actual.PickRandom(), expected);
        return;
        void TestActions() => actual = EnumHelpers.EnumToList<ExpectedResults>();
    }

    [TestMethod, Description("Can get an enum value from the description attribute")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void FromDescription()
    {
        var expected = EnumHelpers.EnumToList<TestPageCaptions>().PickRandom();
        var description = expected.Description();
        var actual = EnumHelpers.FromDescription<TestPageCaptions>(description);

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get an enum value from the description attribute")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void FromDescriptionWithDefaultValue()
    {
        var expected = EnumHelpers.EnumToList<TestPageCaptions>().PickRandom();
        var description = Randomization.GetRandomAlphaNumericString(10);
        var actual = EnumHelpers.FromDescription(description, expected);

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get an enum value from the display name attribute")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void FromDisplayName()
    {
        var expected = EnumHelpers.ToListOf<AutomationProcesses>().PickRandom();
        var description = expected.Description();
        var actual = EnumHelpers.FromDisplayName<AutomationProcesses>(description);

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a random value from an enum value from the display name attribute")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void GetRandomEnum()
    {
        var list = EnumHelpers.EnumToList<AutomationProcesses>().Select(e => e.Description());
        var actual = EnumHelpers.GetRandomEnum<AutomationProcesses>().Description();

        Sa.ShouldContainEquivalentOf(list, actual);
    }

    [TestMethod, Description("Can get a random value from an enum value from the display name attribute")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void RandomEnum()
    {
        var list = EnumHelpers.EnumToList<AutomationProcesses>().Select(e => e.Description());
        var actual = EnumHelpers.RandomEnum<AutomationProcesses>().Description();

        Sa.ShouldContainEquivalentOf(list, actual);
    }

    [TestMethod, Description("Can get a the required value from the value")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void ToEnum()
    {
        var expected = EnumHelpers.ToListOf<ExpectedResults>().PickRandom();
        var value = expected.ToString();
        var actual = EnumHelpers.ToEnum(value, (ExpectedResults)expected);

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a the required value from the value")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void ToEnumerable()
    {
        var actual = EnumHelpers.ToIEnumerable<ExpectedResults>();
        var expected = typeof(ExpectedResults);
        var type = actual.GetType();
        var isEnumerable = type
            .GetInterfaces()
            .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        Sa.ShouldBeTrue(isEnumerable);
        Sa.ShouldBeOfType(actual.PickRandom(), expected);
    }

    [TestMethod, Description("Can get a random value from an enum value from the display name attribute")]
    [TestCategory<TestTrait>(TestTrait.EnumHelpers, TestTrait.Framework, TestTrait.Helpers, TestTrait.Selenium, TestTrait.PR)]
    public void ToListOf()
    {
        var actual = EnumHelpers.ToListOf<ExpectedResults>();
        var expected = typeof(ExpectedResults);
        var type = actual.GetType();
        var isEnumerable = type
            .GetInterfaces()
            .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        Sa.ShouldBeTrue(isEnumerable);
        Sa.ShouldBeOfType(actual.PickRandom(), expected);
    }
}