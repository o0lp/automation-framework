using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.UtilityTests;

[TestClass]
public class ExtensionsTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void GetRandomItemFromList_ShouldReturnItemFromList()
    {
        Logging.Info("Testing that GetRandomItemFromList returns an item present in the original list.");
        var list = new List<string> { "A", "B", "C" };
        var result = list.GetRandomItemFromList();

        Verify(list.Contains(result)).IsTrue("Verifies that the item returned by GetRandomItemFromList is present in the original list.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void ToString_WithNullDateTime_ShouldReturnEmptyString()
    {
        Logging.Info("Testing that calling ToString on a null DateTime returns an empty string.");
        DateTime? date = null;
        // ReSharper disable once ExpressionIsAlwaysNull
        var result = date.ToString("yyyy-MM-dd");

        Verify(result).Equals(string.Empty, "Verifies that calling ToString on a null DateTime returns an empty string.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void ToString_WithValidDateTime_ShouldReturnFormattedString()
    {
        Logging.Info("Testing that calling ToString with a valid DateTime returns the expected formatted string.");
        var date = new DateTime(2024, 8, 26);
        var result = date.ToString("yyyy-MM-dd");

        Verify(result).Equals("2024-08-26", "Verifies that calling ToString with a valid DateTime returns the expected formatted string.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void ToDescription_WithDescriptionAttribute_ShouldReturnDescription()
    {
        Logging.Info("Testing that ToDescription returns the description attribute value for the enum.");
        var result = TestEnum.ValueWithDescription.ToDescription();

        Verify(result).Equals("Test Description", "Verifies that ToDescription returns the description attribute value for the enum.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void ToDescription_WithoutDescriptionAttribute_ShouldReturnEnumName()
    {
        Logging.Info("Testing that ToDescription returns the enum name when no description attribute exists.");
        var result = TestEnum.ValueWithoutDescription.ToDescription();

        Verify(result).Equals("ValueWithoutDescription", "Verifies that ToDescription returns the enum name when no description attribute exists.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void DateTimeToString_EmptyFormat_ReturnsShortDateAndLongTime()
    {
        Logging.Info("Testing that calling ToString with an empty format returns the short date and long time string.");
        var actualDateTimeString = DateTime.Now.ToString("");
        var expectedDateTimeString = $"{DateTime.Now:d} {DateTime.Now:T}";

        Verify(actualDateTimeString).Equals(expectedDateTimeString, "Verifies that calling ToString with an empty format returns the short date and long time string.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void BrowserTypeEnum_ToDescription_ReturnsChromeString()
    {
        Logging.Info("Testing that ToDescription returns 'Chrome' for the BrowserType.Chrome enum value.");
        var actual = BrowserType.Chrome.ToDescription();

        Verify(actual).Equals("Chrome", "Verifies that ToDescription returns 'Chrome' for the BrowserType.Chrome enum value.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void GetRandomItemFromList_WithTwoItems_ReturnsNonNullOrEmptyString()
    {
        Logging.Info("Testing that GetRandomItemFromList returns a non-null and non-empty string from the list.");
        var actual = new List<string>
        {
            "a", "b"
        }.GetRandomItemFromList();

        Verify(actual).IsNotNullOrEmpty("Verifies that GetRandomItemFromList returns a non-null and non-empty string from the list.");
    }

    private enum TestEnum
    {
        [System.ComponentModel.Description("Test Description")]
        ValueWithDescription,
        ValueWithoutDescription
    }

    [TestMethod, Description("Verifies that ConvertStringToDateTimeForSpecifiedTimeZone correctly converts a date string using the specified time zone.")]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void ConvertStringToDateTimeForSpecifiedTimeZone_ReturnsExpectedDateTime()
    {
        var dateValue = "2026-08-07 12:00:00";
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        var expected = new DateTime(2026, 8, 7, 8, 0, 0);
        var actual = DateTimeExtensions.ConvertStringToDateTimeForSpecifiedTimeZone(
            dateValue,
            timeZone);
        Verify(actual).Equals(expected, $"because '{dateValue}' converted to Eastern Standard Time should be '{expected}'");
    }

    [TestMethod, Description("Verifies that ConvertStringToDateTimeOffsetForSpecifiedTimeZone correctly converts a date string to the expected DateTimeOffset using the specified time zone.")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void ConvertStringToDateTimeOffsetForSpecifiedTimeZone_ReturnsExpectedDateTimeOffset()
    {
        var dateValue = "2026-08-07 12:00:00";
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        var actual = DateTimeExtensions.ConvertStringToDateTimeOffsetForSpecifiedTimeZone(dateValue, timeZone);
        var expected = new DateTimeOffset(2026, 8, 7, 8, 0, 0, TimeZoneInfo.Local.GetUtcOffset(new DateTime(2026, 8, 7, 8, 0, 0)));
        Verify(actual).Equals(expected, $"because '{dateValue}' converted to Eastern Standard Time should be '{expected}'");
    }

    [TestMethod, Description("Verifies that GetCurrentUtcDateTime returns the current UTC date and time")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void GetCurrentUtcDateTime_ReturnsCurrentUtcDateTime()
    {
        var expected = DateTimeOffset.UtcNow;
        var actual = DateTimeExtensions.GetCurrentUtcDateTime();
        Verify(actual.Date).Equals(expected.Date, "because the returned date should match the current UTC date");
        Verify(actual.Hour).Equals(expected.Hour, "because the returned hour should match the current UTC hour");
        Verify(actual.Minute).Equals(expected.Minute, "because the returned minute should match the current UTC minute");
    }

    [TestMethod, Description("Verifies that GetCurrentEasternDateTimeAsString returns the current Eastern date and time in the expected format")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public void GetCurrentEasternDateTimeAsString_ReturnsExpectedFormattedString()
    {
        const string format = "yyyy-MM-dd HH:mm:ss";
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        var expected = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone).ToString(format);
        var actual = DateTimeExtensions.GetCurrentEasternDateTimeAsString();
        Verify(actual).Equals(expected, $"because the current Eastern date and time should be returned in '{format}' format");
    }

    [TestMethod, Description("Verifies that ConvertToDateTimeOffset converts a valid date string to the expected DateTimeOffset")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void ConvertToDateTimeOffset_ValidDateString_ReturnsExpectedDateTimeOffset()
    {
        const string dateValue = "2026-08-07 12:00:00 +00:00";
        var expected = DateTimeOffset.Parse(dateValue, CultureInfo.InvariantCulture);
        var actual = dateValue.ConvertToDateTimeOffset();
        Verify(actual).Equals(expected, $"because '{dateValue}' should convert to the expected DateTimeOffset");
    }
}