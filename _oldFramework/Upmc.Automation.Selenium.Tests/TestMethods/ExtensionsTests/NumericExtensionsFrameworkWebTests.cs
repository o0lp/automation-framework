using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class NumericExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can assert that a value is not greater than another")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotGreaterThan()
    {
        var min = TimeSpan.FromMicroseconds(QuickTimeout.TimeoutToInt());
        var minArgument = min.TotalMilliseconds;
        var maxArgument = min.Add(TimeSpan.FromMilliseconds(FastTimeout.TimeoutToInt())).TotalMilliseconds;
        var testStep = $"the argument min {minArgument} was not expected to be greater than the max value {maxArgument}";

        FluentActions.Invoking(() => min.TotalMilliseconds.ArgumentNotGreaterThan(maxArgument, testStep))
            .Should()
            .NotThrow<ArgumentOutOfRangeException>(testStep);
    }

    [TestMethod, Description("Can assert that a value is not greater than another")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotGreaterThanCanThrowException()
    {
        var min = TimeSpan.FromMicroseconds(QuickTimeout.TimeoutToInt());
        var minArgument = min.TotalMilliseconds;
        var maxArgument = min.Add(TimeSpan.FromMilliseconds(FastTimeout.TimeoutToInt())).TotalMilliseconds;
        var testStep = $"the argument min {minArgument} was not expected to be greater than the max value {maxArgument}";

        FluentActions.Invoking(() => maxArgument.ArgumentNotGreaterThan(minArgument, testStep))
            .Should()
            .Throw<ArgumentOutOfRangeException>();
    }

    [TestMethod, Description("Can assert that the value is not negative")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNegativeValue()
    {
        var min = (int)TimeSpan.FromMicroseconds(QuickTimeout.TimeoutToInt()).TotalSeconds;
        var testStep = $"the argument {min} was not expected to be a negative value (int)";

        FluentActions.Invoking(() => min.ArgumentNotNegativeValue(testStep))
            .Should()
            .NotThrow<ArgumentOutOfRangeException>(testStep);
    }

    [TestMethod, Description("Can assert that the value is not negative")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNegativeValueLong()
    {
        var min = (long)TimeSpan.FromMicroseconds(QuickTimeout.TimeoutToInt()).TotalSeconds;
        var testStep = $"the argument {min} was not expected to be a negative value (int)";

        FluentActions.Invoking(() => min.ArgumentNotNegativeValue(testStep))
            .Should()
            .NotThrow<ArgumentOutOfRangeException>(testStep);
    }

    [TestMethod, Description("Can assert that the value is not negative")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNegativeValueCanThrowException()
    {
        var min = TimeSpan.FromMicroseconds(FastTimeout.TimeoutToInt() - QuickTimeout.TimeoutToInt());
        var testStep = $"the argument {min} was not expected to be a negative value";

        FluentActions.Invoking(() => min.Ticks.ArgumentNotNegativeValue(testStep))
            .Should()
            .Throw<ArgumentOutOfRangeException>(testStep);
    }

    [TestMethod, Description("Can assert that an argument is not null")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNull()
    {
        double? min = TimeSpan.FromMicroseconds(QuickTimeout.TimeoutToInt()).TotalSeconds;
        var testStep = $"the argument {min} was not expected to be null";

        FluentActions.Invoking(() => min!.ArgumentNotNull(testStep))
            .Should()
            .NotThrow<ArgumentNullException>(testStep);
    }

    [TestMethod, Description("Can assert that an argument is not null can throw an exception")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNullCanThrowException()
    {
        const string testStep = "the argument was not expected to be null";

        FluentActions.Invoking(() => ((int?)null)!.ArgumentNotNull(testStep))
            .Should()
            .Throw<ArgumentNullException>(testStep);
    }

    [TestMethod, Description("Can assert that an argument is not null or empty")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNullOrEmptyString()
    {
        var value = Randomization.GenerateRandomAsciiCharacterString(10);
        var testStep = $"the argument \"{value}\" was not expected to be null or empty";

        FluentActions.Invoking(() => value.ArgumentNotNullOrEmptyString(testStep))
            .Should()
            .NotThrow<ArgumentNullException>(testStep);
    }

    [TestMethod, Description("Can assert that an argument is not null or empty")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.NumericExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ArgumentNotNullOrEmptyStringCanThrowException()
    {
        const string testStep = "the argument was not expected to be null or empty";

        FluentActions.Invoking(() => ((string)null).ArgumentNotNullOrEmptyString(testStep))
            .Should()
            .Throw<ArgumentNullException>(testStep);
    }
}
