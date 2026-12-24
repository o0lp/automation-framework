using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Domain.Exceptions;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.EnumTests;

public enum TestEnum
{
    [System.ComponentModel.Description("First Value")]
    First = 1,
    [System.ComponentModel.Description("Second Value")]
    Second = 2,
    Third = 3 // No description
}

[TestClass]
public class EnumHelpersTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GetEnumValueFromDescription_ReturnsCorrectEnumValue()
    {
        Logging.Info("Verifies that GetEnumValueFromDescription returns the correct enum value for a valid description.");
        var actual = "First Value".GetEnumValueFromDescription<TestEnum>();

        actual.Should().Be(TestEnum.First);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GetEnumValueFromDescription_ThrowsForInvalidDescription()
    {
        Logging.Info("Verifies that GetEnumValueFromDescription throws for an invalid description.");
        FluentActions
            .Invoking(TestActions)
            .Should()
            .ThrowExactly<TestException>();
        return;
        static void TestActions() => "Nonexistent".GetEnumValueFromDescription<TestEnum>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GetRandomEnumValue_ReturnsEnumValue()
    {
        Logging.Info("Verifies that GetRandomEnumValue returns a valid enum value.");
        Enum.IsDefined(Helper.GetRandomEnumValue<TestEnum>()).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GetDescription_ReturnsDescriptionIfPresent()
    {
        Logging.Info("Verifies that GetDescription returns the description if present.");
        TestEnum.First.GetDescription().Should().Be("First Value");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GetDescription_ReturnsNullIfNoDescription()
    {
        Logging.Info("Verifies that GetDescription returns an empty string if no description is present.");
        TestEnum.Third.GetDescription().Should().BeNullOrEmpty();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GetAllEnumDescriptionsList_ReturnsAllDescriptions()
    {
        Logging.Info("Verifies that GetAllEnumDescriptionsList returns all descriptions for the enum.");
        var actual = Helper.GetAllEnumDescriptionsList<TestEnum>();
        var expected = new List<string> { "First Value", "Second Value", "" };

        actual.Should().Equal(expected);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void ConvertEnumToDictionary_ReturnsCorrectDictionary()
    {
        Logging.Info("Verifies that ConvertEnumToDictionary returns the correct dictionary for the enum.");
        var dict = Helper.ConvertEnumToDictionary<TestEnum>();

        dict.Count.Should().Be(3);
        dict["First"].Should().Be(1);
        dict["Second"].Should().Be(2);
        dict["Third"].Should().Be(3);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void ConvertEnumToDictionary_ThrowsForNonEnumType()
    {
        Logging.Info("Verifies that ConvertEnumToDictionary throws for a non-enum type.");
        FluentActions
            .Invoking(TestActions)
            .Should()
            .ThrowExactly<InvalidCastException>();
        return;
        static void TestActions() => Helper.ConvertEnumToDictionary<int>();
    }
}