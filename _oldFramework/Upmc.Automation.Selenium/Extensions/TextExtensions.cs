namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// text extension methods
/// </summary>
public static class TextExtensions
{
    extension(string text)
    {
        /// <summary>
        /// Removes characters such as carriage returns, new lines, and tabs from a delimited string 
        /// </summary>
        /// <param name="splitOptions"></param>
        /// <returns></returns>
        public IEnumerable<string> EnumerateDelimitedText(
            StringSplitOptions splitOptions = StringSplitOptions.None
        )
        {
            var startsWith = text.StartsWith("\t\t", StringComparison.Ordinal);
            var rawText = startsWith
                ? GeneralExtensions.RegExGenerator(Regex.Escape("\t")).Replace(text, "", 1)
                : text;
            var result = GeneralExtensions
                .RegExGenerator(@"(?:^\s|\r|\n|▼)")
                .Replace(rawText, "")
                .Split(["\t"], splitOptions)
                .ToList();
            return result;
        }

        /// <summary>
        /// Removes characters such as carriage returns, new lines, and tabs from a delimited string 
        /// </summary>
        /// <param name="splitOptions"></param>
        /// <returns></returns>
        public IEnumerable<string> EnumerateGridRowText(
            StringSplitOptions splitOptions = StringSplitOptions.RemoveEmptyEntries)
        {
            var startsWith = text.StartsWith("\t\t", StringComparison.Ordinal);
            var rawText = (startsWith
                ? GeneralExtensions.RegExGenerator(Regex.Escape("\t")).Replace(text, "", 1)
                : text);

            return [.. GeneralExtensions
            .RegExGenerator(@"^\s")
            .Replace(rawText.Replace("\r\n", ""), "")
            .Split(["\t"], splitOptions)];
        }
    }

    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Finds regular expression pattern matches in the specified string returns the matches
        /// </summary>
        /// <param name="value"></param>
        /// <param name="pattern"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public IList<Match> FindMatch(
            string value,
            string pattern = "(?<result>.+)$",
            RegexOptions options = RegexOptions.IgnoreCase)
        {
            var result = new List<Match>();
            var r = new Regex(pattern, options); // Instantiate the regular expression object.
            var m = r.Match(value);  // Match the regular expression pattern against a text string.
            var matchCount = 0;

            while (m.Success)
            {
                seleniumBase.WriteEvent(LogEventType.Information, $"Match {++matchCount}");
                for (var i = 1; i <= 2; i++)
                {
                    var g = m.Groups[i];
                    var cc = g.Captures;

                    foreach (var (item, index) in cc.WithIndex())
                    {
                        seleniumBase.WriteEvent(LogEventType.Information, $"Capture[{index}]: {item}");
                    }
                }

                result.Add(m);
                m = m.NextMatch();
            }

            return result;
        }
    }
}