using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;

namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for <see cref="string"/> to support JSON validation, deserialization, formatting, encoding, and utility operations.
/// </summary>
public static class StringExtensions
{
    /// <param name="s"></param>
    extension(string s)
    {
        /// <summary>
        /// Uses IndexOf string extension method in concert with the <paramref name="comparison">StringComparison</paramref>/>
        /// method to determine if the specified string contains the specified <paramref name="value"/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsValue(
            string value,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase) => s.Contains(value, comparison);

        /// <summary>
        /// Converts the specified string to title case by setting the first letter of each word to an uppercase
        /// </summary>
        /// <returns>A <see cref="String"/> value</returns>
        public string ConvertToTitleCase() => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);

        /// <summary>
        /// Deserializes the JSON string into an object of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the JSON string into.</typeparam>
        /// <returns>An object of type <typeparamref name="T"/> deserialized from the JSON string.</returns>
        public T DeserializeObject<T>() => JsonConvert.DeserializeObject<T>(s);

        /// <summary>
        /// Uses IndexOf string extension method in concert with the <paramref name="comparison">StringComparison</paramref>/>
        /// method to determine if the <paramref name="s"/> string contains the specified <paramref name="value"/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool DoesNotContainValue(
            string value,
            StringComparison comparison = StringComparison.InvariantCultureIgnoreCase) => s.IndexOf(value, comparison) < 0;

        /// <summary>
        /// Determines whether the <paramref name="s"/> string contains the <paramref name="value"/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool DoesNotHaveValue(
            string value,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase) => s.IsNullOrEmpty() || !s.Contains(value, comparison);

        /// <summary>
        /// Encodes a given string into a Base64 format.
        /// </summary>
        /// <returns>The Base64 encoded string.</returns>
        public string EncodeTo64() => Convert.ToBase64String(Encoding.ASCII.GetBytes(s));

        /// <summary>
        /// Sets the first letter of <paramref name="s"/> to upper case
        /// </summary>
        /// <returns></returns>
        public string FirstLetterToUpper() => true switch
        {
            { } when s.IsNullOrEmpty() => string.Empty,
            { } when s.Length is 1 => s.ToUpper(),
            _ => char.ToUpper(s[0]) + s[1..]
        };

        /// <summary>
        /// Uses a Regular Expression to set the first letter of <paramref name="s"/> to upper case
        /// </summary>
        /// <returns></returns>
        public string FirstLetterToUpperRegex() => true switch
        {
            { } when s.IsNullOrEmpty() => string.Empty,
            { } when s.Length is 1 => s.ToUpper(),
            _ => GeneralExtensions.RegExGenerator("^[a-z]").Replace(s, c => c.Value.ToUpper())
        };

        /// <summary>
        /// Formats a SQL query string by removing extra spaces and replacing newlines with spaces.
        /// </summary>
        /// <returns>A formatted SQL query string with reduced whitespace.</returns>
        public string FormatQueryText()
        {
            // Define a regex pattern to match multiple consecutive spaces.
            var regex = GeneralExtensions.RegExGenerator("[ ]{2,}");

            // Replace newline characters with spaces to make the query single-line.
            s = s.Replace(Environment.NewLine, " ");
            // Replace multiple spaces with a single space for better query readability
            // and return the formatted query string.
            return regex.Replace(s, " ");
        }

        /// <summary>
        /// Redacts sensitive password, client secret, and pw query parameter values.
        /// </summary>
        /// <returns>The string with sensitive query parameter values replaced by a redaction marker.</returns>
        public string RedactSensitiveQueryParameters() =>
            Regex.Replace(s, @"([?&](?:password|client_secret|pw)=)[^&#]*", "$1*****", RegexOptions.IgnoreCase);

        /// <summary>
        /// Generates a Basic authentication token from a personal access token.
        /// Encodes the token using Base64 format.
        /// </summary>
        /// <returns>The Basic authentication token in Base64 format.</returns>
        public string GetAuthBase64TokenFromPersonalAccessToken()
        {
            var value = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{s}"));
            return $"Basic {value}";
        }

        /// <summary>
        /// Retrieves the enum value that matches the given description.
        /// Throws a <see cref="TestException"/> if no matching description is found.
        /// </summary>
        /// <typeparam name="T">The enum type.</typeparam>
        /// <returns>The enum value corresponding to the provided description.</returns>
        /// <exception cref="TestException">Thrown if the description is not found in the enum.</exception>
        public T GetEnumValueFromDescription<T>()
        {
            var fields = typeof(T).GetFields(); // Get all fields of the enum type.

            foreach (var f in fields)
            {
                var args = f.GetCustomAttributesData().Count > 0 ? f.GetCustomAttributesData()[0].ConstructorArguments[0].Value!.ToString() : null;
                // Retrieve the description from custom attributes if available.

                if (args != null && args.Equals(s))
                {
                    return (T)Enum.Parse(typeof(T), f.Name); // Return the enum value matching the description.
                }
            }
            throw new TestException($"Description '{s}' not found in provided Enum"); // Custom exception if description is not found.
        }

        /// <summary>
        /// Deserializes the JSON string into an object of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the JSON string into.</typeparam>
        /// <returns>An object of type <typeparamref name="T"/> deserialized from the JSON string.</returns>
        public T GetModelFromJson<T>() => s.DeserializeObject<T>();

        /// <summary>
        /// Extracts a substring between two given strings.
        /// </summary>
        /// <param name="start">The starting delimiter string.</param>
        /// <param name="end">The ending delimiter string.</param>
        /// <returns>The substring found between the start and end strings.</returns>
        public string GetStringBetweenTwoStrings(string start, string end)
        {
            // Find the index of the start string and add its length
            var startIndex = s.IndexOf(start, StringComparison.Ordinal) + start.Length;
            // Find the index of the end string
            var endIndex = s.LastIndexOf(end, StringComparison.Ordinal);

            // Extract the substring between the start and end indices
            return s[startIndex..endIndex];
        }

        /// <summary>
        /// Uses StringComparison to determine if the <paramref name="s"/> string contains
        /// an instance of the <paramref name="value"/> string
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public bool HasValue(
            string value,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase) => !s.IsNullOrEmpty() && s.Contains(value, comparison);

        /// <summary>
        /// Checks if the provided string is a valid JSON format.
        /// Returns true if the string can be successfully parsed, otherwise false.
        /// </summary>
        /// <returns>True if the string is parsable as JSON; otherwise, false.</returns>
        public bool IsJsonParsable()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(s))
                {
                    return false;
                }

                using var jsonDoc = JsonDocument.Parse(s);
                return true;
            } catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a given string represents a numeric value.
        /// Returns true if the string can be parsed as an integer.
        /// </summary>
        /// <returns>True if the string is numeric; otherwise, false.</returns>
        public bool IsNumeric() => int.TryParse(s, out _);

        /// <summary>
        /// Checks if a given string is a valid JSON format.
        /// </summary>
        /// <returns>True if the string is valid JSON; otherwise, false.</returns>
        public bool IsValidJson()
        {
            if (s.IsNullOrEmpty())
            {
                return false;
            }

            s = s.Trim();

            if ((!s.StartsWith('{') || !s.EndsWith('}')) && (!s.StartsWith('[') || !s.EndsWith(']')))
            {
                return false;
            }

            try
            {
                var jToken = JToken.Parse(s);

                TestLogs.Log.Write(jToken.ToString());
                return true;
            } catch (JsonReaderException jex)
            {
                TestLogs.Log.WriteLine(jex.Message);
                return false;
            } catch (Exception ex)
            {
                TestLogs.Log.WriteLine(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Use a regular expression to remove whiteSpace from the string <paramref name="s"/>
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="replacement"></param>
        /// <returns>A static string of characters</returns>
        public string NormalizeValue(
            string pattern = @"^[^=]*=\s*([0-9\.]*).*$",
            string replacement = "") => Regex.Replace(s, pattern, replacement);

        /// <summary>
        /// Removes white spaces from the specified <paramref name="s"/> string
        /// </summary>
        /// <returns>A static string of characters</returns>
        public string RemoveSpaces() => new([.. s.ToCharArray().Where(c => !char.IsWhiteSpace(c))]);

        /// <summary>
        /// Uses a regular expression to replace new line characters in the <paramref name="s"/> string
        /// </summary>
        /// <returns>A static string of characters</returns>
        public string ReplaceNewLineCharacters() => s.IsNullOrEmpty()
            ? s
            : s.ReplaceLineEndings("\n");

        /// <summary>
        /// Uses a regular expression to replace hidden/non-printable characters in the <paramref name="s"/> string
        /// </summary>
        /// <returns>A static string of characters</returns>
        public string ReplaceHiddenCharacters() => GeneralExtensions.RegExGenerator(@"[^\w\.@-]").Replace(s, " ");

        /// <summary>
        /// Safely extracts a substring from the given string, handling null or empty strings and out-of-range indices.
        /// </summary>
        /// <param name="startIndex">The zero-based starting character position of a substring in this instance.</param>
        /// <param name="length">The number of characters in the substring.</param>
        /// <returns></returns>
        public string SafeSubstring(int startIndex, int length)
        {
            if (s.IsNullOrEmpty() || length <= 0)
            {
                return string.Empty;
            }

            if (startIndex < 0)
            {
                startIndex = 0;
            }

            if (s.Length >= (startIndex + length))
            {
                return s.Substring(startIndex, length);
            }

            return s.Length > startIndex ? s[startIndex..] : string.Empty;
        }

        /// <summary>
        /// Splits delimited string of text in a collection of string
        /// </summary>
        /// <param name="delimiters"></param>
        /// <param name="splitOption"></param>
        /// <returns>A collection of static string of characters</returns>
        public List<string> SplitDelimitedText(
            string[] delimiters = null,
            StringSplitOptions splitOption = StringSplitOptions.RemoveEmptyEntries)
        {
            delimiters ??= [@"\r\n"];
            return [.. s.Split(delimiters, splitOption).ToList()];
        }

        /// <summary>
        /// Checks whether a Unicode character can be categorized as an uppercase letter
        /// </summary>
        /// <returns>A boolean (<see langword="true"/> or <see langword="false"/>) value</returns>
        public bool StartsWithUpper() => (!string.IsNullOrWhiteSpace(s)) && char.IsUpper(s[0]);

        /// <summary>
        /// Converts a camel case string into a spaced format.
        /// Example: "CamelCaseString" becomes "Camel Case String".
        /// </summary>
        /// <returns>The spaced string.</returns>
        public string SplitCamelCase() => GeneralExtensions
            .RegExGenerator("([A-Z])", RegexOptions.Compiled)
            .Replace(s, " $1").Trim();

        /// <summary>
        /// Converts a string representation to a boolean value
        /// </summary>
        /// <param name="defaultValue"></param>
        /// <returns>A boolean (<see langword="true"/> or <see langword="false"/>) value</returns>
        public bool StringToBoolean(bool defaultValue = false)
        {
            var listOfFalseStringValues = new[] { "0", "false", "off", "no" };
            var listOfTrueStringValues = new[] { "true", "on", "yes" };

            return true switch
            {
                { } when s.IsNullOrEmpty() => defaultValue,
                { } when listOfFalseStringValues.Contains(s, StringComparer.OrdinalIgnoreCase) => false,
                { } when listOfTrueStringValues.Contains(s, StringComparer.OrdinalIgnoreCase) => true,
                _ => bool.TryParse(s, out _)
            };
        }

        /// <summary>
        /// Encodes the ASCII string <paramref name="s"/> into a sequence of bytes, then encodes the array of bytes
        /// to a base-64 encoded string
        /// </summary>
        /// <returns>A static string of characters</returns>
        public string ToBase64EncodedString() => Convert.ToBase64String(Encoding.ASCII.GetBytes(s));

        /// <summary>
        /// Converts a string to camel case format. It transforms the first character to lowercase if it is uppercase and is followed by another uppercase character or is the first character of the string. The method iterates through the characters of the string and applies this transformation accordingly, returning the modified string in camel case format.
        /// </summary>
        /// <returns></returns>
        public string ToCamelCase()
        {
            if (s.IsNullOrEmpty())
            {
                return s;
            }

            var len = s.Length;
            var newValue = new char[len];
            var firstPart = true;

            for (var i = 0; i < len; ++i)
            {
                var c0 = s[i];
                var c1 = i < len - 1 ? s[i + 1] : 'A';
                var c0IsUpper = c0 is >= 'A' and <= 'Z';
                var c1IsUpper = c1 is >= 'A' and <= 'Z';

                if (firstPart && c0IsUpper && (c1IsUpper || i == 0))
                {
                    c0 = (char)(c0 + LowerCaseOffset);
                } else
                {
                    firstPart = false;
                }

                newValue[i] = c0;
            }

            return new string(newValue);
        }

        /// <summary>
        /// Converts the base-64 encoded string to
        /// an array of 8-bit unsigned integers, then decodes that sequence
        /// of bytes into an ASCII string
        /// </summary>
        /// <returns>A static string of characters</returns>
        public string ToStringFromBase64EncodedString() => Encoding.ASCII.GetString(Convert.FromBase64String(s));

        /// <summary>
        /// Ensures the proper formatting of URL slashes.
        /// </summary>
        /// <returns>A properly formatted URL string.</returns>
        public string UpdateSlashes()
        {
            if (s.IsNullOrEmpty())
            {
                return s;
            }

            if (s.StartsWith('/'))
            {
                s = s.TrimStart('/');
            }

            s = s.Replace("://", "[temp]");
            s = s.Replace("//", "/");
            //This regex replaces any // or /// in the url with just /
            s = GeneralExtensions.RegExGenerator(@"\/+").Replace(s, "/");
            s = s.Replace("[temp]", "://");
            return s;
        }

        /// <summary>
        /// Extracts a substring from the specified string that is located between the given start and end
        /// delimiters, adjusting the result by the specified offset.
        /// </summary>
        /// <remarks>If the start or end delimiters are not found in the string, or if the calculated
        /// substring range is invalid, the method will either throw a <see cref="TestException"/> (if <paramref name="throwOnError"/> is true)
        /// or return an empty string and log the error to the console.</remarks>
        /// <param name="startString">The substring that marks the beginning of the value to extract. Cannot be null or empty.</param>
        /// <param name="endString">The substring that marks the end of the value to extract. Cannot be null or empty.</param>
        /// <param name="offset">The number of characters to subtract from the length of the extracted substring. Must be zero or positive.</param>
        /// <param name="throwOnError">If true, throws <see cref="TestException"/> on extraction failure. If false, logs error and returns empty string. Default is false.</param>
        /// <returns>A substring found between the specified start and end delimiters, with the length reduced by the specified
        /// offset. Returns empty string if extraction fails and <paramref name="throwOnError"/> is false.</returns>
        /// <example>
        /// <code>
        /// var html = "&lt;input name=\"token\" value=\"abc123\"/&gt;";
        /// var token = html.Between("value=\"", "\"", 0); // Returns "abc123"
        /// var missing = html.Between("notfound=\"", "\"", 0); // Returns "" (empty string)
        /// var throws = html.Between("notfound=\"", "\"", 0, throwOnError: true); // Throws TestException
        /// </code>
        /// </example>
        public string Between(string startString, string endString, int offset, bool throwOnError = false)
        {
            var startIndex = s.IndexOf(startString, StringComparison.Ordinal);

            if (startIndex == -1)
            {
                Console.WriteLine($"WARNING: Start string '{startString}' not found in response");
                Console.WriteLine($"Response preview (first 500 chars): {s[..Math.Min(500, s.Length)]}");
                return throwOnError
                    ? throw new TestException($"Start string '{startString}' not found in response")
                    : string.Empty;
            }

            var index1 = startIndex + startString.Length;
            var index2 = s.IndexOf(endString, index1, StringComparison.Ordinal);

            if (index2 == -1)
            {
                Console.WriteLine($"WARNING: End string '{endString}' not found after start string '{startString}'");
                Console.WriteLine($"Context after start: {s.Substring(index1, Math.Min(200, s.Length - index1))}");
                return throwOnError
                    ? throw new TestException($"End string '{endString}' not found after start string '{startString}'")
                    : string.Empty;
            }

            var length = index2 - index1 - offset;

            if (length >= 0)
            {
                return s.Substring(index1, length);
            }

            Console.WriteLine($"WARNING: Invalid extraction parameters");
            Console.WriteLine($"  Start string: '{startString}'");
            Console.WriteLine($"  End string: '{endString}'");
            Console.WriteLine($"  Start index: {index1}");
            Console.WriteLine($"  End index: {index2}");
            Console.WriteLine($"  Offset: {offset}");
            Console.WriteLine($"  Calculated length: {length} (must be >= 0)");
            Console.WriteLine($"  Extracted context: {s.Substring(startIndex, Math.Min(100, s.Length - startIndex))}");
            return throwOnError
                ? throw new TestException(
                    $"Invalid extraction: length ({length}) must be non-negative. Check offset ({offset}) and delimiter positions.")
                : string.Empty;
        }

        /// <summary>
        /// Asserts that the percentage change from <paramref name="before"/> to <paramref name="after"/>
        /// is within the specified acceptable threshold.
        /// 
        /// Pattern Demonstrated: Performance/memory assertion with structured logging
        ///   - The string receiver (s) provides a descriptive label for log output
        ///     Example: "JS Heap Memory".IsWithinAcceptablePercentage(before, after, 20)
        ///   - Distinguishes assertion failures from unexpected runtime errors via nested try/catch:
        ///       Inner catch (AssertFailedException): logs Fail — metric exceeded the limit
        ///       Outer catch (Exception):             logs Error — unexpected calculation failure
        /// 
        /// Assertion Logic:
        ///   PASS: percentageIncrease &lt; acceptablePercentage (metric is within limit)
        ///   FAIL: percentageIncrease &gt;= acceptablePercentage (metric exceeded limit)
        /// 
        /// Edge Cases:
        ///   - If before is 0, percentage calculation produces Infinity — treated as a failure
        ///   - Negative percentage (after &lt; before) means the metric improved — always passes
        /// 
        /// Example Usage:
        ///   "JS Heap Memory".IsWithinAcceptablePercentage(before: heapBefore, after: heapAfter, acceptablePercentage: 20);
        ///   // Pass log:  "JS Heap Memory | Before: 1,024,000 | After: 1,126,400 | Change: +10.00% | Limit: 20% | WITHIN RANGE"
        ///   // Fail log:  "JS Heap Memory | Before: 1,024,000 | After: 1,350,000 | Change: +31.84% | Limit: 20% | EXCEEDED LIMIT"
        /// </summary>
        /// <param name="before">The baseline value before the operation being measured.</param>
        /// <param name="after">The measured value after the operation.</param>
        /// <param name="acceptablePercentage">The maximum acceptable percentage increase (e.g., 20 for 20%).</param>
        public void IsWithinAcceptablePercentage(
            long before,
            long after,
            int acceptablePercentage)
        {
            // Build a base message upfront so the outer catch always has useful context,
            // even if the calculation itself throws before the full message is constructed
            var message = $"{s} | Before: {before:N0} | After: {after:N0} | Limit: {acceptablePercentage}%";
            try
            {
                var percentageDecimal = (Convert.ToDouble(after) - Convert.ToDouble(before)) / Math.Abs(Convert.ToDouble(before));
                var percentageIncreaseDouble = percentageDecimal * 100;

                // Rebuild with the calculated change now that values are available
                // Format: +10.00% / -5.00% / 0.00% for clear directional display
                message = $"{s} | Before: {before:N0} | After: {after:N0} | Change: {percentageDecimal:+0.00%;-0.00%;0.00%} | Limit: {acceptablePercentage}%";

                try
                {
                    // Assert that the actual percentage increase is LESS THAN the acceptable limit
                    // i.e. percentageIncreaseDouble < acceptablePercentage
                    Assert.IsLessThan(percentageIncreaseDouble, acceptablePercentage);
                    TestLogs.Log.Pass(message, $"{message} | WITHIN RANGE", true);
                } catch (AssertFailedException ex)
                {
                    var errorMessage = new ErrorMessage($"{message} | EXCEEDED LIMIT — {ex.Message}");
                    TestLogs.Log.Fail(message, errorMessage, true);
                }
            } catch (Exception e)
            {
                var errorMessage = new ErrorMessage(e);
                TestLogs.Log.Error(message, errorMessage, true);
            }
        }

        /// <summary>
        /// Gets the full file path for a given filename located in a specified folder under the "automation" directory.
        /// </summary>
        public string GetFilePath(string baseFolder, string folder)
        {
            var applicationPathGet = Helper.GetPathFromFolderName(baseFolder, folder);
            applicationPathGet += "\\" + s;
            return applicationPathGet;
        }
    }

    /// <param name="list"></param>
    extension(List<string> list)
    {
        /// <summary>
        /// Retrieves a random item from the provided list of strings.
        /// </summary>
        /// <returns>A randomly selected string from the list.</returns>
        public string GetRandomItemFromList()
        {
            var count = list.Count;
            return list[Helper.GetRandomNumber(0, count - 1)];
        }
    }

    /// <summary>
    /// Converts the specified integer to its English ordinal string representation (e.g., "1st", "2nd", "3rd").
    /// </summary>
    /// <remarks>This method handles special cases for numbers ending in 11, 12, or 13, which always use the
    /// "th" suffix.</remarks>
    /// <param name="num">The integer value to convert to an ordinal string.</param>
    /// <returns>A string containing the ordinal representation of the specified integer. If the value is less than or equal to
    /// zero, the number is returned as a string without an ordinal suffix.</returns>
    public static string AddOrdinal(this int num)
    {
        if (num <= 0)
        {
            return num.ToString();
        }

        return (num % 100) switch
        {
            11 or 12 or 13 => num + "th",
            _ => (num % 10) switch
            {
                1 => num + "st",
                2 => num + "nd",
                3 => num + "rd",
                _ => num + "th"
            }
        };
    }

    /// <summary>
    /// Use a regular expression to remove whiteSpace from the items in the <paramref name="values"/> collection
    /// </summary>
    /// <param name="values"></param>
    /// <param name="pattern"></param>
    /// <param name="replacement"></param>
    /// <returns>A list of static string of characters</returns>
    public static List<string> NormalizeValues(
        this IEnumerable<string> values,
        string pattern = @"\s+",
        string replacement = "") => [.. values.Select(x => Regex.Replace(x, pattern, replacement))];

    /// <summary>
    /// Formats a numeric value by padding with required offsets such as
    /// in calendar dates: 1/2/2023 => 01/02/2023
    /// </summary>
    /// <param name="value"></param>
    /// <param name="padLength"></param>
    /// <returns>A static string of characters</returns>
    public static string PadNumericValue(this int value, int padLength = 2)
    {
        var decimalLength = value.ToString("D").Length + padLength;
        return value.ToString("D" + decimalLength);
    }

    private const int LowerCaseOffset = 'a' - 'A';

    extension(Dictionary<string, string> headers)
    {
        /// <summary>
        /// Gets the value associated with the specified key from the dictionary.
        /// </summary>
        /// <param name="key">The key to search for in the dictionary.</param>
        /// <returns>The value associated with the key, or an empty string if the key is not found.</returns>
        /// <example>
        /// <code>
        /// var headers = new Dictionary&lt;string, string&gt; { ["x-request-id"] = "abc123" };
        /// var requestId = headers.GetValue("x-request-id"); // Returns "abc123"
        /// var missing = headers.GetValue("not-found"); // Returns ""
        /// </code>
        /// </example>
        public string GetValue(string key)
        {
            return headers.TryGetValue(key, out var value) ? value : string.Empty;
        }
    }

    extension(List<KeyValuePair<string, IEnumerable<string>>> headers)
    {
        /// <summary>
        /// Filters key-value pairs by a specified key and truncates each value at a specified substring.
        /// </summary>
        /// <remarks>
        /// This method is useful for extracting and processing header values such as cookies.
        /// Each value is truncated at the first occurrence of the <paramref name="truncateAt"/> substring,
        /// or the full value is used if the substring is not found.
        /// </remarks>
        /// <param name="filterKey">The key to filter by. Default is "Set-Cookie".</param>
        /// <param name="truncateAt">The substring at which to truncate each value. Default is "domain".</param>
        /// <returns>A list of truncated values for all matching keys. Returns an empty list if no matches are found.</returns>
        /// <example>
        /// <code>
        /// var headers = responseHeaders.ToList();
        /// var cookies = headers.FilterAndTruncateValues("Set-Cookie", "domain");
        /// var customValues = headers.FilterAndTruncateValues("X-Custom", "separator");
        /// </code>
        /// </example>
        public List<string> FilterAndTruncateValues(string filterKey = "Set-Cookie", string truncateAt = "domain")
        {
            var results = new List<string>();

            headers
                .Where(x => x.Key == filterKey)
                .ToList()
                .ForEach(header =>
                {
                    header
                        .Value
                        .ToList()
                        .ForEach(value =>
                        {
                            var truncateIndex = value.IndexOf(truncateAt, StringComparison.Ordinal);
                            var length = truncateIndex > 0 ? truncateIndex : value.Length;
                            results.Add(value[..length]);
                        });
                });

            return results;
        }
    }
}