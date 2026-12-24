#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class DateTimeExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get the number of days in a month")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void AllDatesInMonth()
    {
        var dtYear = DateTime.Now.Year;
        var actual = DateTimeOffset.Parse($"2-01-{dtYear}").AllDatesInMonth().Count;
        var expected = DateTime.IsLeapYear(dtYear) ? 29 : 28;

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can get the number of days in the specified month and year")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void AllDatesInSpecifiedMonthAndYear()
    {
        const int month = 2;
        var year = DateTime.Now.Year;
        var actual = DateTimeExtensions.AllDatesInMonth(year, month).Count;
        var expected = DateTime.IsLeapYear(year) ? 29 : 28;

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can convert a specified string value to a DateTime value.")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void ConvertToDateTime()
    {
        var dt = DateTime.Now;
        var values = new KeyValuePair<string, bool>[]
        {
            new ("not a date", false),
            new ($"{dt.Month}/{dt.Day}/{dt.Year}", true),
            new ("Tue Apr 28, 2009", true),
            new ("Wed Apr 28, 2009", false),
            new ("17:32:47.003", true),
            new ("06 July 2008 7:32:47 AM", true),
            new ("Sat, 10 May 2008 14:32:17 GMT", true),
            new ("2009-05-01T07:54:59.9843750-04:00", true)
        };

        foreach (var (value, expected) in values)
        {
            if (expected)
            {
                FluentActions.Invoking(() => Sa.ShouldBeOfType(value.ConvertToDateTime(), typeof(DateTime), null, expected))
                    .Should()
                    .NotThrow<FormatException>($"The input '{value}' was expected to be converted to a DateTime.");
                continue;
            }

            Sa.ShouldNotThrowException<FormatException>(() => Sa.ShouldBeOfType(value.ConvertToDateTime(), typeof(DateTime), null, expected), $"The input '{value}' was not expected to be converted to a DateTime.");
        }
    }

    [TestMethod, Description("Can convert a DateTime value to a formatted string value.")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void ConvertToFormattedDate()
    {
        var dateTimeOffset = DateTimeOffset.Now;
        var actual = dateTimeOffset.ConvertToFormattedDate();
        var expected = dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

        Sa.ShouldBe(actual, expected, $" because the actual \"{actual}\" DateTime was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can convert the first letter of each word in a string to uppercase")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void DateTimeAndDayAsLongString()
    {
        const string expected = "dddd MMMMMM dd, yyyy HH:mm";
        var year = DateTimeOffset.Now.Year;
        var value = Randomization.GetRandomInt(1900, year).GetRandomDate().DateTimeAndDayAsLongString();
        var actual = DateTime.TryParseExact(value, expected, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

        Sa.ShouldBeTrue(actual, $"because converted DateTime \"{value}\" was expected to be in \"{expected}\" format");
    }

    [TestMethod, Description("Can convert a DateTime value to a formatted string value.\"")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void DateTimeAsContiguousString()
    {
        const string expected = "yyyyMMddHHmmssfff";
        var year = DateTime.Now.Year;
        var value = Randomization.GetRandomInt(1900, year).GetRandomDate().DateTimeAsContiguousString(true);
        var actual = DateTime.TryParseExact(value, expected, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

        Sa.ShouldBeTrue(actual, $"because converted DateTime \"{value}\" was expected to be in \"{expected}\" format");
    }

    [TestMethod, Description("Can convert the first letter of each word in a string to uppercase")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void FirstDayOfTheWeek()
    {
        const DayOfWeek expected = DayOfWeek.Monday;
        var year = DateTime.Now.Year;
        var dt = Randomization.GetRandomInt(1900, year).GetRandomDate();
        var actual = dt.FirstDayOfTheWeek();

        Sa.ShouldBe(actual.DayOfWeek, expected, $"because \"{actual:dddd MMMM dd, yyyy}\" was expected to be a \"{expected}\"");
    }

    [TestMethod, Description("Can calculate a future date, converting the result to the specified format")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void FutureDateAsString()
    {
        const string format = "yyyy-MM-dd";
        var dt = DateTimeOffset.Now;
        var expected = dt.DayOfWeek;
        var value = dt.FutureDateAsString();
        var actual = DateTimeOffset.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d);

        Sa.ShouldBeTrue(actual, $"because future DateTime \"{value}\" was expected to be in \"{format}\" format");
        d.DayOfWeek.Should().Be(expected, $"because the future DateTime \"{value}\" was expected to be on a \"{expected}\"");
    }

    [TestMethod, Description("Can get a list of the abbreviated names of the days in a week")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetAbbreviatedDayNames()
    {
        var actual = DateTimeExtensions.GetAbbreviatedDayNames();
        var expected = new List<string>
        {
            "Mon",
            "Tue",
            "Wed",
            "Thu",
            "Fri",
            "Sat",
            "Sun"
        }.PickRandom();

        Sa.ShouldBe(actual.Count, 7);
        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can get a list of the abbreviated names of the months in a year")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetAbbreviatedMonthNames()
    {
        var actual = DateTimeExtensions.GetAbbreviatedMonthNames();
        var expected = new List<string>
        {
            "Jan",
            "Feb",
            "Mar",
            "Apr",
            "May",
            "Jun",
            "Jul",
            "Aug",
            "Sep",
            "Oct",
            "Nov",
            "Dec"
        }.PickRandom();

        Sa.ShouldBe(actual.Count, 12);
        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can get the date from the day of the week")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetDateFromDayOfTheWeek()
    {
        DateTimeOffset? actual = null;
        var day = new List<string>
        {
            "Mon",
            "Tue",
            "Wed",
            "Thu",
            "Fri",
            "Sat",
            "Sun"
        }.PickRandom();

        Sa.ShouldNotThrowException(() => actual = DateTimeExtensions.GetDateFromDayOfTheWeek(day));
        Sa.ShouldBeOfType(actual!, typeof(DateTimeOffset), $"because the actual value \"{actual}\" was expected to be of type {nameof(DateTime)}");
    }

    [TestMethod, Description("Can get a DateTime value by offset")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetDateTimeByOffset()
    {
        const int offset = -7;
        const DateTimeOffsetTypes offsetType = DateTimeOffsetTypes.Days;
        const string format = "M-dd-yyyy";
        var actual = offsetType.GetDateTimeByOffset(offset);
        var expected = DateTimeOffset.Now.AddDays(offset);
        var strActual = actual.ConvertToFormattedDate(format);
        var strExpected = expected.ConvertToFormattedDate(format);

        Sa.ShouldBeOfType(actual, typeof(DateTimeOffset), $"because the value \"{strActual}\" was expected to be of type {nameof(DateTime)}");
        Sa.ShouldBe(actual.Date, expected.Date, $"because the actual date \"{strActual}\" was expected to be \"{strExpected}\"");
    }

    [TestMethod, Description("Can get a future DateTime as a formatted string")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetFutureDateAsFormattedString()
    {
        var actual = string.Empty;
        var dateTimeOffset = DateTimeOffset.Now;

        Sa.ShouldNotThrowException(TestActions, $"because generating a future DateTime as a formatted string \"{actual}\" was not expected to cause an exception");
        Sa.ShouldBeOfType(actual, typeof(string));
        return;
        void TestActions() => actual = dateTimeOffset.GetFutureDateAsFormattedString();
    }

    [TestMethod, Description("Can get a future date as a long string")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetFutureDateAsLongString()
    {
        var dt = DateTimeOffset.Now;
        var daysToAdd = Randomization.GetRandomIntWithinRange(30, 45);
        var sFutureDateTime = string.Empty;

        Sa.ShouldNotThrowException(() => sFutureDateTime = dt.GetFutureDateAsLongString(daysToAdd), $"because generating a future date as long string \"{sFutureDateTime}\" was not expected to cause an exception");
        Sa.ShouldBeOfType(sFutureDateTime, typeof(string));

        var dtFutureDate = DateTime.Parse(sFutureDateTime, CultureInfo.InvariantCulture);
        var totalDays = (dtFutureDate - dt).TotalDays;
        var actual = Math.Round(totalDays);
        var testStep = $"because the future date {sFutureDateTime} is {actual} days in the future and was expected to be {daysToAdd} days in the future";

        Sa.ShouldBe(actual, daysToAdd, testStep);
    }

    [TestMethod, Description("Can get a future date as a long string")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetFutureDateAsLongStringFromString()
    {
        const string format = "yyyy-MM-dd HH:mm";
        var dt = DateTimeOffset.Now;
        var sDateTimeNow = dt.ConvertToFormattedDate(format);
        var daysToAdd = Randomization.GetRandomIntWithinRange(30, 45);
        var sFutureDateTime = string.Empty;

        Sa.ShouldNotThrowException(TestActions, $"because generating a future date as long string \"{sFutureDateTime}\" was not expected to cause an exception");
        Sa.ShouldBeOfType(sFutureDateTime, typeof(string));

        var dtFutureDate = DateTimeOffset.Parse(sFutureDateTime, CultureInfo.InvariantCulture);
        var totalDays = (dtFutureDate - dt).TotalDays;
        var actual = Math.Round(totalDays);
        var testStep = $"because the future date {sFutureDateTime} is {actual} days in the future and was expected to be {daysToAdd} days in the future";

        Sa.ShouldBe(actual, daysToAdd, testStep);
        return;
        void TestActions() => sFutureDateTime = DateTimeExtensions.GetFutureDateAsLongString(sDateTimeNow, daysToAdd, format);
    }

    [TestMethod, Description("Can get a past DateTime value by offset")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetPastDateByOffset()
    {
        DateTimeOffset? actual = null;
        const DateTimeOffsetTypes offsetType = DateTimeOffsetTypes.Days;
        var offset = Randomization.GetRandomInt(1, 6);
        var expected = DateTimeOffset.Now.AddDays(-offset).Date;

        Sa.ShouldNotThrowException(() => actual = offsetType.GetPastDateByOffset(offset));
        Sa.ShouldBeOfType(actual!, typeof(DateTimeOffset), $"because the actual value \"{actual}\" was expected to be of type {nameof(DateTime)}");
        Sa.ShouldBe(actual!, expected, $"because the actual value \"{actual}\" DateTime was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can get a past DateTime value by offset formated as string")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetPastDateByOffsetAsFormattedString()
    {
        const DateTimeOffsetTypes offsetType = DateTimeOffsetTypes.Days;
        string? actual = null;
        var offset = Randomization.GetRandomInt(1, 6);
        var expected = DateTime.Now.AddDays(-offset).Date.ToString("ddd MMMM dd, yyyy h:mm tt", CultureInfo.InvariantCulture);

        Sa.ShouldNotThrowException(() => actual = offsetType.GetPastDateByOffsetAsFormattedString(offset));
        Sa.ShouldBeOfType(actual!, typeof(string), $"because the actual value \"{actual}\" was expected to be of type string");
        Sa.ShouldBeEquivalentTo(actual!, expected, $"because the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can get a random DateTime value")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetRandomDate()
    {
        var expected = DateTime.Now.Year;
        var actual = expected.GetRandomDate();

        Sa.ShouldBeOfType(actual, typeof(DateTimeOffset));
        Sa.ShouldBe(actual.Year, expected, $"because the actual DateTime value \"{actual}\" was expected to be for the year {expected}");
    }

    [TestMethod, Description("Can get a random time of day")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetRandomTimeOfDay()
    {
        var dateTimeOffset = DateTimeOffset.Now;
        var actual = dateTimeOffset.GetRandomTimeOfDay();
        var expected = new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 23, 59, 59, new TimeSpan(0, 0, 0));

        Sa.ShouldBeOfType(actual, typeof(DateTimeOffset));
        Sa.ShouldBe(actual.Date, expected.Date, $"because the actual date \"{actual.Date}\" was expected to be \"{expected.Date}\"");
        Sa.ShouldBeBefore(actual, expected, $"because the actual DateTime value \"{actual}\" was expected to be before \"{expected}\"");
    }

    [TestMethod, Description("Can get the short month abbreviation for the given DateTime value")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetShortMonthName()
    {
        var actual = string.Empty;
        var month = Randomization.GetRandomIntWithinRange(1, 12);
        var year = Randomization.GetRandomInt(DateTime.Now.Year, 2049);
        var dateTimeOffset = new DateTimeOffset(year, month, 1, 0, 0, 0, new TimeSpan(1, 0, 0));
        var expected = dateTimeOffset.ToString("MMM");

        Sa.ShouldNotThrowException(() => actual = dateTimeOffset.GetShortMonthName());

        var testStep = $"because the actual value \"{actual}\" was expected to be \"{expected}\"";

        Sa.ShouldBeEquivalentTo(actual, expected, testStep);
    }

    [TestMethod, Description("Can get the short month abbreviation for the given DateTime value")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void GetMonthName()
    {
        var actual = string.Empty;
        var dateTimeOffset = DateTimeOffset.Now;
        var expected = dateTimeOffset.ToString("MMMM");

        Sa.ShouldNotThrowException(() => actual = dateTimeOffset.GetMonthName());
        Sa.ShouldBe(actual, expected, $"because the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can calculate the last nth number of days and returns the result as a collection of DateTime values")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void LastNthNumberOfDays()
    {
        const string format = "dddd MMMMMM dd, yyyy HH:mm";
        const int numberOfDays = 8;
        var expected = DateTimeOffset.Now.DayOfWeek;
        var days = numberOfDays.LastNthNumberOfDays().OrderBy(d => d.Date);
        var value = days.First();
        var formattedDate = value.ConvertToFormattedDate(format);
        var actual = value.DayOfWeek;

        Sa.ShouldBe(actual, expected, $"because the DateTime \"{formattedDate}\" was expected to fall on a \"{expected}\" format");
    }

    [TestMethod, Description("Can calculate the last nth number of days and returns the result as a collection of DateTime values")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void LastNthNumberOfDaysAsUtc()
    {
        const string format = "dddd MMMMMM dd, yyyy HH:mm";
        const int numberOfDays = 8;
        var expected = DateTime.Now.DayOfWeek;
        var days = numberOfDays.LastNthNumberOfDays(true).OrderBy(d => d.Date);
        var value = days.First();
        var formattedDate = value.ConvertToFormattedDate(format);
        var actual = value.DayOfWeek;

        Sa.ShouldBe(actual, expected, $"because the DateTime \"{formattedDate}\" was expected to fall on a \"{expected}\" format");
    }

    [TestMethod, Description("Can calculate last nth number of days before specified date as a collection of DateTime values")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void LastNthNumberOfDaysBeforeStartDate()
    {
        const string format = "dddd MMMMMM dd, yyyy HH:mm";
        const int numberOfDays = 8;
        var dt = DateTimeOffset.Now;
        var expected = dt.DayOfWeek;
        var days = dt.LastNthNumberOfDaysBeforeStartDate(numberOfDays).OrderBy(d => d.Date);
        var value = days.First();
        var formattedDate = value.ConvertToFormattedDate(format);
        var actual = value.DayOfWeek;

        Sa.ShouldBe(actual, expected, $"because the DateTime \"{formattedDate}\" was expected to fall on a \"{expected}\" format");
    }

    [TestMethod, Description("Can match an integer value representing milliseconds to the closest value in the ApplicationTimeouts enum")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void MatchApplicationTimeout()
    {
        var values = new List<KeyValuePair<ApplicationTimeouts, int>>
        {
            new(ApplicationTimeouts.SuperFast, 125),
            new(ApplicationTimeouts.Fast, 450),
            new(ApplicationTimeouts.Quick, 795),
            new(ApplicationTimeouts.MediumQuick, 900),
            new(ApplicationTimeouts.SuperShort, 1175),
            new(ApplicationTimeouts.SuperShort, 1290),
            new(ApplicationTimeouts.Short, 1850),
            new(ApplicationTimeouts.Short, 1950),
            new(ApplicationTimeouts.MediumFast, 3000),
            new(ApplicationTimeouts.MediumFast, 3300),
            new(ApplicationTimeouts.MediumShort, 4200),
            new(ApplicationTimeouts.MediumShort, 4300),
            new(ApplicationTimeouts.Intermediate, 7500),
            new(ApplicationTimeouts.Implicit, 14000),
            new(ApplicationTimeouts.Implicit, 15500),
            new(ApplicationTimeouts.Medium, 22000),
            new(ApplicationTimeouts.Medium, 27000),
            new(ApplicationTimeouts.PageLoad, 28975),
            new(ApplicationTimeouts.PageLoad, 31000),
            new(ApplicationTimeouts.MediumLong, 44000),
            new(ApplicationTimeouts.MediumLong, 46000),
            new(ApplicationTimeouts.Long, 58000),
            new(ApplicationTimeouts.Long, 62000),
            new(ApplicationTimeouts.ExtraLong, 73500),
            new(ApplicationTimeouts.ExtraLong, 77000),
            new(ApplicationTimeouts.Extended, 88000),
            new(ApplicationTimeouts.ReallyExtended, 290000),
            new(ApplicationTimeouts.SuperExtended, 390000)
        };

        foreach (var (expected, milliseconds) in values)
        {
            var actual = milliseconds.MatchApplicationTimeout();
            var testStep = $"because {milliseconds} ms converted to ApplicationTimeouts.{actual} [value {(int)actual} ms] and should be ApplicationTimeouts.{expected} [value {(int)expected} ms";
            Sa.ShouldBe(actual, expected, testStep, false);
        }
    }

    [TestMethod, Description("Can calculate the next nth number of days after specified date as a collection of DateTime values")]
    [TestCategory<TestTrait>(TestTrait.DateTimeExtensions, TestTrait.Extensions, TestTrait.Framework)]
    public void NextNthNumberOfDaysAfterStartDate()
    {
        const string format = "dddd MMMMMM dd, yyyy HH:mm";
        const int numberOfDays = 8;
        var dt = DateTimeOffset.Now;
        var expected = dt.DayOfWeek;
        var days = dt.NextNthNumberOfDaysAfterStartDate(numberOfDays).OrderBy(d => d.Date);
        var value = days.First();
        var formattedDate = value.ConvertToFormattedDate(format);
        var actual = value.DayOfWeek;

        Sa.ShouldBe(actual, expected, $"because the DateTime \"{formattedDate}\" was expected to fall on a \"{expected}\" format");
    }
}