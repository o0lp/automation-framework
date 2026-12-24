using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class RandomExTests : SeleniumBaseTest
{
    [TestMethod, Description("Can use RandomEx to get a random true/false value")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomEx, TestTrait.Selenium, TestTrait.PR)]
    public void RandomEx()
    {
        var rnd = new RandomEx();
        var max = rnd.Next(3, 5);

        for (var i = 0; i < max; i++)
        {
            var actual = new RandomEx().NextBoolean();
            var testStep = $"because in iteration #{i + 1}, RandomEx returned a {actual.GetType().Name} \"{actual.ToString()}\" value";

            Sa.ShouldBeOfType(actual, typeof(bool), testStep);
        }
    }

    [TestMethod, Description("Can use RandomEx to get a random true/false value")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RandomEx, TestTrait.Selenium, TestTrait.PR)]
    public void RandomExOverload()
    {
        var rnd = Randomization.GetRandom();
        var seed = rnd.Next();
        var max = rnd.Next(3, 5);

        for (var i = 0; i < max; i++)
        {
            var actual = new RandomEx(seed).NextBoolean();
            var testStep = $"because in iteration #{i + 1},because RandomEx returned a {actual.GetType().Name} \"{actual.ToString()}\" value";

            Sa.ShouldBeOfType(actual, typeof(bool), testStep);
        }
    }
}