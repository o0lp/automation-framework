#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class TextExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check that a string contains a substring")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ContainsValue()
    {
        var source = GeneralExtensions.GetNewGuidAsString();
        var expected = source.Split("-").PickRandom();
        var actual = source.ContainsValue(expected);
        var testStep = $"because the value \"{source}\" was expected to contain \"{expected}\"";

        Sa.ShouldBeTrue(actual, testStep);
    }

    [TestMethod, Description("Can convert the first letter of each word in a string to uppercase")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ConvertToTitleCase()
    {
        var phrase = RandomPhrases.GenerateLoremPhrase(4, 8, false, false);
        var titleCase = phrase.ConvertToTitleCase();
        var actual = titleCase.Equals(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(titleCase.ToLower()));

        Sa.ShouldBeTrue(actual, $"because the \"{phrase}\" was expected to be converted to title case \"{titleCase}\"");
    }

    [TestMethod, Description("Can check that a string does not contain a substring")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void DoesNotContainValue()
    {
        var source = GeneralExtensions.GetNewGuidAsString();
        var expected = Randomization.GenerateRandomAsciiCharacterString(5);
        var actual = source.DoesNotContainValue(expected);
        var testStep = $"because the actual value \"{source}\" was not expected to contain \"{expected}\"";

        Sa.ShouldBeTrue(actual, testStep);
    }

    [TestMethod, Description("Can check that a string does not have a substring")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void DoesNotHaveValue()
    {
        var source = GeneralExtensions.GetNewGuidAsString();
        var expected = Randomization.GenerateRandomAsciiCharacterString(5);
        var testStep = $"because the actual value \"{source}\" was not expected to have the value \"{expected}\"";
        var actual = source.DoesNotHaveValue("return");

        Sa.ShouldBeTrue(actual, testStep);
    }

    [TestMethod, Description("Can enumerate a string containing delimiting characters to a collection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void EnumerateDelimitedText()
    {
        var source = new StringBuilder()
            .Append("Overall, how would you rate your health?\nVery good\n\nHow physically ")
            .Append("active would you say your current are? Note: Physical activity includes ")
            .Append("exercise that gets you out of breath and can also include strength training ")
            .Append("and flexibility/stretching.\\nFairly active\\n\\nOver the past seven days...")
            .ToString();
        var actual = source.EnumerateDelimitedText().ToList();

        Sa.ShouldBeGreaterThanOrEqualTo(actual.Count, 1);
    }

    [TestMethod, Description("Can enumerate grid row text to a collection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void EnumerateGridRowText()
    {
        var gridModel = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Tables)
            .GetWebElement<DataTableGrid>(out var dataTableGrid, By.CssSelector("table#table_3"))
            .GetDataTableGridData<DataTablesUiModel>(dataTableGrid);
        var expected = gridModel.PickRandom().LastName;
        var testStep = $"because after enumerating the grid row test, the result was expected to contain \"{expected}\"";
        var actual = dataTableGrid.InnerText.EnumerateGridRowText().ToList();

        Sa.ShouldContainEquivalentOf(actual, expected, testStep);
    }

    [TestMethod, Description("Can use FindMatch extension method to match a substring or pattern in a string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FindMatch()
    {
        const string value = "One car red car blue car";
        const string pattern = @"(\w+)\s+(car)";
        var actual = this.FindMatch(value, pattern);

        Sa.ShouldNotBeNull(actual, $"because the actual value \"{actual}\" was expected to match the search patter \"{pattern}\" when applied to the original value \"{value}\"");
        foreach (var (m, i) in actual.WithIndex())
        {
            this.WriteEvent(LogEventType.Debug, $"Match {i}");

            for (var j = 1; j <= 2; j++)
            {
                var g = m.Groups[j];
                var cc = g.Captures;

                this.WriteEvent(LogEventType.Debug, $"Group{j}='{g}'");

                for (var k = 0; k < cc.Count; k++)
                {
                    var c = cc[k];
                    this.WriteEvent(LogEventType.Debug, $"Capture{k}='{c}', Position={c.Index}");
                }
            }
        }
    }

    [TestMethod, Description("Can use method to change first letter of string to upper case")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FirstLetterToUpper()
    {
        var loremPhrase = RandomPhrases.GenerateLoremPhrase(3, 4, false, false);
        var actual = loremPhrase.FirstLetterToUpper();

        Sa.ShouldBeTrue(char.IsUpper(actual[0]), $"because the first letter of the phrase \"{loremPhrase}\" was expected to be uppercase");
    }

    [TestMethod, Description("Can use method to change first letter of string to upper case")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FirstLetterToUpperRegex()
    {
        var loremPhrase = RandomPhrases.GenerateLoremPhrase(3, 4, false, false);
        var actual = loremPhrase.FirstLetterToUpperRegex();
        var expected = GeneralExtensions.RegExGenerator("^[a-z]").Replace(loremPhrase, c => c.Value.ToUpper());

        Sa.ShouldBe(actual, expected, $"because the first letter of the actual value \"{actual}\" was expected to be upper case like the expected value \"{expected}\"");
    }

    [TestMethod, Description("Can check that a string has a value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void HasValue()
    {
        var source = GeneralExtensions.GetNewGuidAsString();
        var expected = source.Split("-").PickRandom();
        var actual = source.HasValue(expected);
        var testStep = $"because the value \"{source}\" was expected to contain \"{expected}\"";

        Sa.ShouldBeTrue(actual, testStep);
    }

    [TestMethod, Description("Can remove whiteSpace from a string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void NormalizeValue()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var actual = $" {expected} ".NormalizeValue(pattern: @"\s+");

        Sa.ShouldBeEquivalentTo(actual, expected, $"because the normalized value \"{actual}\" was expected to be the same as \"{expected}\"");
    }

    [TestMethod, Description("Can remove whiteSpace from a collection of strings")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void NormalizeValues()
    {
        var expected = new List<string>();

        for (var i = 0; i < 3; i++)
        {
            expected.Add(GeneralExtensions.GetNewGuidAsString());
        }

        var source = expected.Select(x => $" {x} ").ToList();
        var actual = source.NormalizeValues();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can pad a string with a numeric value (i.e. 001)")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void PadNumericValue()
    {
        var iterator = Randomization.GetRandomIntWithinRange(1, 10);
        var browser = SeleniumBaseInstance.DriverType.Description();
        var actual = $"{browser}_{iterator.PadNumericValue()}.png";
        var expected = $"00{iterator}";

        Sa.ShouldContainEquivalentOf(actual, expected, $"because the actual value \"{actual}\" was expected to have the padded, numeric value \"{expected}\"");
    }

    [TestMethod, Description("Can remove spaces from a string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void RemoveSpaces()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var source = expected.Replace("-", "  -").PadLeft(10);
        var actual = source.RemoveSpaces();

        Sa.ShouldBeEquivalentTo(actual, expected, $"because the value \"{actual}\" was expected to be the same as \"{expected}\"");
    }

    [TestMethod, Description("Can replace hidden characters in a string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ReplaceHiddenCharacters()
    {
        const string expected = @"Reason\r\nea4d0c6f-17de-40ec-a3d6-db89116ff3b1";
        var actual = expected.ReplaceHiddenCharacters();

        Sa.ShouldNotBeEquivalentTo(actual, expected, $"because the actual value \"{actual}\" was not expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can replace newline characters in a string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ReplaceNewLineCharacters()
    {
        const string expected = "This is a line.\r\nThis is another line.";
        var actual = expected.ReplaceNewLineCharacters();

        Sa.ShouldNotBeEquivalentTo(actual, expected, $"because the actual value \"{actual}\" was not expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can split a string containing delimited text into a collection of string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void SplitDelimitedText()
    {
        const string source = @"Hello World! Here is some\n delimited text";
        var delimiters = new[] { @"\n" };
        var actual = source.SplitDelimitedText(delimiters);

        Sa.ShouldBe(actual.Count, 2);
    }

    [TestMethod, Description("Can check if the first character of the specified string, starts with an upper case character")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void StartsWithUpper()
    {
        var source = RandomPhrases.GenerateLoremPhrase(3, 5, false, false).FirstLetterToUpper();
        var actual = source.StartsWithUpper();

        Sa.ShouldBeTrue(source.StartsWithUpper(), $"because the first letter of the \"{actual}\" value was expected to be upper case");
    }

    [TestMethod, Description("Can convert a string representation to a boolean value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void StringToBoolean()
    {
        var values = new List<KeyValuePair<string, bool>>
        {
            new("0", false),
            new("true", true),
            new("false", false),
            new("off", false),
            new("no", false),
            new("yes", true),

        };

        foreach (var (key, value) in values)
        {
            key.StringToBoolean().Should().Be(value, $"because \"{key}\" was expected to be {value}");
        }
    }

    [TestMethod, Description("Can encode a string to a base64 representation")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ToBase64EncodedString()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var base64 = expected.ToBase64EncodedString();
        var buffer = new Span<byte>(new byte[base64.Length]);
        var result = Convert.TryFromBase64String(base64, buffer, out _);

        Sa.ShouldBeTrue(result);
    }

    [TestMethod, Description("Can convert a NameValueCollection to a query string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ToQueryString()
    {
        const string b2CLoginUrl = "login.upmchpdev.com";
        const string signOnPolicy = "b2c_1a_localsignin";
        const string tenantId = "c9d00c84-a71b-4f86-b504-b56ac68d8618";
        const string signOnUrl = $"https://{b2CLoginUrl}/{tenantId}/oauth2/v2.0/authorize";
        var nvc = new NameValueCollection
        {
            { "p", signOnPolicy }
        };
        var value = string.Empty;

        FluentActions.Invoking(() => value = nvc.ToQueryString())
            .Should()
            .NotThrow();

        var url = $"{signOnUrl}{value}";
        var success = Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out _);

        Sa.ShouldBeTrue(success, $"because the URL '{url}' is {(success ? "valid" : "invalid")}");
    }

    [TestMethod, Description("Can convert a NameValueCollection to a query string, appending the specified prefix")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ToQueryStringWithPrefix()
    {
        const string b2CLoginUrl = "login.upmchpdev.com";
        const string baseUrl = "https://bmtst.upmchp.com";
        const string clientId = "b0608caa-9435-4c0c-b94b-5ee2edae632b";
        const string codeChallenge = "HCCxGfS5BtIPq1UZ5NEDGyiFwO7UJU2h2STxADXIqY8";
        const string codeChallengeMethod = "S256";
        const string signOnPolicy = "b2c_1a_localsignin";
        const string tenantId = "c9d00c84-a71b-4f86-b504-b56ac68d8618";
        const string signOnUrl = $"https://{b2CLoginUrl}/{tenantId}/oauth2/v2.0/authorize";
        const string redirectUrl = $"{baseUrl}/auth/mobile-login-redirect";
        var nvc = new NameValueCollection
        {
            { "p", signOnPolicy },
            { "client_id", clientId },
            { "redirect_uri", redirectUrl },
            { "response_type", "code" },
            { "scope", "openid offline_access" },
            { "state", "846d6e0d22ce4b1c91d266a4b26910fc" },
            { "code_challenge", codeChallenge },
            { "code_challenge_method", codeChallengeMethod },
            { "response_mode", "query" }
        };
        var value = string.Empty;

        FluentActions.Invoking(() => value = nvc.ToQueryStringWithPrefix())
            .Should()
            .NotThrow();

        var url = $"{signOnUrl}{value}";
        var success = Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out _);

        Sa.ShouldBeTrue(success, $"because the URL '{url}' is {(success ? "valid" : "invalid")}");
    }

    [TestMethod, Description("Can decode a Base64 encoded string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ToStringFromBase64EncodedString()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var base64String = expected.ToBase64EncodedString();
        var actual = base64String.ToStringFromBase64EncodedString();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can write to the test log by calling the WriteEvent extension with the applicable LogEventType")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WriteEvent()
    {
        var logEventTypes = new List<KeyValuePair<LogEventType, string>>
        {
            new(LogEventType.Assertion, "Assertion"),
            new(LogEventType.AssertionFailed, "AssertionFailed"),
            new(LogEventType.Debug, "Debug"),
            new(LogEventType.Exception, "Exception"),
            new(LogEventType.Error, "Error"),
            new(LogEventType.Event, "Event"),
            new(LogEventType.Fatal, "Fatal"),
            new(LogEventType.Inconclusive, "Inconclusive"),
            new(LogEventType.Information, "Information"),
            new(LogEventType.ScreenShot, "ScreenShot"),
            new(LogEventType.TestStep, "TestStep"),
            new(LogEventType.Warning, "Warning")
        };

        foreach (var (logEventType, value) in logEventTypes)
        {
            FluentActions.Invoking(() => this.WriteEvent(logEventType, $"Should write a {value} to the test log"))
                .Should()
                .NotThrow("because the WriteLine extension method was not expected to cause an exception");
        }
    }
}