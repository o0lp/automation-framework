using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class RandomNamesTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get a random list of names")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomNames, TestTrait.Selenium, TestTrait.PR)]
    public void GenerateRandomListOfNames()
    {
        var count = Randomization.GetRandomInt(75, 100);
        var nameGenerator = new RandomNames();
        var list = nameGenerator.GenerateRandomListOfNames(count);

        list.ForEach(value =>
        {
            var actual = GeneralExtensions.RegExGenerator(FirstOrLastNamePattern, FirstOrLastNameRegexOptions).IsMatch(value);
            Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name and surname");
        });
    }

    [TestMethod, Description("Can get a random first name by gender")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomNames, TestTrait.Selenium, TestTrait.PR)]
    public void GetFirstName()
    {
        var gender = EnumHelpers.RandomEnum<Name.Gender>();
        var value = NameGenerator.GetFirstName(gender);
        var actual = GeneralExtensions.RegExGenerator(FirstOrLastNamePattern, FirstOrLastNameRegexOptions).IsMatch(value);

        Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name");
    }

    [TestMethod, Description("Can get a random last (sur) name by gender")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomNames, TestTrait.Selenium, TestTrait.PR)]
    public void GetLastName()
    {
        var value = NameGenerator.GetLastName();
        var actual = GeneralExtensions.RegExGenerator(FirstOrLastNamePattern, FirstOrLastNameRegexOptions).IsMatch(value);

        Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name");
    }

    [TestMethod, Description("Can get a random full name by gender")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomNames, TestTrait.Selenium, TestTrait.PR)]
    public void GetRandomFullName()
    {
        var gender = EnumHelpers.RandomEnum<Name.Gender>();
        var value = NameGenerator.GetRandomFullName(gender, 1);
        var actual = GeneralExtensions.RegExGenerator(FirstOrLastNamePattern, FirstOrLastNameRegexOptions).IsMatch(value);

        Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name");
    }

    [TestMethod, Description("Can get a random name by gender")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomNames, TestTrait.Selenium, TestTrait.PR)]
    public void GetRandomName()
    {
        var gender = EnumHelpers.RandomEnum<Name.Gender>();
        var value = NameGenerator.GetRandomName(gender);
        var actual = GeneralExtensions.RegExGenerator(FirstOrLastNamePattern, FirstOrLastNameRegexOptions).IsMatch(value);

        Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name");
    }

    [TestMethod, Description("Can get a random list of full names")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomNames, TestTrait.Selenium, TestTrait.PR)]
    public void RandomListOfFullNames()
    {
        const string fullNamePattern = "^[^- '](?=(?![A-Z]?[A-Z]))(?=(?![a-z]+[A-Z]))(?=(?!.*[A-Z][A-Z]))(?=(?!.*[- '][- '.]))(?=(?!.*[.][-'.]))[A-Za-z- '.]{2,}$";
        var count = Randomization.GetRandomInt(5, 10);
        var fullNames = NameGenerator.RandomListOfFullNames(count, useInitials: true);

        Sa.ShouldNotBeEmpty(fullNames, "because the list of items was not expected to be empty");
        Sa.ShouldBe(fullNames.Count, count, $"because the list contains {fullNames.Count} and was expected to contain {count} items");
        fullNames
            .ForEach(value =>
            {
                var actual = GeneralExtensions.RegExGenerator(fullNamePattern, RegexOptions.CultureInvariant).IsMatch(value);

                Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name and surname", false);
            });
    }

    private const RegexOptions FirstOrLastNameRegexOptions = (RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace);
    private const string FirstOrLastNamePattern = "^(?!(?:[ '-]?\\d)+$)[A-Za-z0-9]+(?:[ '-][A-Za-z0-9]+)*$";
    private static RandomNames NameGenerator => new();
}