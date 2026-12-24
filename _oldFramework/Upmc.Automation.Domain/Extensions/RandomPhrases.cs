// ReSharper disable StringLiteralTypo
// ReSharper disable IdentifierTypo

namespace Upmc.Automation.Domain.Extensions;

using Lorem = LoremNET.Lorem;

/// <summary>
/// random phrase generation methods
/// </summary>
public static class RandomPhrases
{
    /// <summary>
    /// Generates a Lorem paragraph of specified number of words and sentences
    /// </summary>
    /// <param name="minWords"></param>
    /// <param name="maxWords"></param>
    /// <param name="minNumSentences"></param>
    /// <param name="maxNumSentences"></param>
    /// <returns><see cref="string"/></returns>
    public static string GenerateLoremParagraph(
        int minWords = 5,
        int maxWords = 8,
        int minNumSentences = 4,
        int maxNumSentences = 8) => Lorem.Paragraph(minWords, maxWords, minNumSentences, maxNumSentences);

    /// <summary>
    /// Generates a collection of Lorem paragraphs of specified number of words and sentences
    /// </summary>
    /// <param name="minNumberOfWords"></param>
    /// <param name="maxNumberOfWords"></param>
    /// <param name="minNumberOfSentences"></param>
    /// <param name="maxNumberOfSentences"></param>
    /// <param name="minNumberOfParagraphs"></param>
    /// <param name="maxNumberOfParagraphs"></param>
    /// <returns>An <see cref="IList"/> collection of the generated paragraphs</returns>
    public static IEnumerable<string> GenerateLoremParagraphs(
        int minNumberOfWords = 7,
        int maxNumberOfWords = 9,
        int minNumberOfSentences = 4,
        int maxNumberOfSentences = 5,
        int minNumberOfParagraphs = 1,
        int maxNumberOfParagraphs = 3) => [.. Lorem.Paragraphs(minNumberOfWords, maxNumberOfWords, minNumberOfSentences, maxNumberOfSentences, minNumberOfParagraphs, maxNumberOfParagraphs)];

    /// <summary>
    /// Uses Lorem.Words method to generate a random phrase containing the specified range of words
    /// </summary>
    /// <param name="minWords"></param>
    /// <param name="maxWords"></param>
    /// <param name="upperCaseFirstLetter"></param>
    /// <param name="includePunctuation"></param>
    /// <returns><see cref="string"/></returns>
    public static string GenerateLoremPhrase(
        int minWords = 8,
        int maxWords = 40,
        bool upperCaseFirstLetter = true,
        bool includePunctuation = true) => Lorem.Words(minWords, maxWords, upperCaseFirstLetter, includePunctuation);

    /// <summary>
    /// Uses Lorem.Words method to generate a sentence containing the specified range of words
    /// </summary>
    /// <param name="minWords"></param>
    /// <param name="maxWords"></param>
    /// <param name="useGuid"></param>
    /// <returns><see cref="string"/></returns>
    public static string GenerateLoremSentence(int minWords = 8, int maxWords = 40, bool useGuid = true)
    {
        var sentence = Lorem.Sentence(minWords, maxWords);

        return useGuid
            ? $"{GeneralExtensions.GetNewGuidAsString()} {sentence}"
            : sentence;
    }

    /// <summary>
    /// Picks a raGenerate a sentence containing the specified range of words
    /// </summary>
    /// <param name="length"></param>
    /// <returns><see cref="string"/></returns>
    public static string GetRandomLatinPhrase(int? length = null)
    {
        return true switch
        {
            { } when length is null or 0 => $"{CollectionsData.LatinPhases.PickRandomValue()} {GeneralExtensions.GetNewGuidAsString()}",
            _ => CollectionsData.LatinPhases.Where(phrase => phrase.Length <= length).PickRandomValue()
        };
    }
}