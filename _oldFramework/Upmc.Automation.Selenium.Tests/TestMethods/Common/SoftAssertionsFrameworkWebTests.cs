using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestElements;
using System.Net;
using System.Net.Http;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.Common;

[TestClass]
public sealed class SoftAssertionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Assert condition that that causes an unhandled exception")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertConditionCausesUnHandledException()
    {
        const bool actual = true;
        var array = new List<int> { 1, 2, 5, 8 };
        var expected = array.Last();
        var index = array.Count;

        this.WriteEvent(LogEventType.TestStep, "Testing to ensure the ReportingEngine correctly reports test failures due to unhandled exceptions");
        Sa.TestAssertion(Condition, $" the last element of the array was expected to be {expected}", false);
        Sa.DecrementAssertionErrorCount();
        Sa.ShouldBeTrue(actual, $"the value \"{actual}\" was expected to be \"true\"");
        return;
        void Condition() => array[index].Should().Be(expected);
    }

    [TestMethod, Description("Assert condition that logs an exception")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertTestError()
    {
        Sa.AssertTestError("testing output when logging errors", false);
        Sa.ShouldBeTrue(true, "the value was expected to be \"true\"");
        Sa.DecrementAssertionErrorCount();
    }

    [TestMethod, Description("Assert condition that logs an exception")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertTestException()
    {
        const bool actual = true;
        const string assertion = "This should log an exception";

        Sa.AssertTestException(assertion, false);
        Sa.ShouldBeTrue(actual, $"the value \"{actual}\" was expected to be \"true\"", false);
        Sa.DecrementAssertionErrorCount();
    }

    [TestMethod, Description("Assert condition that logs a failed test")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertTestFailure()
    {
        const bool actual = true;
        const string assertion = "This test should log a test failure";

        Sa.AssertTestFailure(assertion, false);
        Sa.ShouldBeTrue(actual, $"the value \"{actual}\" was expected to be \"true\"", false);
        Sa.DecrementAssertionErrorCount();
    }

    [TestMethod, Description("Assert condition that logs an inconclusive test")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertTestInconclusive()
    {
        const bool actual = true;
        const string assertion = "This test should be log an inconclusive test";

        Sa.AssertTestInconclusive(assertion, false);
        Sa.ShouldBeTrue(actual, $"the value \"{actual}\" was expected to be \"true\"", false);
        Sa.DecrementInconclusiveCount();
    }

    [TestMethod, Description("Assert condition that logs a warning")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertTestWarning()
    {
        const bool actual = true;
        const string assertion = "This should result in a test warning";

        Sa.AssertTestWarning(assertion, false);
        Sa.ShouldBeTrue(actual, $"the value \"{actual}\" was expected to be \"true\"", false);
    }

    [TestMethod, Description("Assert that failTestOnError = false parameter does not impact subsequent assertions")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void AssertWhenFailTestOnErrorParameterEqualsFalse()
    {
        var now = DateTime.Now;
        var greaterThanNow = now.AddHours(1);
        var lessThanNow = now.AddHours(-1);
        var closeToNow = now.AddSeconds(1);

        Sa.ShouldBeFalse(true, "Testing ShouldBeFalse when actually true -- expected to [FAIL]", false);
        Sa.ShouldBe(2, 2, "Testing ShouldBe");
        Sa.ShouldBeAfter(greaterThanNow, now, "Testing ShouldBeAfter");
        Sa.ShouldBeBefore(lessThanNow, now, "Testing ShouldBeBefore");
        Sa.ShouldBeCloseTo(closeToNow, now, ShortTimeout, "Testing ShouldBeCloseTo...");
        Sa.ShouldBeEmpty([], "Testing ShouldBeEmpty...");
        Sa.ShouldBe(10, 10, "Testing ShouldBe...");
        Sa.ShouldBeEquivalentTo("bubba", "bubba", "Testing ShouldBeEquivalentTo...");
        Sa.ShouldBeSameDateAs(now, now, "Testing ShouldBeEquivalentTo...");
        Sa.ShouldBeTrue(true, "Testing ShouldBeTrue...");
        Sa.ShouldBe(2, 2, "Testing ShouldBe...");
        Sa.ShouldBeFalse(false, "Testing ShouldBe...");
        Sa.ShouldBeGreaterThanOrEqualTo(3, 2, "Testing ShouldBeGreaterThanOrEqualTo...");
        Sa.ShouldBe(2, 2, "Testing ShouldBe...");
        Sa.DecrementAssertionErrorCount();
    }

    [TestMethod, Description("Assert that a string contains another (fragment of a) string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void CollectionShouldContainInteger()
    {
        var actual = new List<int> { 0, 1, 2, 3, 4, 5 };
        var expected = actual.PickRandom();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Can decrement the AssertionErrorCount property")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void DecrementAssertionErrorCount()
    {
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;

        static void TestActions()
        {
            const bool actual = true;
            Sa.ShouldBeFalse(actual, $"the value \"{actual}\" was expected to be \"true\"", false);
            Sa.DecrementAssertionErrorCount();
        }
    }

    [TestMethod, Description("Can decrement the AssertionWarningCount property")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void DecrementAssertionWarningCount()
    {
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;

        static void TestActions()
        {
            Sa.AssertTestWarning("This test should be log an inconclusive test", false);
            Sa.DecrementAssertionWarningCount();
        }
    }

    [TestMethod, Description("Can decrement the InconclusiveCount property")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void DecrementInconclusiveCount()
    {
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;

        static void TestActions()
        {
            const bool actual = true;
            const string assertion = "This test should be log an inconclusive test";

            Sa.AssertTestInconclusive(assertion, false);
            Sa.ShouldBeTrue(actual, $"the value \"{actual}\" was expected to be \"true\"", false);
            Sa.DecrementInconclusiveCount();
        }
    }

    [TestMethod, Description("Assert that the sum of two values equal the specified result")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBe()
    {
        var (a, b, expected) = Tuple.Create(1, 2, 3);
        var actual = Math.Abs(a + b);

        Sa.ShouldBe(actual, expected, $" because the sum of {a} + {b} should be {expected}!");
    }

    [TestMethod,
     Description("Assert that the value of the actual DateTime should be after the expected DateTime value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAfter()
    {
        var expected = DateTime.UtcNow.AddMilliseconds(-FastTimeout.TimeoutToInt());
        var actual = DateTime.UtcNow;

        Sa.ShouldBeAfter(actual, expected);
    }

    [TestMethod,
     Description(
         "Assert that the values of the actual DateTimeOffset collection should be after the expected DateTimeOffset value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAfterDateTimeCollection()
    {
        var actual = new List<DateTime>();
        var expected = DateTime.UtcNow.AddMilliseconds(MediumFastTimeout.TimeoutToInt());

        for (var i = 1; i <= 5; i++)
        {
            var value = i * i;
            actual.Add(expected.AddSeconds(value));
        }

        Sa.ShouldBeAfter(actual, expected);
    }

    [TestMethod,
     Description(
         "Assert that the value of the actual DateTimeOffset should be after the expected DateTimeOffset value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAfterDateTimeOffset()
    {
        var expected = DateTimeOffset.UtcNow.AddMilliseconds(-FastTimeout.TimeoutToInt());
        var actual = DateTimeOffset.UtcNow;

        Sa.ShouldBeAfter(actual, expected);
    }

    [TestMethod,
     Description(
         "Assert that the values of the actual DateTimeOffset collection should be after the expected DateTimeOffset value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAfterDateTimeOffsetCollection()
    {
        var actual = new List<DateTimeOffset>();
        var expected = DateTimeOffset.UtcNow.AddMilliseconds(MediumFastTimeout.TimeoutToInt());

        for (var i = 1; i <= 5; i++)
        {
            var value = i * i;
            actual.Add(expected.AddSeconds(value));
        }

        Sa.ShouldBeAfter(actual, expected);
    }

    [TestMethod, Description("Assert that an object is assignable to a variable of the specified type")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAssignableTo()
    {
        var actual = new ArgumentException();
        Sa.ShouldBeAssignableTo<Exception>(actual);
    }

    [TestMethod, Description("Assert that a DateTime value is before another DateTime value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBefore()
    {
        var now = DateTime.UtcNow;
        var lessThanNow = now.AddHours(-1);

        Sa.ShouldBeBefore(lessThanNow, now);
    }

    [TestMethod, Description("Assert that a DateTime value is before another DateTime value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBeforeDateTimeCollection()
    {
        var actual = new List<DateTime>();
        var expected = DateTime.UtcNow;

        for (var i = 1; i <= 5; i++)
        {
            var value = i * i;
            actual.Add(expected.AddSeconds(-value));
        }

        Sa.ShouldBeBefore(actual, expected);
    }

    [TestMethod, Description("Assert that a DateTime value is before another DateTime value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBeforeDateTimeOffset()
    {
        var now = DateTimeOffset.UtcNow;
        var lessThanNow = now.AddHours(-1);

        Sa.ShouldBeBefore(lessThanNow, now);
    }

    [TestMethod,
     Description("Assert that a collection of DateTimeOffset values are all before the expected DateTime value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBeforeDateTimeOffsetCollection()
    {
        var actual = new List<DateTimeOffset>();
        var expected = DateTimeOffset.UtcNow;

        for (var i = 1; i <= 5; i++)
        {
            var value = i * i;
            actual.Add(expected.AddSeconds(-value));
        }

        Sa.ShouldBeBefore(actual, expected);
    }

    [TestMethod, Description("Assert that a collection of DateTime values are all between two DateTime values")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBetween()
    {
        var since = DateTime.UtcNow;
        var until = since.AddMinutes(1);
        var actual = new List<DateTime>
        {
            since.AddSeconds(1),
            since.AddSeconds(15),
            since.AddSeconds(30),
            since.AddSeconds(45),
            since.AddSeconds(60)
        };

        Sa.ShouldBeBetween(actual, since, until);
    }

    [TestMethod,
     Description("Assert that a collection of DateTimeOffset values are all between two DateTimeOffset values")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBetweenDateTimeOffset()
    {
        var since = DateTimeOffset.UtcNow;
        var until = since.AddMinutes(1);
        var actual = new List<DateTimeOffset>
        {
            since.AddSeconds(1),
            since.AddSeconds(15),
            since.AddSeconds(30),
            since.AddSeconds(45),
            since.AddSeconds(60)
        };

        Sa.ShouldBeBetween(actual, since, until);
    }

    [TestMethod, Description("Assert whether or not values are assignable as type 'bool'")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeBoolEquivalentOfString()
    {
        const bool expected = true;
        const string value = "true";
        var actual = Convert.ToBoolean(value);

        Sa.ShouldBe(actual, expected,
            $" because the boolean equivalent of string value \"{value}\" was expected to be \"{expected}\"!");
    }

    [TestMethod, Description("Assert that an equality condition that fails")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeCloseTo()
    {
        var offset = ShortTimeout.TimeoutToInt();
        var expected = DateTime.Now;
        var actual = DateTime.Now.AddMicroseconds(-offset);
        var testStep =
            $" because the actual {actual.ConvertToFormattedDate()} DateTime was expected to be within {MediumTimeout} ms of the expected {expected.ConvertToFormattedDate()} DateTime";

        Sa.ShouldBeCloseTo(actual, expected, MediumTimeout, testStep);
    }

    [TestMethod, Description("Assert that an equality condition that fails")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeCloseToDateTimeOffset()
    {
        var offset = ShortTimeout.TimeoutToInt();
        var expected = DateTimeOffset.UtcNow;
        var actual = expected.AddMicroseconds(-offset);
        var testStep =
            $" because the actual {actual.ConvertToFormattedDate()} DateTime was expected to be within {MediumTimeout} ms of the expected {expected.ConvertToFormattedDate()} DateTime";

        Sa.ShouldBeCloseTo(actual, expected, MediumTimeout, testStep);
    }

    [TestMethod, Description("Assert that an equality condition that fails")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeCloseToTimeSpan()
    {
        var offset = ShortTimeout.TimeoutToInt();
        var ts = TimeSpan.FromMicroseconds(MediumTimeout.TimeoutToInt());
        var expected = DateTime.UtcNow;
        var actual = expected.AddMicroseconds(-offset);
        var testStep =
            $" because the actual {actual.ConvertToFormattedDate()} DateTime was expected to be within {ts.Milliseconds} ms of the expected {expected.ConvertToFormattedDate()} DateTime";

        Sa.ShouldBeCloseTo(actual, expected, ts, testStep);
    }

    [TestMethod, Description("Assert that an equality condition that fails")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeCloseToDateTimeOffsetTimespan()
    {
        var offset = ShortTimeout.TimeoutToInt();
        var ts = TimeSpan.FromMicroseconds(MediumTimeout.TimeoutToInt());
        var expected = DateTimeOffset.UtcNow;
        var actual = expected.AddMicroseconds(-offset);
        var testStep =
            $" because the actual {actual.ConvertToFormattedDate()} DateTimeOffset was expected to be within {ts.Milliseconds} ms of the expected {expected.ConvertToFormattedDate()} DateTime";

        Sa.ShouldBeCloseTo(actual, expected, ts, testStep);
    }

    [TestMethod, Description("Assert an equality condition that fails")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeConditionThatFails()
    {
        const int a = 1;
        const int b = 2;
        const int actual = a + b;
        const int expected = 4;

        Sa.ShouldBe(actual, expected, $" the sum of values {a} & {b} was expected to be equal to {expected}!", false);
        Sa.DecrementAssertionErrorCount();

    }

    [TestMethod, Description("Assert that a string is exactly the same as another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeDoubleValues()
    {
        var expected = Randomization.GetRandom().NextDouble();

        Sa.ShouldBe(expected, expected, $"because {expected} was expected to equal {expected}");
    }

    [TestMethod, Description("Assert that a collection of string is empty")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeEmpty() => Sa.ShouldBeEmpty([], "because the collection was expected to be empty");

    [TestMethod, Description("Assert that a collection of string contains at least 1 item")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeEmptyListOfT() => Sa.ShouldBeEmpty(new List<IWebElement>(), "because the collection was expected to be empty");

    [TestMethod, Description("Assert that a string is exactly the same as another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeEquivalentTo()
    {
        const string expected = "To be, or, Not to be";
        const string actual = "to be, or, not to be";

        Sa.ShouldBeEquivalentTo(actual, expected,
            $" because \"{actual}\" was expected to be equivalent to {expected}!");
    }

    [TestMethod, Description("Assert strings are equal when using the string.Concat() method")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeEquivalentToAgain()
    {
        const string expected = "one-two";
        var actual = string.Concat("one-", "two");

        Sa.ShouldBeEquivalentTo(actual, expected,
            $" because \"{actual}\" was expected to be equivalent to {expected}!");
    }

    [TestMethod, Description("Assert strings are equal when using the string.Concat() method")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeEquivalentToCollectionOfStrings()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-").ToList();
        var expected = actual.OrderByDescending(x => x).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected,
            $" because \"{actual}\" was expected to be equivalent to {expected}!");
    }

    [TestMethod, Description("Assert strings are equal when using the string.Concat() method")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeEquivalentToDateTime()
    {
        var ts = ShortTimeout.TimeoutToInt();
        var expected = DateTime.Now.AddMilliseconds(-ts);
        var actual = DateTime.Now;

        Sa.ShouldBeEquivalentTo(actual, expected,
            $" because \"{actual.ConvertToFormattedDate()}\" was expected to be the same as {expected.ConvertToFormattedDate()}!");
    }

    [TestMethod, Description("Assert that a value should be false")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeFalse()
    {
        const bool actual = false;
        Sa.ShouldBeFalse(actual, $" because the boolean value of \"{actual}\" was expected to be false!");
    }

    [TestMethod, Description("Assert that a value is greater than or equal to")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeGreaterThan()
    {
        var initial = Randomization.GetRandomInt(25, 75);
        var expected = Convert.ToDecimal(initial);
        var actual = expected + 1;

        Sa.ShouldBeGreaterThan(actual, expected);
    }

    [TestMethod, Description("Assert that a value is greater than or equal to")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeGreaterThanInteger()
    {
        var expected = Randomization.GetRandom().Next();
        var actual = expected + 1;

        Sa.ShouldBeGreaterThan(actual, expected);
    }

    [TestMethod, Description("Assert that a value is greater than or equal to")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeGreaterThanOrEqualTo()
    {
        var equalTo = Randomization.NextBool();
        var expected = Randomization.GetRandomInt(5, 50);
        var actual = equalTo ? expected : expected + 1;

        Sa.ShouldBeGreaterThanOrEqualTo(actual, expected,
            $" because {actual} was expected to be greater than or equal to {expected}!");
    }

    [TestMethod, Description("Assert that a value is greater than or equal to")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeGreaterThanOrEqualToDecimal()
    {
        var equalTo = Randomization.NextBool();
        var initial = Randomization.GetRandomInt(25, 75);
        var expected = Convert.ToDecimal(initial);
        var actual = equalTo ? expected : expected + 1;

        Sa.ShouldBeGreaterThanOrEqualTo(actual, expected,
            $" because {actual} was expected to be greater than or equal to {expected}!");
    }

    [TestMethod, Description("Assert that a value is greater than or equal to")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeGreaterThanOrEqualToDouble()
    {
        var equalTo = Randomization.NextBool();
        var initial = Randomization.GetRandomInt(25, 75);
        var expected = Convert.ToDouble(initial);
        var actual = equalTo ? expected : expected + 1;

        Sa.ShouldBeGreaterThanOrEqualTo(actual, expected,
            $" because {actual} was expected to be greater than or equal to {expected}!");
    }

    [TestMethod, Description("Assert that a collection of value is in ascending order")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeInAscendingOrder()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-").OrderBy(x => x).ToList();

        Sa.ShouldBeInAscendingOrder(actual);
    }

    [TestMethod, Description("Assert that a collection of value is in ascending order")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeInDescendingOrder()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-").OrderByDescending(x => x).ToList();

        Sa.ShouldBeInDescendingOrder(actual);
    }

    [TestMethod, Description("Assert that the actual value is within the specified range")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeInRange()
    {
        const int min = 25;
        const int max = 75;
        var actual = Randomization.GetRandomIntWithinRange(min, max);

        Sa.ShouldBeInRange(actual, min, max);
    }

    [TestMethod, Description("Assert that the actual value is less than the expected value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeLessThan()
    {
        var expected = Randomization.GetRandomInt(25, 75);
        var actual = expected - 1;

        Sa.ShouldBeLessThan(actual, expected,
            $" because {actual} was expected to be less than or equal to {expected}!");
    }

    [TestMethod,
     Description("Assert that the actual decimal value is less than or equal to the expected decimal value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeLessThanOrEqualTo()
    {
        var equalTo = Randomization.NextBool();
        var initial = Randomization.GetRandomInt(25, 75);
        var expected = Convert.ToDecimal(initial);
        var actual = equalTo ? expected : expected - 1;

        Sa.ShouldBeLessThanOrEqualTo(actual, expected,
            $" because {actual} was expected to be less than or equal to {expected}!");
    }

    [TestMethod, Description("Assert that the actual value is less than or equal to the expected integer value")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeLessThanOrEqualToInteger()
    {
        var equalTo = Randomization.NextBool();
        var expected = Randomization.GetRandomInt(25, 75);
        var actual = equalTo ? expected : expected - 1;

        Sa.ShouldBeLessThanOrEqualTo(actual, expected,
            $" because {actual} was expected to be less than or equal to {expected}!");
    }

    [TestMethod, Description("Assert that the actual DateTime is the same as the expected DateTime")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeNegative()
    {
        var actual = -Randomization.GetRandom().Next();

        Sa.ShouldBeNegative(actual, $"because the {actual} value was expected to be negative");
    }

    [TestMethod, Description("Assert that the object is null")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeNull() => Sa.ShouldBeNull(null!, "the object was expected to be null");

    [TestMethod, Description("Assert that the string is null or empty")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeNullOrEmpty() =>
        Sa.ShouldBeNullOrEmpty(string.Empty, "the string was expected to be null or empty");

    [TestMethod, Description("Assert that a DateTime is on or after another DateTimeOffset")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeOnOrAfter()
    {
        var actual = DateTime.UtcNow;
        var expected = actual.AddMilliseconds(-FastTimeout.TimeoutToInt());

        Sa.ShouldBeOnOrAfter(actual, expected);
    }

    [TestMethod, Description("Assert that a DateTimeOffset is on or after another DateTimeOffset")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeOnOrAfterDateTimeOffset()
    {
        var actual = DateTimeOffset.UtcNow;
        var expected = actual.AddMilliseconds(-FastTimeout.TimeoutToInt());

        Sa.ShouldBeOnOrAfter(actual, expected);
    }

    [TestMethod, Description("Assert that a DateTimeOffset is on or before another DateTimeOffset")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeOnOrBefore()
    {
        var actual = DateTime.UtcNow;
        var expected = actual.AddMilliseconds(FastTimeout.TimeoutToInt());

        Sa.ShouldBeOnOrBefore(actual, expected);
    }

    [TestMethod, Description("Assert that a DateTimeOffset is on or before another DateTimeOffset")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeOnOrBeforeDateTimeOffset()
    {
        var actual = DateTimeOffset.UtcNow;
        var expected = actual.AddMilliseconds(FastTimeout.TimeoutToInt());

        Sa.ShouldBeOnOrBefore(actual, expected);
    }

    [TestMethod, Description("Assert that the actual DateTime is the same as the expected DateTime")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBePositive() => Sa.ShouldBePositive(Randomization.GetRandom().Next());

    [TestMethod, Description("Assert that the actual DateTime is the same as the expected DateTime")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeSameDateAs()
    {
        var daysToSubtract = Randomization.GetRandomInt(25, 100);
        var expected = DateTime.Now.AddDays(-daysToSubtract);
        var actual = new DateTime(expected.Year, expected.Month, expected.Day, expected.Hour, expected.Minute,
            expected.Second);
        var testStep =
            $"the actual date \"{actual.ConvertToFormattedDate()}\" was expected to be \"{expected.ConvertToFormattedDate()}\"";

        FluentActions
            .Invoking(() => Sa.ShouldBeSameDateAs(actual, expected, testStep))
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Assert that the sum of two values equal the specified result")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeStatusCode()
    {
        const HttpStatusCode actual = HttpStatusCode.OK;
        const HttpStatusCode expected = HttpStatusCode.OK;

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Assert that a value should be true")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeTrue()
    {
        const bool actual = true;
        Sa.ShouldBeTrue(actual, $" because the boolean value of \"{actual}\" was expected to be true!");
    }

    [TestMethod, Description("Assert 404 Not Found exceptions")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeTrueWhenFalse()
    {
        const HttpStatusCode expected = HttpStatusCode.OK;
        const string link = "https://www.upmchealthplan.com/members/wellness/health-wellness-.aspx";
        var uri = new Uri(link);
        var handler = new HttpClientHandler
        {
            AllowAutoRedirect = true
        };
        using var client = JsonServiceClientExtensions.InitHttpClient(handler: handler);
        var actual = client
            .GetAsync(uri, TestContext.CancellationToken)
            .ConfigureAwait(false)
            .GetAwaiter()
            .GetResult();

        Sa.ShouldBeTrue(actual.StatusCode.Equals(expected), $"The actual status code {actual.StatusCode} should be {expected}", false);
        Sa.ShouldBeFalse(actual.IsSuccessStatusCode, $"The actual IsSuccessStatusCode result {actual.IsSuccessStatusCode} should be false");
        Sa.DecrementAssertionErrorCount();
    }

    [TestMethod, Description("Assert that an element is visible")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeVisible()
    {
        var by = By.CssSelector("tr:first-child > td:first-child > a");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable);
        Sa.ShouldBeVisible(by);
    }

    [TestMethod, Description("Assert that an element is visible in the viewport")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeVisibleInViewport()
    {
        var by = By.CssSelector("tr:first-child > td:first-child > a");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<Hyperlink>(by);

        Sa.ShouldBeVisibleInViewport(hyperlink);
    }

    [TestMethod, Description("Assert that a string contains another (fragment of a) string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContain()
    {
        var actual = Randomization.GetRandomAlphaNumericString(30);
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Assert that a string contains another (fragment of a) string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainCollectionOfInteger()
    {
        var actual = new List<int> { 0, 1, 2, 3, 4, 5 };
        var expected = actual.OrderByDescending(x => x).ToList();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Assert that a string contains another (fragment of a) string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainCollectionOfString()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-").ToList();
        var expected = actual.OrderByDescending(x => x).ToList();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Assert that a collection contains the equivalent of a string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOf()
    {
        var actual = new[]
        {
            "Being Deeply Loved By Someone Gives You Strength",
            "The Lady Doth Protest Too Much",
            "The Rest Is Silence",
            "Tis Better To Have Loved And Lost",
            "To Be, Or Not To Be"
        };
        var toUpper = Randomization.GetRandomBool();
        var expected = toUpper
            ? actual.PickRandom().ToUpper()
            : actual.PickRandom().ToLower();
        var testStep =
            $"assert that the collection \"{string.Join(", ", actual)}\" contains the equivalent of {expected}";

        Sa.ShouldContainEquivalentOf(actual, expected, testStep);
    }

    [TestMethod, Description("Assert that a collection contains the equivalent of a string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfSearchUsingIndex()
    {
        var actual = new List<string>
        {
            "Being Deeply Loved By Someone Gives You Strength",
            "The Lady Doth Protest Too Much",
            "The Rest Is Silence",
            "Tis Better To Have Loved And Lost",
            "To Be, Or Not To Be"
        };
        var expected = actual.PickRandom();
        var testStep =
            $"assert that the collection \"{string.Join(", ", actual)}\" contains the equivalent of {expected}";

        Sa.ShouldContainEquivalentOf(actual, expected, true, testStep);
    }

    [TestMethod, Description("Assert that a collection contains the equivalent of a string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfSearchWithIndex()
    {
        var actual = new List<string>
        {
            "Being Deeply Loved By Someone Gives You Strength",
            "The Lady Doth Protest Too Much",
            "The Rest Is Silence",
            "Tis Better To Have Loved And Lost",
            "To Be, Or Not To Be"
        };
        var expected = actual.PickRandom();
        var index = actual.IndexOf(expected);

        Sa.ShouldContainEquivalentOfByIndex(actual, expected, index,
            $"the collection \"{string.Join(", ", actual)}\" was expect to contain {expected} at index {index}");
    }

    [TestMethod,
     Description("Assert that a collection contains the equivalent of a string passing in the string comparer")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfStringComparer()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-").ToList();
        var toUpper = Randomization.GetRandomBool();
        var value = actual.PickRandom();
        var expected = toUpper ? value.ToUpper() : value.ToLower();

        Sa.ShouldContainEquivalentOfUsingStringComparer(actual, expected, StringComparer.CurrentCultureIgnoreCase);
    }

    [TestMethod, Description("Assert that a string contains another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOStringComparisonCurrentCulture()
    {
        var actual = GeneralExtensions.GetNewGuidAsString();
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContainEquivalentOf(actual, expected, StringComparison.CurrentCulture);
    }

    [TestMethod, Description("Assert that a string contains another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfStringComparisonCurrentCultureIgnoreCase()
    {
        var actual = GeneralExtensions.GetNewGuidAsString();
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContainEquivalentOf(actual, expected, StringComparison.CurrentCultureIgnoreCase);
    }

    [TestMethod, Description("Assert that a string contains another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfStringComparisonInvariantCulture()
    {
        var actual = GeneralExtensions.GetNewGuidAsString();
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContainEquivalentOf(actual, expected, StringComparison.InvariantCulture);
    }

    [TestMethod, Description("Assert that a string contains another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfStringComparisonInvariantCultureIgnoreCase()
    {
        var actual = GeneralExtensions.GetNewGuidAsString();
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContainEquivalentOf(actual, expected, StringComparison.InvariantCultureIgnoreCase);
    }

    [TestMethod, Description("Assert that a string contains another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfStringComparisonOrdinal()
    {
        var actual = GeneralExtensions.GetNewGuidAsString();
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContainEquivalentOf(actual, expected, StringComparison.Ordinal);
    }

    [TestMethod, Description("Assert that a string contains another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainEquivalentOfStringComparisonOrdinalIgnoreCase()
    {
        var actual = GeneralExtensions.GetNewGuidAsString();
        var index = Randomization.GetRandomInt(1, 5);
        var expected = actual.Substring(index, 5);

        Sa.ShouldContainEquivalentOf(actual, expected, StringComparison.OrdinalIgnoreCase);
    }

    [TestMethod, Description("Assert that a collection contains at least one string that matches the pattern")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainMatchWithWildCards()
    {
        const string match = "* failed";
        var actual = new[] { "build succeeded", "test failed" };
        var expected = actual.PickRandom();

        this.WriteEvent(LogEventType.Information, $"Running assertions for collection [ {string.Join(", ", actual)} ]");
        Sa.ShouldContainEquivalentOf(actual, expected,
            $" because the collection was expected to contain the equivalent of \"{expected}\"");
        Sa.ShouldContainMatchWithWildCards(actual, "* failed",
            $" because the collection was expected to contain an element that matches \"{match}\"");
    }

    [TestMethod, Description("Assert that a collection contains at least one string that matches the pattern")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldContainMatchWithWildCardsCollection()
    {
        const string match = "* failed";
        var actual = new List<string> { "build succeeded", "test failed" };
        var expected = actual.PickRandom();

        this.WriteEvent(LogEventType.Information, $"Running assertions for collection [ {string.Join(", ", actual)} ]");
        Sa.ShouldContainEquivalentOf(actual, expected,
            $" because the collection was expected to contain the equivalent of \"{expected}\"");
        Sa.ShouldContainMatchWithWildCards(actual, "* failed",
            $" because the collection was expected to contain an element that matches \"{match}\"");
    }

    [TestMethod, Description("Assert that dictionaries are equal")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldEqual()
    {
        var actual = new Dictionary<object, object>
        {
            { 1, "One" },
            { 2, "Two" },
            { 3, "Three" },
            { 4, "Four" },
            { 5, "Five" },
        };
        var expected = new Dictionary<object, object>
        {
            { 5, "Five" },
            { 4, "Four" },
            { 3, "Three" },
            { 2, "Two" },
            { 1, "One" }
        };

        Sa.ShouldEqual(actual, expected);
    }

    [TestMethod, Description("Assert that a string matches the specified pattern")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMatch()
    {
        var actual = Randomization.GenerateRandomEmailAddress().ToLower();
        var expected = $"*@*{actual.Split('@').Last()}";

        Sa.ShouldMatch(actual, expected);
    }

    [TestMethod, Description("Assert that a string matches a regular expression")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMatchSpecifiedPattern()
    {
        const string actual = "hello world";
        const string expected = "(Hello)?\\s?(World)?";

        Sa.ShouldMatchSpecifiedPattern(actual, expected);
    }

    [TestMethod, Description("Assert that the sum of two values are not equal")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBe()
    {
        const int a = 1;
        const int b = 2;
        const int actual = a + b;
        const int expected = 4;

        Sa.ShouldNotBe(actual, expected, $" the sum of the values {actual} should not be {expected}!");
    }

    [TestMethod, Description("Assert that a collection of objects contains at least 1 item")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBeEmpty()
    {
        var actual = new[]
        {
            new { Id = 1, Name = "John", Attributes = (string[])[] },
            new { Id = 2, Name = "Jane", Attributes = new[] { "attr" } }
        };

        Sa.ShouldNotBeEmpty(actual, "Collection should contain 1 or mote items");
    }

    [TestMethod, Description("Assert that a collection of integers contains at least 1 item")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBeEmptyListOfIntegers()
    {
        var actual = new List<int> { 1, 2, 5, 8 };
        Sa.ShouldNotBeEmpty(actual, "Collection should contain 1 or mote items");
    }

    [TestMethod, Description("Assert that a collection (IList) of string contains at least 1 item")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBeEmptyIListOfString()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-");
        Sa.ShouldNotBeEmpty(actual, "Collection should contain 1 or mote items");
    }

    [TestMethod, Description("Assert that a collection of string contains at least 1 item")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBeEmptyListOfString()
    {
        var actual = GeneralExtensions.GetNewGuidAsString().Split("-").ToList();
        Sa.ShouldNotBeEmpty(actual, "Collection should contain 1 or mote items");
    }

    [TestMethod, Description("Assert that a collection is not empty")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBeEmptyListOfT()
    {
        var actual = new List<HtmlColorNames>
        {
            HtmlColorNames.Black,
            HtmlColorNames.White
        };

        Sa.ShouldNotBeEmpty(actual, "because the collection was expected to one or more items");
    }

    [TestMethod, Description("Assert that two collections of string are not equivalent")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotBeEquivalentTo()
    {
        var actual = new List<string>
        {
            "Amargasaurus",
            "Coelophysis",
            "Mamenchisaurus",
        };
        var expected = new List<string>
        {
            "Amargasaurus",
            "Coelophysis",
            "Oviraptor",
        };

        Sa.ShouldNotBeSameAs(actual, expected);
    }

    [TestMethod,
     Description(" Asserts that a collection of string does not contain the string equivalent of another string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotContain()
    {
        var actual = new List<string>
        {
            "Being Deeply Loved By Someone Gives You Strength",
            "The Lady Doth Protest Too Much",
            "The Rest Is Silence",
            "Tis Better To Have Loved And Lost",
            "To Be, Or Not To Be"
        };
        var expected = actual.PickRandom().Replace(" ", "  ");
        var testStep =
            $"assert that the collection \"{string.Join(", ", actual)}\" does not contains the equivalent of {expected}";

        Sa.ShouldNotContain(actual, expected, testStep);
    }

    [TestMethod, Description("Assert that the actual collection does not contain the excluded items")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotContainCollection()
    {
        var actual = new List<string> { "test succeeded", "test failed" };
        var expected = new List<string> { "build succeeded", "build failed" };

        Sa.ShouldNotContain(actual, expected);
    }

    [TestMethod,
     Description(
         "Assert that the actual collection of the specified type does not contain unexpected items of the same type")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotContainCollectionWithElementsOfSpecifiedType()
    {
        var unexpected = new List<ExpectedResults>
        {
            ExpectedResults.AnInlineElement,
            ExpectedResults.BasicMouseInterfaceTest
        };
        var actual = EnumHelpers.EnumToList<ExpectedResults>().Except(unexpected).ToList();

        Sa.ShouldNotContain(actual, unexpected);
    }

    [TestMethod, Description("Assert that a value should not contain the equivalent of")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotContainEquivalentOf()
    {
        const string actual =
            "ICC\r\n \r\nAbout Us\r\n \r\nTickets\r\n \r\nMembership\r\n \r\nDonate\r\n \r\nPLAN YOUR VISIT\r\n \r\nLEARN\r\n \r\nEVENTS & EXPERIENCES\r\n \r\nSUPPORT\r\n \r\nCONSERVATION\r\nTickets\r\nTICKETS\r\n\r\nThe Pittsburgh Zoo & Aquarium now offers choices for your daytime admission:\r\n\r\nPlan-Ahead Tickets,\u00a0where you can get a discounted admission price by selecting a specific day to visit. The earlier you purchase tickets online, the better the price.\u00a0Adult tickets may currently range $15-$32. Learn more about Plan-Ahead Pricing here.\r\nFlex Tickets,\u00a0a premium single-use, flat-rate ticket that gives you the flexibility to visit the Zoo on any one operating day for $32. Built for your changing schedule, tickets may be used one time during a 12-month period. Learn more about Flex Tickets here.\r\n\r\nBUY TICKETS NOW\r\n\r\nParking is FREE!\r\n\r\nTickets can be purchased online or at the front gates.\r\n\r\nGROUP RATES & DISCOUNTS\r\n\r\nMembership\r\n\r\nVisit the Zoo as often as you like for free for an entire year with a Zoo Membership! Our Memberships pay for themselves in just two visits. Buy, renew, or gift a Membership today!\r\n\r\nMembers can show up any day with their Membership card or ID. Members do not need to choose a date or time to visit.\r\n\r\nWILD ENCOUNTERS\r\n\r\nEnhance your experience with an up-close Wild Encounter!\r\n\r\nSensory Inclusive\r\n\r\nOur Zoo has partnered with KultureCity to improve our ability to assist and accommodate guests with sensory needs. Learn more here.\r\n\r\nHours\r\nTODAY\r\nOFF-SEASON HOURS\r\nIn-Season Hours\r\nPark Opens*\t9:30 a.m.\r\nGates Close\t4:30 p.m.\r\nPark Closes\t5:30 p.m.\r\n\r\nIn-Season runs April 1 through October 31.\r\n\r\n*Early Entry Perk: Zoo Members can enter the Zoo at 9 a.m. during in-season months.\r\n\r\nIndoor exhibits, the Tropical Forest Complex, the Aquarium, and Kids Kingdom close 15-30 minutes prior to the Zoo closing.\r\n\r\nModified Operations\r\n\r\nVIEW MASKING INFO & MODIFIED OPERATIONS\r\n\r\nAnimals Off Exhibit\r\nGiraffes might be off-exhibit at times\r\nPolar bear has both indoor (not in public view) and outdoor access.\u00a0\r\n\r\nReptiles are off-exhibit for the season\r\nSome animals might be in their indoor habitats in cooler temperatures.\r\n\r\nGuests visiting the Pittsburgh Zoo & Aquarium will experience a living park with live animals in a primarily outdoor setting, subject to all weather conditions. Due to changing conditions including health, safety, operational, or weather concerns, certain animals may be unavailable for viewing, and areas of the park may close unexpectedly.\u00a0\u00a0\r\n\r\nVIEW OUR YEAR-ROUND OPERATIONS CYCLE\r\n\r\nLocations & Directions\r\n\r\n7370 Baker Street\r\nPittsburgh, PA 15206\r\n\r\nWe are located in Highland Park in Pittsburgh. The main entrance, known as the Butler Street entrance,\u00a0is just off of Butler Street after a quick turn on Baker Street.\r\n\r\nConstruction on nearby Route 28 and the Highland Park Bridge may cause travel delays.\r\n\r\nFree parking is available in the main parking lot at the Butler Street entrance. Although the Zoo’s mailing address is One Wild Place, use 7370 Baker\u00a0Street to get to the main parking lot.\r\n\r\nGET DIRECTIONS\r\n\r\nPUBLIC TRANSPORTATION\r\n\r\nGroups can rent a\u00a0charter bus in Pittsburgh\u00a0to get to the Zoo with ease. Companies like GOGO Charters and Pittsburgh Charter Bus Company can help you pick the perfect\u00a0Pittsburgh bus rental\u00a0for a smooth, streamlined, and safe trip.\r\n\r\nABOUT\r\nCONTACT\r\nCAREERS\r\nNEWSROOM\r\nVisit The Zoo\r\n\r\n7370 Baker Street Pittsburgh, PA 15206\r\n\r\nPlease see the Contact page for our mailing address\r\n\r\n\r\n\r\nDIRECTIONS\r\n\r\n\r\n\r\n\r\nConnect\r\n     \r\n\r\nKeep In Touch\r\nSIGNUP\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\nPittsburgh Zoo & Aquarium \u00a9 2023";
        const string expected = "The page you requested cannot be found";

        Sa.ShouldNotContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Assert that a collection does not contain the equivalent of a string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotContainEquivalentOfListOfStrings()
    {
        var actual = new List<string>
        {
            "Being Deeply Loved By Someone Gives You Strength",
            "The Lady Doth Protest Too Much",
            "The Rest Is Silence",
            "Tis Better To Have Loved And Lost",
            "To Be, Or Not To Be"
        };
        var expected = actual.PickRandom().Replace(" ", "  ");
        var testStep =
            $"assert that the collection \"{string.Join(", ", actual)}\" does not contains the equivalent of {expected}";

        Sa.ShouldNotContainEquivalentOf(actual, expected, testStep);
    }

    [TestMethod, Description("Assert that two collections of string are not equal")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotEqual()
    {
        var actual = new List<string>
        {
            "Amargasaurus",
            "Coelophysis",
            "Mamenchisaurus",
            "Oviraptor",
            "Pachycephalosaurus",
            "Parasauralophus"
        };
        var expected = new List<string>
        {
            "Parasauralophus",
            "Pachycephalosaurus",
            "Oviraptor",
            "Mamenchisaurus",
            "Coelophysis",
            "Amargasaurus"
        };

        Sa.ShouldNotEqual(actual, expected);
    }

    [TestMethod,
     Description(
         "Assert that the actual dictionary does not contain all the same key-value pairs as the expected dictionary")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotEqualDictionary()
    {
        var actual = new Dictionary<object, object>
        {
            { 1, "One" },
            { 2, "Two" },
            { 3, "Three" },
            { 4, "Four" },
            { 5, "Five" },
        };
        var expected = new Dictionary<object, object>
        {
            { 0, "Zero" },
            { 1, "One" },
            { 2, "Two" },
            { 3, "Three" },
            { 4, "Four" },
        };

        Sa.ShouldNotEqual(actual, expected);
    }

    [TestMethod, Description("Assert that a collection does not contain the equivalent of a string")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotHaveAnyEmptyElements()
    {
        var actual = new List<string>
        {
            "Being Deeply Loved By Someone Gives You Strength",
            "The Lady Doth Protest Too Much",
            "The Rest Is Silence",
            "Tis Better To Have Loved And Lost",
            "To Be, Or Not To Be"
        };
        var testStep = $"assert that the collection \"{string.Join(", ", actual)}\" does not have any empty elements";

        Sa.ShouldNotHaveAnyEmptyElements(actual, testStep);
    }

    [TestMethod, Description("Assert that an action should not throw an exception")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotThrow()
    {
        Sa.ShouldNotThrowException(TestActions, " because the test actions should not throw an exception");
        return;
        static void TestActions() => 1.Should().Be(1);
    }

    [TestMethod, Description("Assert that an action should not throw an exception of the specified type")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotThrowAnExceptionOfTheSpecifiedType()
    {
        Sa.ShouldNotThrowException<AssertFailedException>(TestActions);
        return;
        static void TestActions() => 1.Should().Be(1);
    }

    [TestMethod, Description("Assert that a collection should only contain specific members")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldOnlyContain()
    {
        var cnt = Randomization.GetRandomInt(5, 10);
        var actual = new List<string>();
        var expected = cnt.ToString();
        var testStep = $"Assert that a collection of elements should only contain \"{expected}\"";

        for (var i = 0; i < cnt; i++)
        {
            actual.Add(expected);
        }

        Sa.ShouldOnlyContain(actual, expected, testStep);
    }

    [TestMethod, Description("Assert that test actions should throw an exception")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowException()
    {
        var expected = new List<string> { "Audi", "McLaren", "Porsche", "Volkswagen" }.PickRandom();

        Sa.ShouldThrowException<ArgumentException>(TestActions, $"because \"{expected}\" is not valid in this context and should throw an exception!");
        return;
        void TestActions() => new CarService().GetModels(expected);
    }

    [TestMethod, Description("When MSTest v2 is_used, it should throw MSTest exceptions for assertion_failures")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowMsTestExceptionsForAssertionFailures()
    {
        const string expected = "Microsoft.VisualStudio.TestTools.UnitTesting.AssertFailedException";
        var first = new[] { GeneralExtensions.GetNewGuidAsString(), "Test" };
        var second = new[] { GeneralExtensions.GetNewGuidAsString(), "Test" };
        var act = () => Assert.AreSequenceEqual(first, second);

        // Assert - don't reference the exception type explicitly
        // like this: act.Should().Throw<AssertFailedException>()
        // as it could cause the project to load the assembly
        // containing the exception
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = act.Should().Throw<Exception>().Which;

            Sa.ShouldBeOfType(actual, typeof(AssertFailedException));
            Sa.ShouldBe(actual.GetType().FullName!, expected);
        }
    }

    [TestMethod, Description("Use TestAssertion method to assert result")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void TestAssertion()
    {
        var first = new[] { 37, 45, 65 };
        var second = new[] { 70, 89, 118 };
        var actual = first.Concat(second).ToArray();
        var testStep =
            $"the actual list [{string.Join(", ", actual)}] should contain the elements of both the first and second arrays";

        this.WriteEvent(LogEventType.Information, testStep);
        Sa.TestAssertion(Assertion, testStep, false);
        return;
        void Assertion() => Assert.IsTrue(second.All(exp => actual.Any(act => act.Equals(exp))), testStep);
    }

    [TestMethod, Description("Test various assertions on a collection")]
    [TestCategory<TestTrait>(TestTrait.Common, TestTrait.Framework, TestTrait.Regression, TestTrait.SoftAssertions, TestTrait.Selenium, TestTrait.PR)]
    public void TestAssertionsForCollections()
    {
        var actual = new List<int> { 1, 2, 5, 8 };
        var expected = new List<int> { 2, 5 };

        this.WriteEvent(LogEventType.Information, $"Running assertions for collection [ {string.Join(", ", actual)} ]");
        Sa.ShouldNotBeEmpty(actual);
        Sa.TestAssertion(ContainInOrder,
            " the collection was expected to contain the specified values in the specified order", true);
        Sa.TestAssertion(ContainItemsAssignableTo,
            " the collection was expected contain only items assignable to type int", true);
        Sa.TestAssertion(HaveCount, " the collection was expected to contain 4 items", true);
        Sa.TestAssertion(NotBeEquivalentTo, " the collection was not expected to be equivalent to the array", true);
        return;
        void ContainInOrder() => Assert.IsTrue(expected.OrderBy(x => x).All(exp => actual.Any(act => act.Equals(exp))));
        void ContainItemsAssignableTo() => CollectionAssert.AllItemsAreInstancesOfType(actual, typeof(int));
        void HaveCount() => Assert.HasCount(4, actual);
        void NotBeEquivalentTo() => Assert.AreNotSame([8, 2, 3, 5], actual);
    }
}