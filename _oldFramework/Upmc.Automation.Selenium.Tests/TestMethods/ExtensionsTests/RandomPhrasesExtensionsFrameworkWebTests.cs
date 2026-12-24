using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class RandomPhrasesExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can generate a paragraph containing a range of random Lorem sentences")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.RandomPhrases, TestTrait.Selenium, TestTrait.PR)]
    public void GenerateParagraph()
    {
        const int minSentences = 3;
        const int maxSentences = 6;
        const string pattern = @"((([^\.]|\.\S)+[\.\!\?])\s+)";
        var paragraph = string.Empty;

        Sa.ShouldNotThrowException(() => paragraph = RandomPhrases.GenerateLoremParagraph());
        SeleniumBaseInstance.WriteEvent(LogEventType.Information, $"\"{paragraph}\"");

        var actual = this.FindMatch(paragraph, pattern).Count;
        var testStepSentences = $"because the paragraph has {actual} sentences, which was expected to be in the range of a minimum of {minSentences} sentences, and a maximum of {maxSentences} sentences";

        Sa.ShouldBeLessThanOrEqualTo(actual, maxSentences, testStepSentences);
        Sa.ShouldBeInRange(actual, minSentences, maxSentences, testStepSentences);
    }

    [TestMethod, Description("Can generate a collection of paragraphs, each containing a range random Lorem sentences")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.RandomPhrases, TestTrait.Selenium, TestTrait.PR)]
    public void GenerateParagraphs()
    {
        const int minimumValue = 1;
        const int maximumValue = 3;
        var paragraphs = new List<string>();

        Sa.ShouldNotThrowException(() => paragraphs = [.. RandomPhrases.GenerateLoremParagraphs()]);

        var actual = paragraphs.Count;
        var testStep = $"because the collection has {actual} paragraphs and was expected have a minimum of {minimumValue} sentences, and no more than {maximumValue} paragraphs";

        Sa.ShouldBeInRange(actual, minimumValue, maximumValue, testStep);
    }

    [TestMethod, Description("Can generate a random Lorem phrase")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.RandomPhrases, TestTrait.Selenium, TestTrait.PR)]
    public void GeneratePhrase()
    {
        const int minWords = 8;
        const int maxWords = 40;
        var phrase = string.Empty;

        Sa.ShouldNotThrowException(() => phrase = RandomPhrases.GenerateLoremPhrase());

        var source = phrase.Split(['.', '?', '!', ' ', ';', ':', ','], StringSplitOptions.RemoveEmptyEntries);
        var matchQuery = from word in source select word;
        var actual = matchQuery.Count();
        var testStep = $"because the phrase \"{phrase}\" has {actual} words and was expected have between {minWords} and {maxWords} words";

        Sa.ShouldBeInRange(actual, minWords, maxWords, testStep);
    }

    [TestMethod, Description("Can generate a random Lorem sentence")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.RandomPhrases, TestTrait.Selenium, TestTrait.PR)]
    public void GenerateSentence()
    {
        const int minWords = 8;
        const int maxWords = 40;
        const string pattern = @"(\{){0,1}[0-9a-fA-F]{8}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{12}(\}){0,1}";
        var sentence = string.Empty;
        var useGuid = Randomization.NextBool();

        Sa.ShouldNotThrowException(() => sentence = RandomPhrases.GenerateLoremSentence(useGuid: useGuid));

        var source = sentence.Split([' ', '.', '?', '!', ' ', ';', ':', ','], StringSplitOptions.RemoveEmptyEntries);
        var matchQuery = (from word in source select word).ToList();
        var actual = matchQuery.Count;
        var testStep = $"because the phrase \"{sentence}\" has {actual} words and was expected to have between {minWords} and {maxWords} words";

        Sa.ShouldBeInRange(actual, minWords, maxWords, testStep);

        if (!useGuid)
        {
            return;
        }

        var guidMatch = GeneralExtensions.RegExGenerator(pattern, RegexOptions.IgnoreCase).Match(matchQuery.First());

        Sa.ShouldBeTrue(guidMatch.Success, "because the sentence was also expected to include a GUID");
    }

    [TestMethod, Description("Can generate a random Latin phrase")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.RandomPhrases, TestTrait.Selenium, TestTrait.PR)]
    public void GetRandomLatinPhrase()
    {
        var actual = string.Empty;

        Sa.ShouldNotThrowException(() => actual = RandomPhrases.GetRandomLatinPhrase());
        Sa.ShouldBeOfType(actual, typeof(string));
        Sa.ShouldBeGreaterThanOrEqualTo(actual.Length, 5);
    }
}