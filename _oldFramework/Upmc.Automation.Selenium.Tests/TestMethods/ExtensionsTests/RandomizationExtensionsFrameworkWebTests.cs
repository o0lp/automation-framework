using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Bogus.DataSets.Name;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class RandomizationExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can generate a random string of ASCII characters")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomAsciiCharacterString()
    {
        var expected = Randomization.GetRandomInt(15, 25);
        var value = string.Empty;

        Sa.ShouldNotThrowException(TestActions, $"because generating a random ascii character string \"{value}\" was not expected to to cause an exception");

        var actual = value.Length;
        var testStep = $"because the length of the random ascii character string \"{value}\" was expected to be {expected}";

        Sa.ShouldBe(actual, expected, testStep);
        return;
        void TestActions() => value = Randomization.GenerateRandomAsciiCharacterString(expected);
    }

    [TestMethod, Description("Can generate a random string of ASCII control characters")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomAsciiControlCharacterString()
    {
        var expected = Randomization.GetRandomInt(10, 32);
        var value = string.Empty;

        Sa.ShouldNotThrowException(TestActions, $"because generating a random string of ascii control characters \"{value}\" was not expected to to cause an exception");

        var actual = value.Length;
        var testStep = $"because the length of the random string of ascii control characters \"{value}\" was expected to be {expected}";
        Sa.ShouldBe(actual, expected, testStep);
        return;
        void TestActions() => value = Randomization.GenerateRandomAsciiControlCharacterString(expected);
    }

    [TestMethod, Description("Can generate a random email address")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomEmailAddress()
    {
        const string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        const string separator = ".";
        var gender = EnumHelpers.RandomEnum<Gender>();
        var rndNames = new RandomNames();
        var domain = Randomization.RandomDomainName();
        var firstName = rndNames.GetFirstName(gender);
        var lastName = rndNames.GetLastName();
        var emailAddress = string.Empty;

        Sa.ShouldNotThrowException(TestActions, "because generating a random email address was not expected to to cause an exception");

        var actual = GeneralExtensions.RegExGenerator(pattern, RegexOptions.IgnoreCase).IsMatch(emailAddress);
        var testStep = $"because the email \"{emailAddress.ToLower()}\" was expected to be a valid address";

        Sa.ShouldBeTrue(actual, testStep);
        return;
        void TestActions() => emailAddress = Randomization.GenerateRandomEmailAddress(gender, firstName, lastName, separator, domain);
    }

    [TestMethod, Description("Can generate a random email address of the specified length")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomEmailAddressOfLength()
    {
        const string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        var domain = Randomization.RandomDomainName();
        var expected = Randomization.GetRandomInt(10, 15);
        var emailAddress = string.Empty;

        Sa.ShouldNotThrowException(() => emailAddress = Randomization.GenerateRandomEmailAddressOfLength(expected, domain), "because generating a random email address was not expected to to cause an exception");

        var actual = Regex.IsMatch(emailAddress, pattern, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(SuperFastTimeout.TimeoutToInt()));
        var testStep = $"because the email \"{emailAddress.ToLower()}\" was expected to be a valid address";

        Sa.ShouldBeTrue(actual, testStep);
        Sa.ShouldBe(emailAddress.Split("@").First().Length, expected, testStep);
    }

    [TestMethod, Description("Can generate a random first name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomFirstName()
    {
        var value = string.Empty;

        Sa.ShouldNotThrowException(() => value = Randomization.GenerateRandomFirstName(), "because generating a random first name was not expected to to cause an exception");
        Sa.ShouldNotBeNullOrEmpty(value);
    }

    [TestMethod, Description("Can generate a random first name by gender")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomFirstNameByGender()
    {
        var gender = EnumHelpers.RandomEnum<Gender>();
        var value = string.Empty;

        Sa.ShouldNotThrowException(() => value = Randomization.GenerateRandomFirstName(gender), $"because generating a random {gender} first name was not expected to to cause an exception");
        Sa.ShouldNotBeNullOrEmpty(value);
    }

    [TestMethod, Description("Can generate a random last name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomLastName()
    {
        var actual = string.Empty;

        Sa.ShouldNotThrowException(() => actual = Randomization.GenerateRandomLastName(), $"because generating a random last name {actual} was not expected to to cause an exception");
        Sa.ShouldNotBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can generate a random non-ASCII character string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomNonAsciiCharacterString()
    {
        var expected = Randomization.GetRandomInt(15, 25);
        var value = string.Empty;

        Sa.ShouldNotThrowException(TestActions, $"because generating a random ascii character string \"{value}\" was not expected to to cause an exception");

        var actual = value.Length;
        var testStep = $"because the length of the random non-ascii character string \"{value}\" was expected to be {expected}";

        Sa.ShouldBe(actual, expected, testStep);
        return;
        void TestActions() => value = Randomization.GenerateRandomNonAsciiCharacterString(expected);
    }

    [TestMethod, Description("Can generate a random password string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomPassword()
    {
        var actual = string.Empty;

        Sa.ShouldNotThrowException(() => actual = Randomization.GenerateRandomPassword());

        var testStep = $"because the length of the random non-ascii character string \"{actual}\" was expected to be {16}";

        Sa.ShouldNotBeNullOrEmpty(actual);
        Sa.ShouldBe(actual.Length, 16, testStep);
    }

    [TestMethod, Description("Can generate a random username")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateRandomUserName()
    {
        var actual = string.Empty;
        var gender = EnumHelpers.RandomEnum<Gender>();

        Sa.ShouldNotThrowException(() => actual = Randomization.GenerateRandomUserName(gender, 1));
        Sa.ShouldNotBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can generate an unsafe character string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GenerateUnsafeCharacterString()
    {
        var actual = string.Empty;

        Sa.ShouldNotThrowException(() => actual = Randomization.GenerateUnsafeCharacterString());
        Sa.ShouldNotBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can initialize a new instance of the Random class")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandom()
    {
        Random actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandom());
        Sa.ShouldBeOfType(actual, typeof(Random));
    }

    [TestMethod, Description("Can get a random alphanumeric string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandomAlphaNumericString()
    {
        var actual = string.Empty;
        var length = Randomization.GetRandomInt(10, 25);

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandomAlphaNumericString(length));
        Sa.ShouldNotBeNullOrEmpty(actual);
        Sa.ShouldBeOfType(actual, typeof(string));
    }

    [TestMethod, Description("Can get a random bool value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandomBool()
    {
        bool? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandomBool());
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeOfType(actual!, typeof(bool));
    }

    [TestMethod, Description("Can get a random decimal value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandomDecimal()
    {
        decimal? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandomDecimal());
        Sa.ShouldNotBeNull(actual!);
    }

    [TestMethod, Description("Can get a random integer value between an upper and lower bound")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandomInt()
    {
        const int lower = 1;
        const int upper = 999;
        int? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandomInt(lower, upper));
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeGreaterThanOrEqualTo(actual.Value, lower);
        Sa.ShouldBeLessThanOrEqualTo(actual.Value, upper);
    }

    [TestMethod, Description("Can get a random integer value within the specified range")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandomIntWithinRange()
    {
        var lower = Randomization.GetRandomInt(1, 999);
        var upper = Randomization.GetRandomInt(lower + 1, 9999);
        int? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandomIntWithinRange(lower, upper));
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeGreaterThanOrEqualTo(actual.Value, lower);
        Sa.ShouldBeLessThanOrEqualTo(actual.Value, upper);
    }

    [TestMethod, Description("Can get a random string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void GetRandomString()
    {
        const int minLength = 5;
        const int maxLength = 25;
        var actual = string.Empty;

        Sa.ShouldNotThrowException(() => actual = Randomization.GetRandomString(minLength, maxLength));
        Sa.ShouldNotBeNullOrEmpty(actual);
        Sa.ShouldBeGreaterThanOrEqualTo(actual.Length, minLength);
        Sa.ShouldBeLessThanOrEqualTo(actual.Length, maxLength);
    }

    [TestMethod, Description("Can get the next random boolean value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void NextBool()
    {
        bool? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.NextBool());
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeOfType(actual, typeof(bool));
    }

    [TestMethod, Description("Can get the next random float value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void NextFloat()
    {
        float? actual = null;
        const int lower = 999;
        var upper = Randomization.GetRandomIntWithinRange(lower, 99999);
        var precision = Randomization.GetRandomInt(1, 3);

        Sa.ShouldNotThrowException(() => actual = Randomization.NextFloat(lower, upper, precision));
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeOfType(actual, typeof(float));
    }

    [TestMethod, Description("Can get the next random integer value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void NextInt32()
    {
        int? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.NextInt32());
        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeOfType(actual, typeof(int));
    }

    [TestMethod, Description("Can pick a random value from a collection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void PickRandom()
    {
        var values = RandomPhrases.GenerateLoremPhrase(5, 8).Split(" ").ToList();
        var actual = values.PickRandom();

        Sa.ShouldBeOfType(actual, typeof(string));
    }

    [TestMethod, Description("Can pick a random value from a collection excluding specified items")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void PickRandomExcluding()
    {
        var values = RandomPhrases.GenerateLoremPhrase(8, 10).Split(" ").ToList();
        var exclude = values.First();
        var actual = values.PickRandom([exclude]);

        Sa.ShouldBeOfType(actual, typeof(string));
        Sa.ShouldNotBeEquivalentTo(actual, exclude);
    }

    [TestMethod, Description("Can return a default (null) value when picking a random value from an empty list")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void PickRandomOrDefault()
    {
        var actual = new List<string>().PickRandomOrDefault();

        Sa.ShouldBeNull(actual);
        Sa.ShouldThrowException<NullReferenceException>(() => Sa.ShouldBeOfType(actual, typeof(string)));
    }

    [TestMethod, Description("Can pick a random string value from a collection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void PickRandomValue()
    {
        var actual = string.Empty;
        var values = RandomPhrases.GenerateLoremPhrase(8, 10).Split(" ").ToList();

        Sa.ShouldNotThrowException(() => actual = values.PickRandomValue());
        Sa.ShouldBeOfType(actual, typeof(string));
        Sa.ShouldContainEquivalentOf(values, actual);
    }

    [TestMethod, Description("Can pick a specified number of items from a collection of string values")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void PickRandomValues()
    {
        var actual = new List<string>();
        var values = RandomPhrases.GenerateLoremPhrase(8, 10).Split(" ").ToList();
        var takeThisMany = Randomization.GetRandomInt(2, 4);

        Sa.ShouldNotThrowException(() => actual = values.PickRandomValues(takeThisMany));
        Sa.ShouldBeTrue(actual.Count.Equals(takeThisMany));
        Sa.ShouldContain(values, actual);
    }

    [TestMethod, Description("Can generate a random double-precision, floating-point number between a minimum and maximum value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void RandomDecimalBetween()
    {
        double? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.RandomDoubleBetween());

        var testStep = $"because the actual value {actual} was expected to be of type double";

        Sa.ShouldBeOfType(actual!, typeof(double), testStep);
    }

    [TestMethod, Description("Can pick a random domain name from the ")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void RandomDomainName()
    {
        Sa.ShouldNotThrowException(TestActions);
        return;
        static void TestActions()
        {
            var actual = Randomization.RandomDomainName();

            Sa.ShouldNotBeNullOrEmpty(actual);
            Sa.ShouldBeOfType(actual, typeof(string));
        }
    }

    [TestMethod, Description("Can generate a random double-precision, floating-point number to the specified precision")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void RandomDoubleToNthPlace()
    {
        double? actual = null;

        Sa.ShouldNotThrowException(() => actual = Randomization.RandomDoubleToNthPlace());

        var testStep = $"because the actual value {actual} was expected to be to {2} places";
        var expected = double.Parse(GeneralExtensions.RegExGenerator("[+-]?\\d*.\\d{0,2}").Match(actual.ToString()).Value);

        Sa.ShouldBeOfType(actual!, typeof(double), testStep);
        Sa.ShouldBe(actual, expected, testStep);
    }

    [TestMethod, Description("Can generate a random double-precision, floating-point number to the specified precision")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void RandomString()
    {
        var actual = string.Empty;
        var length = Randomization.GetRandomInt(5, 10);
        var toLower = Randomization.NextBool();

        Sa.ShouldNotThrowException(() => actual = Randomization.RandomString(length, toLower));

        var testStep = toLower
            ? $"because the actual value \"{actual}\" was expected to be in lower case"
            : $"because the actual value \"{actual}\" was expected to be in upper case";

        Sa.ShouldBeTrue(toLower ? actual.All(char.IsLower) : actual.All(char.IsUpper), testStep);
    }

    [TestMethod, Description("Can generate a random time of day")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void RandomTimeOfDay()
    {
        DateTime? actual = null;
        var dt = DateTimeOffset.Now;
        var expected = new DateTimeOffset(dt.Year, dt.Month, dt.Day, 23, 59, 59, new TimeSpan(0, 0, 0));

        Sa.ShouldNotThrowException(() => actual = expected.RandomTimeOfDay());
        Sa.ShouldBe(actual!.Value.Date, expected.Date, $"because the actual date \"{actual!.Value.Date}\" was expected to be \"{expected.Date}\"");
        Sa.ShouldBeBefore(actual!.Value, expected, $"because the actual date \"{actual}\" was expected to be before \"{expected}\"");
    }

    [TestMethod, Description("Can take the specified number of random items from a collection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Randomization)]
    public void TakeRandomNumberOfListItems()
    {
        var actual = new List<string>();
        var values = RandomPhrases.GenerateLoremPhrase(8, 10).Split(" ").ToList();
        var takeThisMany = Randomization.GetRandomInt(2, 4);

        Sa.ShouldNotThrowException(() => actual = [.. values.TakeRandomListItems(takeThisMany)]);
        Sa.ShouldBeTrue(actual.Count.Equals(takeThisMany));
        Sa.ShouldContain(values, actual);
    }
}