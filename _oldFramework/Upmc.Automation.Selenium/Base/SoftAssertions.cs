#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace Upmc.Automation.Selenium.Base;

/// <summary>
/// Soft assertions based on Awesome assertions and customized for Upmc.QA.Automation framework    
/// </summary>
/// <param name="seleniumBase"></param>
/// <param name="testName"></param>
/// <param name="captureScreenShots"></param>
public class SoftAssertions(SeleniumBase seleniumBase, string testName, bool captureScreenShots = false)
{
    /// <summary>
    /// Asserts that n active modal dialog exists for the current WebDriver instance
    /// </summary>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void AlertShouldBeVisible(
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because an alert should be visible!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => seleniumBase.WebDriver.AlertIsVisible().Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that sn active modal dialog does not exist for the current WebDriver instance
    /// </summary>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void AlertShouldNotBeVisible(
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because an alert should not be visible!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => seleniumBase.WebDriver.AlertIsVisible().Should().BeFalse(msg);
    }

    /// <summary>
    /// Asserts that the sum of the error and inconclusive counts is zero, and if not
    /// zero, throws the applicable exception (AssertInconclusiveException, AssertFailedException)
    /// </summary>
    public void AssertNoErrorsOrExceptions()
    {
        switch (true)
        {
            case { } when (AssertionErrorCount + InconclusiveCount) is 0:
                return;
            case { } when InconclusiveCount is not 0:
                Assert.Inconclusive($"The test has completed but it cannot be determined whether the test passed or failed as there were {InconclusiveCount} issues leading to inconclusive results. Please review log output below for more details!");
                return;
            case { } when AssertionErrorCount is not 0:
                Assert.Fail($"The current test outcome indicates there where {AssertionErrorCount} issues that involve failed assertion(s). Please review log output below for more details!");
                return;
        }
    }

    /// <summary>
    /// Logs error and increments the AssertionErrorCount
    /// </summary>
    /// <param name="args"></param>
    /// <param name="isFatal"></param>
    public void AssertTestError(string args, bool isFatal) => LogError(args, captureScreenShots, isFatal);

    /// <summary>
    /// Logs exception and increments the AssertionErrorCount
    /// </summary>
    /// <param name="args"></param>
    /// <param name="isFatal"></param>
    public void AssertTestException(string args, bool isFatal) => LogException(args, captureScreenShots, isFatal);

    /// <summary>
    /// Logs test failure and increments the AssertionErrorCount
    /// </summary>
    /// <param name="args"></param>
    /// <param name="isFatal"></param>
    public void AssertTestFailure(string args, bool isFatal) => LogFailure(args, captureScreenShots, isFatal);

    /// <summary>
    /// Logs test warning and increments the AssertionWarningCount
    /// </summary>
    /// <param name="args"></param>
    /// <param name="isFatal"></param>
    public void AssertTestWarning(string args, bool isFatal) => LogWarning(args, captureScreenShots, isFatal);

    /// <summary>
    /// Logs test as inconclusive and increments the InconclusiveTestCount
    /// </summary>
    /// <param name="args"></param>
    /// <param name="isFatal"></param>
    public void AssertTestInconclusive(string args, bool isFatal) => LogInconclusive(args, captureScreenShots, isFatal);

    /// <summary>
    /// Decrement the value of the AssertionErrorCount property by the specified integer value
    /// </summary>
    /// <param name="decrement"></param>
    public void DecrementAssertionErrorCount(int decrement = 1)
    {
        if (AssertionErrorCount is 0)
        {
            return;
        }

        AssertionErrorCount -= decrement;
    }

    /// <summary>
    /// Decrement the value of the AssertionWarningCount property by the specified integer value
    /// </summary>
    /// <param name="decrement"></param>
    public void DecrementAssertionWarningCount(int decrement = 1)
    {
        if (AssertionWarningCount is 0)
        {
            return;
        }

        AssertionWarningCount -= decrement;
    }

    /// <summary>
    /// Decrement the value of the AssertionErrorCount property by the specified integer value
    /// </summary>
    /// <param name="decrement"></param>
    public void DecrementInconclusiveCount(int decrement = 1) => InconclusiveCount -= decrement;

    /// <summary>
    /// Asserts that the <paramref name="actual"/> double number value is exactly the same as the expected double number value
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBe(
        double actual,
        double expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be equal to the expected value \"{expected}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Be(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> HttpStatusCode is exactly the same as the <paramref name="expected"/> HttpStatusCode.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBe(
        HttpStatusCode actual,
        HttpStatusCode expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual status code {actual} should be {expected}";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Be(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> value equals <paramref name="expected"/>
    /// using its <see cref="object.Equals(object)" /> implementation.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBe(
        object actual,
        object expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the actual object should be equal to the expected object using by using the \"object.Equals(object)\" implementation!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Be(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> integral value is exactly the same as the <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBe(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\", including casing and leading and/or trailing whitespace, should be \"{expected}\".";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Be(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> value of type(T) is exactly the same as the <paramref name="expected"/> value of type(T).
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBe<T>(
        T actual,
        T expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual status code {actual} should be {expected}";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Be(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTime"/> value is after
    ///  the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeAfter(
        DateTime actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual DateTime \"{actual.ConvertToFormattedDate()}\" va;ue should be after \"{expected.ConvertToFormattedDate()}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeAfter(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTime"/> values in the collection are all after
    ///  the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeAfter(
        List<DateTime> actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection of DateTime values should all be after \"{expected.ConvertToFormattedDate()}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.All(dt => dt > expected).Should().BeTrue();
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTimeOffset"/> value is after
    ///  the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeAfter(
        DateTimeOffset actual,
        DateTimeOffset expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual DateTimeOffset \"{actual.ConvertToFormattedDate()}\" va;ue should be after \"{expected.ConvertToFormattedDate()}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeAfter(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTimeOffset"/> values in the collection are all after
    ///  the <paramref name="expected"/> <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeAfter(
        List<DateTimeOffset> actual,
        DateTimeOffset expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection of DateTime values should all be after \"{expected.ConvertToFormattedDate()}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.All(dt => dt > expected).Should().BeTrue();
    }

    /// <summary>
    /// Asserts that the object <paramref name="actual"/> is assignable to a variable of type <typeparamref name="T"/>.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeAssignableTo<T>(
        object actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        var expected = typeof(T);
        msg ??= $"because the actual object\"{expected.Name}\" should be assignable to a variable of type \"{actual.GetType().Name}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeAssignableTo<T>(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTime"/> value is before
    ///  the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeBefore(
        DateTime actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual timestamp {actual.ToString(CultureInfo.InvariantCulture)} should be before the {expected.ToString(CultureInfo.InvariantCulture)} timestamp!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeBefore(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of <see cref="DateTime"/> values are before
    ///  the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeBefore(
        List<DateTime> actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual values in the collection should be before \"{expected.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.All(dt => dt < expected).Should().BeTrue();
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTime"/> value is before
    ///  the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeBefore(
        DateTimeOffset actual,
        DateTimeOffset expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual timestamp {actual.ToString(CultureInfo.InvariantCulture)} should be before the {expected.ToString(CultureInfo.InvariantCulture)} timestamp!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeBefore(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of <see cref="DateTimeOffset"/> values are before
    ///  the <paramref name="expected"/> <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeBefore(
        List<DateTimeOffset> actual,
        DateTimeOffset expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual values in the collection should be before \"{expected.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.All(dt => dt < expected).Should().BeTrue();
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of <see cref="DateTime"/> values is between
    ///  the <paramref name="start"/> and <param name="end"></param> <see cref="DateTime"/> values.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeBetween(
        List<DateTime> actual,
        DateTime start,
        DateTime end,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection of DateTime values should all be between \"{start.ConvertToFormattedDate()}\" and \"{end.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().OnlyContain(act => act >= start && act <= end);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of <see cref="DateTimeOffset"/> values is between
    ///  the <paramref name="start"/> and <param name="end"></param> <see cref="DateTimeOffset"/> values.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeBetween(
        List<DateTimeOffset> actual,
        DateTimeOffset start,
        DateTimeOffset end,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection of DateTimeOffset values should all be between \"{start.ConvertToFormattedDate()}\" and \"{end.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().OnlyContain(act => act >= start && act <= end);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTime"/> value is within the specified interval of
    /// the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="timeout"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeCloseTo(
        DateTime actual,
        DateTime expected,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual DateTime \"{actual.ToString(CultureInfo.InvariantCulture)}\" should be close to \"{expected.ToString(CultureInfo.InvariantCulture)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeCloseTo(expected, TimeSpan.FromMilliseconds(timeout.TimeoutToInt()), msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTime"/> value is within
    /// the specified interval of the <paramref name="expected"/> <see cref="DateTime"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="timeSpan"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeCloseTo(
        DateTime actual,
        DateTime expected,
        TimeSpan timeSpan,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual DateTime \"{actual.ToString(CultureInfo.InvariantCulture)}\" should be close to \"{expected.ToString(CultureInfo.InvariantCulture)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeCloseTo(expected, timeSpan, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTimeOffset"/> value is within the specified interval of
    /// the <paramref name="expected"/> <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="timeout"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeCloseTo(
        DateTimeOffset actual,
        DateTimeOffset expected,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual DateTime \"{actual.ToString(CultureInfo.InvariantCulture)}\" should be close to \"{expected.ToString(CultureInfo.InvariantCulture)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeCloseTo(expected, TimeSpan.FromMilliseconds(timeout.TimeoutToInt()), msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> <see cref="DateTimeOffset"/> value is within
    /// the specified interval of the <paramref name="expected"/> <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="timeSpan"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeCloseTo(
        DateTimeOffset actual,
        DateTimeOffset expected,
        TimeSpan timeSpan,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual DateTime \"{actual.ToString(CultureInfo.InvariantCulture)}\" should be close to \"{expected.ToString(CultureInfo.InvariantCulture)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeCloseTo(expected, timeSpan, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> list of string  does not contain any items.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeEmpty(
        List<string> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the actual list should be empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeEmpty(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> list of T  does not contain any items.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeEmpty<T>(
        IList<T> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the actual list should be empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeEmpty(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string value is exactly the same as another
    /// string, including any leading or trailing whitespace, except for the casing.
    /// </summary>
    public void ShouldBeEquivalentTo(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual string \"{actual}\" should be equivalent to \"{expected}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeEquivalentTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> see cref="DateTime"/> value is the same as the expected date.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeEquivalentTo(
        DateTime actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual timestamp \"{actual.ToString(CultureInfo.InvariantCulture)}\" should be equivalent to \"{expected.ToString(CultureInfo.InvariantCulture)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Date.Should().BeSameDateAs(expected.Date, msg);
    }

    /// <summary>
    /// Assert that the actual collection of strings is equivalent to the expected collection of strings.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeEquivalentTo(
        List<string> actual,
        List<string> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the actual list of string should be equivalent to the expected list of string!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeEquivalentTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of type(T) is equivalent to the <paramref name="expected"/> collection of type(T).
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeEquivalentTo<T>(
        List<T> actual,
        List<T> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual status code {actual} should be {expected}";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeEquivalentTo(expected, msg);
    }

    /// <summary>
    /// Asserts that an object is equivalent to another object.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeEquivalentTo(
        object actual,
        object expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual \"{actual.GetType().Name}\" object should be equivalent to the \"{expected.GetType().Name}\" object";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeEquivalentTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the value is <see langword="false"/>
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeFalse(
        bool actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual boolean value \"{actual}\" should be false!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeFalse(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is greater than the specified <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeGreaterThan(
        decimal actual,
        decimal expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be greater than \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeGreaterThan(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is greater than the specified <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeGreaterThan(
        int actual,
        int expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be greater than \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeGreaterThan(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is greater than or equal to the specified <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeGreaterThanOrEqualTo(
        decimal actual,
        decimal expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be greater than or equal to \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeGreaterThanOrEqualTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is greater than or equal to the specified <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeGreaterThanOrEqualTo(
        int actual,
        int expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be greater than or equal to \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeGreaterThanOrEqualTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is greater than or equal to the specified <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeGreaterThanOrEqualTo(
        double actual,
        double expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value {actual} should be greater than or equal to {expected}!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeGreaterThanOrEqualTo(expected, msg);
    }

    /// <summary>
    /// Expects the <paramref name="actual"/> collection to have all elements in ascending order.
    /// Elements are compared using their <see cref="IComparable.CompareTo(object)" /> implementation.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeInAscendingOrder(
        List<string> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the list \"{string.Join(", ", actual)}\" should be in ascending order!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeInAscendingOrder(msg);
    }

    /// <summary>
    /// Expects the <paramref name="actual"/> collection to have all elements in descending order.
    /// Elements are compared using their <see cref="IComparable.CompareTo(object)" /> implementation.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeInDescendingOrder(
        List<string> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the list \"{string.Join(", ", actual)}\" should be in descending order!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeInDescendingOrder(msg);
    }

    /// <summary>
    /// Asserts that a value is within a range.
    /// </summary>
    /// <remarks>
    /// Where the range is continuous or incremental depends on the actual type of the value.
    /// </remarks>
    /// <param name="maximumValue">
    /// The maximum valid value of the range (inclusive).
    /// </param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])"/> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="actual"></param>
    /// <param name="minimumValue">
    ///     The minimum valid value of the range (inclusive).
    /// </param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeInRange(
        int actual,
        int minimumValue,
        int maximumValue,
        string? because = null,
        bool failTestOnError = true)
    {
        because ??= $"because the actual value {actual} should be in the range {minimumValue} and {maximumValue}!";
        AssertCondition(Condition, because, failTestOnError);
        return;
        void Condition() => actual.Should().BeInRange(minimumValue, maximumValue, because);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is less than the <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeLessThan(
        decimal actual,
        decimal expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be less than \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeLessThan(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is less than or equal to the <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeLessThanOrEqualTo(
        decimal actual,
        decimal expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be less than or equal to \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeLessThanOrEqualTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is less than or equal to the <paramref name="expected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeLessThanOrEqualTo(
        int actual,
        int expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be less than or equal to \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeLessThanOrEqualTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is less than zero.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeNegative(
        int actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value {actual} should be less than 0!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeNegative(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> object has not been initialized yet.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeNull(
        object actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the actual object should be null!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeNull(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string is either <see langword="null"/> or <see cref="string.Empty"/>.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeNullOrEmpty(
        string actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the actual value should be null or empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeNullOrEmpty(msg);
    }

    /// <summary>
    /// Asserts that the object is of the type <paramref name="expected"/>.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected">The type that the subject is supposed to be.</param>
    /// <param name="msg">A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.</param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeOfType(
        object actual,
        Type expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual object type \"{actual.GetType().FullName}\" should be of type \"{expected.Name}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeOfType(expected, msg);
    }

    /// <summary>
    /// Asserts that the actual DateTime is on or after the expected DateTime
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeOnOrAfter(
        DateTime actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because \"{actual.ConvertToFormattedDate()}\" should be on or after \"{expected.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeOnOrAfter(expected);
    }

    /// <summary>
    /// Asserts that the actual DateTimeOffset is on or after the expected DateTimeOffset
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeOnOrAfter(
        DateTimeOffset actual,
        DateTimeOffset expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because \"{actual.ConvertToFormattedDate()}\" should be on or after \"{expected.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeOnOrAfter(expected);
    }

    /// <summary>
    /// Asserts that the actual DateTime is on or before the expected DateTime
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeOnOrBefore(
        DateTime actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because \"{actual.ConvertToFormattedDate()}\" should be on or before \"{expected.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeOnOrBefore(expected);
    }

    /// <summary>
    /// Asserts that the actual DateTimeOffset is on or before the expected DateTimeOffset
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeOnOrBefore(
        DateTimeOffset actual,
        DateTimeOffset expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because \"{actual.ConvertToFormattedDate()}\" should be on or before \"{expected.ConvertToFormattedDate()}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeOnOrBefore(expected);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> numeric value is greater than zero.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBePositive(
        int actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" should be greater than zero!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BePositive(msg);
    }

    /// <summary>
    /// Assert that the actual DateTime is the same as the expected DateTime
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeSameDateAs(
        DateTime actual,
        DateTime expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual timestamp \"{actual.ToString(CultureInfo.InvariantCulture)}\" should be the same as \"{expected.ToString(CultureInfo.InvariantCulture)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Date.Should().BeSameDateAs(expected.Date, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> value is <see langword="true"/>.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeTrue(
        bool actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the boolean value of \"{actual}\" should be true!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the element located <paramref name="by"/> should be visible
    /// </summary>
    /// <param name="by"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeVisible(
        By by,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the element located by \"{by.Criteria}\" should be visible!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => by.ElementIsVisible(seleniumBase).Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the specified <paramref name="element"/> is visible in the viewport
    /// </summary>
    /// <param name="element"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldBeVisibleInViewport(
        ElementBase element,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the {element.TagName} element should be visible in the viewport!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => element.ElementIsVisibleInViewport().Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the actual collection contains all elements of the expected collection.
    /// Elements are compared using their <see cref="object.Equals(object)" /> implementation.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContain<T>(
        List<T> actual,
        List<T> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the collection of \"{typeof(T).Name}\" should contain the specified/expected item!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Contain(expected, msg);
    }

    /// <summary>
    /// Asserts that the actual collection contains the specified element.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContain<T>(
        List<T> actual,
        T expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the collection of \"{typeof(T).Name}\" should contain the specified/expected item!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Contain(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string contains a fragment of another string
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContain(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual string \"{actual}\" should contain \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Contain(expected, msg);
    }

    /// <summary>
    /// Asserts that the actual collection contains the specified elements in any order.
    /// Elements are compared using their <see cref="object.Equals(object)" /> implementation.
    /// </summary>
    /// <param name="expectedItems"></param>
    /// <param name="actualList"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContain(
        List<string> expectedItems,
        List<string> actualList,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the collection should contain the specified elements in any order!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => expectedItems.Should().Contain(actualList, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection contains the <paramref name="expected"/> value
    /// using StringComparer.OrdinalIgnoreCase 
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="comparer"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContain(
        List<string> actual,
        string expected,
        StringComparer comparer,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the list [{string.Join(", ", actual)}] should contain \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Contains(expected, comparer).Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the specified substring value should occur within the actual value, regardless of case
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContainEquivalentOf(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual string value \"{actual}\" was expected to contain the equivalent of \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.HasValue(expected).Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the substring should occur within the actual string, using the specified comparison rules
    /// </summary>
    /// <param name="actual">string</param>
    /// <param name="expected">string</param>
    /// <param name="comparison">StringComparison (optional)</param>
    /// <param name="msg">string (optional)</param>
    /// <param name="failTestOnError">bool (optional)</param>
    public void ShouldContainEquivalentOf(
        string actual,
        string expected,
        StringComparison comparison,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\" was expected to contain the equivalent of \"{expected}\" using StringComparison.{comparison.GetType().Name}!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Contains(expected, comparison).Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the specified value should exist within the actual list, regardless of case
    /// </summary>
    /// <param name="actual">string</param>
    /// <param name="expected">string</param>
    /// <param name="msg">string (optional)</param>
    /// <param name="failTestOnError">bool (optional)</param>
    public void ShouldContainEquivalentOf(
        IEnumerable<string> actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        var list = actual.ToList();
        msg ??= $"because the actual list [{string.Join(", ", list)}] was expected to contain the equivalent of \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => list.Any(item => item.HasValue(expected)).Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the specified value should occur within the actual list, using
    /// either by binary search based on index or a case-insensitive comparison
    /// </summary>
    /// <param name="actualList"></param>
    /// <param name="expected"></param>
    /// <param name="searchByIndex"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContainEquivalentOf(
        List<string> actualList,
        string expected,
        bool searchByIndex,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual list [{string.Join(", ", actualList)}] was expected to contain the equivalent of \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;

        void Condition()
        {
            if (searchByIndex)
            {
                actualList.IndexOf(expected).Should().BeGreaterThanOrEqualTo(0, msg);
                return;
            }

            actualList.Any(item => item.HasValue(expected)).Should().BeTrue(msg);
        }
    }

    /// <summary>
    /// Asserts that the specified value should occur within the actual list with a specific index
    /// </summary>
    /// <param name="actualList"></param>
    /// <param name="expectedItem"></param>
    /// <param name="index"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContainEquivalentOfByIndex(
        List<string> actualList,
        string expectedItem,
        int index,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual list [{string.Join(", ", actualList)}] was expected to contain \"{expectedItem}\" at index {index}!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actualList.IndexOf(expectedItem).Should().Be(index, msg);
    }

    /// <summary>
    /// Asserts that the specified value should occur within the actual list, using the comparison type
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="comparer"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContainEquivalentOfUsingStringComparer(
        IEnumerable<string> actual,
        string expected,
        StringComparer? comparer = null,
        string? msg = null,
        bool failTestOnError = true)
    {
        comparer ??= StringComparer.OrdinalIgnoreCase;
        var list = actual.ToList();
        msg ??= $"because the actual list [{string.Join(", ", list)}] should contain the equivalent of \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => list.Contains(expected, comparer).Should().BeTrue(msg);
    }

    /// <summary>
    /// Asserts that the collection contains at least one string that matches the <paramref name="pattern"/>
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="pattern"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContainMatchWithWildCards(
        string[] actual,
        string pattern,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection should contain at least one string that matches the pattern \"{pattern}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().ContainMatch(pattern, msg);
    }

    /// <summary>
    /// Asserts that the collection contains at least one string that matches the wildcard pattern.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="pattern"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldContainMatchWithWildCards(
        List<string> actual,
        string pattern,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection should contain at least one string that matches the pattern \"{pattern}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().ContainMatch(pattern, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> dictionary contains all the same key-value pairs as
    /// the <paramref name="expected"/> dictionary
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldEqual(
        Dictionary<object, object> actual,
        Dictionary<object, object> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the dictionaries should be equal";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Equal(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string matches the expected pattern
    /// ex: emailAddress.Should().Match("*@*.com");
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldMatch(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual string \"{actual}\" should match \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().Match(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string matches a regular expression
    /// ex: someString.Should().MatchRegex("h.*\\sworld.$");
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="pattern"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldMatchSpecifiedPattern(
        string actual,
        string pattern,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the character string \"{actual}\" should match the specified pattern \"{pattern}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().MatchRegex(pattern, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> integral value is not the same as the <paramref name="unexpected"/> value.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="unexpected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBe(
        int actual,
        int unexpected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value {actual} should not be {unexpected}!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBe(unexpected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection contains 1 or more items
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEmpty<T>(
        List<T> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the list was not expected to be empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeEmpty(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection contains 1 or more items
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEmpty(
        List<int> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the list was not expected to be empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeEmpty(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> IList of string contains at least 1 item.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEmpty(
        IList<string> actual,
        string? msg = null,
        bool failTestOnError = true) => ShouldNotBeEmpty(actual.ToList(), msg, failTestOnError);

    /// <summary>
    /// Asserts that the <paramref name="actual"/> list of string contains at least 1 item.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEmpty(
        List<string> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the list was not expected to be empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeEmpty(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> list of T contains at least 1 item.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEmpty<T>(
        IList<T> actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the list was not expected to be empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeEmpty(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of string is not the same as the <paramref name="expected"/> collection of string.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeSameAs(
        List<string> actual,
        List<string> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection \"{string.Join(", ", actual)}\" should not be equivalent to \"{string.Join(", ", expected)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeSameAs(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> object is not equivalent to the <paramref name="expected"/> object.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEquivalentTo(
        object actual,
        object expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because {actual} was not expected to be equivalent to {expected}";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeEquivalentTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string is not exactly the same as the <paramref name="expected"/> string, including any
    /// leading or trailing whitespace, regardless of casing.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeEquivalentTo(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because {actual} was not expected to be equivalent to {expected}";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeEquivalentTo(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> object has been initialized.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeNull(
        object actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the \"{nameof(actual)}\" object was not expected to be null!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeNull(msg);
    }

    /// <summary>
    /// Asserts that teh <paramref name="actual"/> string is neither <see langword="null"/> nor <see cref="string.Empty"/>
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotBeNullOrEmpty(
        string actual,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= actual.IsNullOrEmpty()
            ? " because the string value passed in was not expected to be null or empty!"
            : $"because the actual value \"{actual}\" was not expected to be null or empty!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotBeNullOrEmpty(msg);
    }

    /// <summary>
    /// Asserts that the current collection does not contain the supplied <paramref name="unexpected" /> item.
    /// Asserts that tje <paramref name="actual"/> collection of string does not contain a string equivalent to another string
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="unexpected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContain<T>(
        List<T> actual,
        T unexpected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the current collection should not not contain the supplied \"unexpected\" parameter!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotContain(unexpected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actualList"/> collection of string does not contain a string equivalent to another string
    /// </summary>
    /// <param name="actualList"></param>
    /// <param name="excludedItem"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContain(
        List<string> actualList,
        string excludedItem,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual list [{string.Join(", ", actualList)}] was not expected to contain \"{excludedItem}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actualList.Should().NotContainEquivalentOf(excludedItem, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection does not contain the excluded items
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="excluded"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContain(
        List<string> actual,
        List<string> excluded,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= new StringBuilder()
            .AppendLine($"because the actual list [{string.Join(", ", actual)}] was not expected to contain ")
            .AppendLine($"any items from the excluded list [{string.Join(", ", excluded)}]!")
            .ToString();
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotContain(excluded, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection of type(T) does not contain the excluded items of type(T)
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="excluded"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContain<T>(
        List<T> actual,
        List<T> excluded,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection of type \"{typeof(T)}\" should not contain the excluded items of type \"{typeof(T)}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotContain(excluded, msg);
    }

    /// <summary>
    /// Asserts that <paramref name="list"/> IEnumerable collection of string does not contain any equivalent of the expected string
    /// </summary>
    /// <param name="list"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContainEquivalentOf(
        IEnumerable<string> list,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        var actual = list.ToList();

        msg ??= $"because the actual list [{string.Join(", ", actual)}] was not expected to contain \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;

        void Condition() => actual.Should().NotContainEquivalentOf(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> list of string does not contain any equivalent of the expected string
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContainEquivalentOf(
        List<string> actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual list [{string.Join(", ", actual)}] was not expected to contain \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;

        void Condition() => actual.Should().NotContainEquivalentOf(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> string, regardless of case,  does not contain the expected value
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotContainEquivalentOf(
        string actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual value \"{actual}\"should not contain the equivalent of \"{expected}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;

        void Condition() => actual.HasValue(expected).Should().BeFalse(msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> dictionary does not contain all the same
    /// key-value pairs as the <paramref name="expected"/> dictionary.
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotEqual(
        Dictionary<object, object> actual,
        Dictionary<object, object> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the dictionaries were not expected to be equivalent";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotEqual(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection does not contain all the same
    /// elements in the same order as the <paramref name="expected"/> collection
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotEqual(
        List<string> actual,
        List<string> expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the actual collection \"{string.Join(", ", actual)}\" should not equal \"{string.Join(", ", expected)}\"";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().NotEqual(expected, msg);
    }

    /// <summary>
    /// Asserts that the <paramref name="actualList"/> collection does not include any null or empty items
    /// </summary>
    /// <param name="actualList"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotHaveAnyEmptyElements(
        List<string> actualList,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the List was not expected to contain empty elements!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actualList.ForEach(a => a.IsNullOrEmpty().Should().BeFalse(msg));
    }

    /// <summary>
    /// Asserts that the specified <paramref name="action"/> action does not throw an exception
    /// </summary>
    /// <param name="action"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotThrowException(
        Action action,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= "because the current delegate was not expected to throw an exception!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => FluentActions
            .Invoking(action)
            .Should()
            .NotThrow();
    }

    /// <summary>
    /// Asserts that the specified <paramref name="action"/> action does not throw specified type of exception
    /// </summary>
    /// <param name="action"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldNotThrowException<TException>(
        Action action,
        string? msg = null,
        bool failTestOnError = true) where TException : Exception
    {
        msg ??= $"because the specified action should not throw an exception of type \"{nameof(TException)}\"!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => FluentActions
            .Invoking(action)
            .Should()
            .NotThrow<TException>();
    }

    /// <summary>
    /// Asserts that the <paramref name="actual"/> collection only contains items that match an expected predicate
    /// </summary>
    /// <param name="actual"></param>
    /// <param name="expected"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldOnlyContain(
        List<string> actual,
        string expected,
        string? msg = null,
        bool failTestOnError = true)
    {
        msg ??= $"because the List was expected to contain only \"{expected}\" values!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => actual.Should().OnlyContain(act => act == expected, msg);
    }

    /// <summary>
    /// Asserts that the test <paramref name="action"/> action throws the specified exception
    /// </summary>
    /// <param name="action"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void ShouldThrowException<TException>(
        Action action,
        string? msg = null,
        bool failTestOnError = true) where TException : Exception
    {
        msg ??= $"because the \"{nameof(action)}\" delegate was expected to throw a {nameof(TException)}!";
        AssertCondition(Condition, msg, failTestOnError);
        return;
        void Condition() => FluentActions
            .Invoking(action)
            .Should()
            .Throw<TException>();
    }

    /// <summary>
    /// Catch all method for asserting less common or custom conditions
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="msg"></param>
    /// <param name="failTestOnError"></param>
    public void TestAssertion(Action condition, string msg, bool failTestOnError) => AssertCondition(condition, msg, failTestOnError);

    internal int AssertionErrorCount { get; set; }
    internal int AssertionWarningCount { get; set; }
    internal int InconclusiveCount { get; set; }

    internal void AssertCondition(Action condition, string tmpMsg, bool failOnErrorOrException)
    {
        var index = tmpMsg.IndexOf('\r', StringComparison.Ordinal);
        var message = index is -1 ? tmpMsg : tmpMsg[..index];

        try
        {
            condition();
            LogAssertion(message, captureScreenShots);
        } catch (AssertFailedException ex)
        {
            message = message.IsNullOrEmpty() ? ex.Message : $"{message}: {ex.Message}";
            LogFailure(message, captureScreenShots, failOnErrorOrException);
        } catch (AssertInconclusiveException ex)
        {
            message = message.IsNullOrEmpty() ? $"{ex.Message}" : $"{message}: {ex.Message}";
            LogInconclusive(message, captureScreenShots, failOnErrorOrException);
        } catch (Exception ex)
        {
            message = message.IsNullOrEmpty() ? $"{ex.Message}" : $"{message}: {ex.Message}";
            LogException(message, captureScreenShots, failOnErrorOrException);
        }
    }

    private void LogAssertion(
        string args,
        bool captureScreenShot) => seleniumBase.WriteEvent(LogEventType.Assertion, $"{testName}: {args}", captureScreenShot);

    private void LogError(
        string args,
        bool captureScreenShot,
        bool isFatal)
    {
        var errMsg = isFatal
            ? $"{testName}: Fatal Test Error #{++AssertionErrorCount} {args}"
            : $"{testName}: Failure #{++AssertionErrorCount} {args}";

        seleniumBase.WriteEvent(LogEventType.Error, errMsg, captureScreenShot, isFatal);
    }

    private void LogException(
        string args,
        bool takeScreenShot,
        bool assertFail)
    {
        var errMsg = $"{testName}: Failure #{++AssertionErrorCount} {args}";

        seleniumBase.WriteEvent(LogEventType.Exception, errMsg, takeScreenShot);
        if (assertFail)
        {
            Assert.Fail(errMsg);
        }
    }

    private void LogFailure(
        string args,
        bool captureScreenShot, bool isFatal) => seleniumBase.WriteEvent(LogEventType.AssertionFailed, $"{testName}: Failure #{++AssertionErrorCount} {args}", captureScreenShot, isFatal);

    private void LogInconclusive(string args, bool captureScreenShot, bool assertInconclusive)
    {
        var message = $"{testName}: Inconclusive #{++InconclusiveCount} {args}";
        seleniumBase.WriteEvent(LogEventType.Inconclusive, message, captureScreenShot, assertInconclusive);
    }

    private void LogWarning(
        string args,
        bool captureScreenShot,
        bool isInconclusive)
    {
        var warning = $"{testName}: Warning #{++AssertionWarningCount} {args}";
        seleniumBase.WriteEvent(LogEventType.Warning, warning, captureScreenShot, isInconclusive);
    }
}