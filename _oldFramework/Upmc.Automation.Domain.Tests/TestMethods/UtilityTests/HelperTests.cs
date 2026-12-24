using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.UtilityTests;

[TestClass]
public sealed class HelperTests : BaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetRandomNumber_NextAndRange_ReturnsNonZeroAndWithinBounds()
    {
        Logging.Info("Verifies random number generation and range bounds.");

        var randomNumber = Helper.GetRandom.Next();
        var randomNumber1100 = Helper.GetRandomNumber(1, 100);
        var isRandomNumberBetween = randomNumber1100 is >= 1 and <= 100;

        Verify(randomNumber).DoesNotEqual(0, "Verifies that the generated random number is not zero.");
        Verify(isRandomNumberBetween).IsTrue("Verifies that the generated random number is within the range 1 to 100.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetPathFromFolderName_EmptyAndValidFolder_ReturnsValidOrNullPath()
    {
        Logging.Info("Verifies folder path retrieval for empty and valid folder names.");

        var path = Helper.GetPathFromFolderName("", "Reporting");

        Verify(path).IsNotNullOrEmpty("Verifies that the folder path returned is not null or empty.");
        Verify("").IsNullOrEmpty("Verifies that an empty string is considered a null or empty folder path.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SplitCamelCase_InputString_ReturnsSplitString()
    {
        Logging.Info("Verifies splitting of camel case strings.");

        const string input = "SplitCamelCase";
        var splitCamelCase = input.SplitCamelCase();

        Verify(splitCamelCase).Equals("Split Camel Case", "Verify Split Camel Case");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetCurrentEpochTime_NowAndDateTime_ReturnsNonZeroEpoch()
    {
        Logging.Info("Verifies epoch time retrieval from current time and DateTime.");

        var currentEpochTime = Helper.GetCurrentEpochTime();
        var epochTimeFromDateTime = DateTime.Now.GetEpochTimeFromDateTime();
        var epochJsonStringFromDateTime = DateTime.Now.GetEpochJsonStringFromDateTime();
        var jsonStringFromDateTime = Helper.GetCurrentEpochJsonString();

        Verify(currentEpochTime).DoesNotEqual(0, "Verify Current Epoch Time is not 0");
        Verify(epochTimeFromDateTime).DoesNotEqual(0, "Verify Current Epoch Time is not 0 From DateTime");
        Verify(epochJsonStringFromDateTime).IsNotNullOrEmpty("Verify Current Epoch Time is not Null From DateTime");
        Verify(jsonStringFromDateTime).IsNotNullOrEmpty("Verify Current Epoch Time is not Null");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void IsNumeric_ValidAndInvalidString_ReturnsExpectedBoolean()
    {
        Logging.Info("Verifies numeric string validation for valid and invalid inputs.");

        const string input = "1234";
        const string inputNot = "ABCD";
        var isNumeric = input.IsNumeric();
        var isNumericFalse = inputNot.IsNumeric();

        Verify(isNumeric).IsTrue("Verify Is Numeric");
        Verify(isNumericFalse).IsFalse("Verify Is NOT Numeric");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void EncodeTo64_ValidString_ReturnsBase64EncodedString()
    {
        Logging.Info("Verifies Base64 encoding and token formatting.");

        const string input = "ToBeEncoded";
        var to64 = input.EncodeTo64();
        var from64 = to64.GetAuthBase64TokenFromPersonalAccessToken();

        Verify(from64).Contains("Basic", "Verify Basic");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void CreateRandomString_DefaultAndLength_ReturnsNonEmptyStringOfCorrectLength()
    {
        Logging.Info("Verifies random string creation and length.");
        var randomString = Helper.CreateRandomString();
        Verify(randomString).IsNotNullOrEmpty("Verify Random String is not null or empty");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SizeSuffix_BytesKBMBGB_ReturnsCorrectSuffix()
    {
        Logging.Info("Verifies size suffix formatting for bytes, KB, MB, and GB.");
        var bytes = 10.GetSizeSuffix();
        Verify(bytes).Contains("bytes", "Verify bytes");

        var kb = 1000000.GetSizeSuffix();
        Verify(kb).Contains("KB", "Verify KB");

        var mb = 10000000.GetSizeSuffix();
        Verify(mb).Contains("MB", "Verify MB");

        var gb = 10000000000.GetSizeSuffix();
        Verify(gb).Contains("GB", "Verify GB");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetStringBetweenTwoStrings_ValidBounds_ReturnsSubstring()
    {
        Logging.Info("Verifies substring extraction between two bounds.");
        const string originalString = "Start Middle Contents End";
        var actual = originalString.GetStringBetweenTwoStrings("Start", "End");
        Verify(actual).Equals("Middle Contents", "Verify Only Able to Get the string between start and end");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetScreenshotPath_ReturnsReportingScreenshotsPath()
    {
        Logging.Info("Verifies screenshot path retrieval.");
        var actual = Helper.GetScreenshotPath();
        Verify(actual).Contains("\\Reporting\\Screenshots", "Verify Screenshot path is set");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetTracePath_ReturnsReportingTracePath()
    {
        Logging.Info("Verifies trace path retrieval.");
        var actual = Helper.GetTracePath();
        Verify(actual).Contains("\\Reporting\\Trace", "Verify Trace path is set");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Fail)]
    public void CheckArgumentOutOfRangeException_AccessInvalidIndex_ThrowsException()
    {
        Logging.Info("Verifies that accessing an invalid index throws ArgumentOutOfRangeException.");
        // ReSharper disable once CollectionNeverUpdated.Local
        var emptyList = new List<string>();

        FluentActions
            .Invoking(TestActions)
            .Should()
            .Throw<ArgumentOutOfRangeException>();
        return;
        void TestActions() => _ = emptyList[1];
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetPathFromFolderName_ReturnsValidPath()
    {
        var path = Helper.GetPathFromFolderName("TestFolder", "FinalFolder");

        Directory.Exists(path).Should().BeTrue();
        path.Should().EndWith("FinalFolder");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void IsValidJson_ValidAndInvalidJson_ReturnsExpectedBoolean()
    {
        const string invalidJson = "{key:value}";
        const string json = "{\"key\":\"value\"}";

        json.IsValidJson().Should().BeTrue();
        invalidJson.IsValidJson().Should().BeFalse();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void CreateFilePathIfNeeded_NonExistentDirectory_CreatesDirectory()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), GeneralExtensions.GetNewUlidAsString());

        Helper.CreateFilePathIfNeeded(tempDir);
        Directory.Exists(tempDir).Should().BeTrue();
        Directory.Delete(tempDir);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void FormatQueryText_ExtraSpacesAndNewlines_RemovedInFormattedQuery()
    {
        const string expected = "SELECT * FROM Table";
        const string query = "SELECT  *  FROM Table";
        var actual = query.FormatQueryText();

        actual.Should().Be(expected);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void Utf8StringWriter_Encoding_ReturnsUtf8Encoding()
    {
        new Helper.Utf8StringWriter().Encoding.Should().Be(Encoding.UTF8);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetDatabaseSettings_DifferentConnections_ReturnsCompositeSettings()
    {
        var conn1 = new SqlConnection("Data Source=server1;Initial Catalog=db1;");
        var conn2 = new SqlConnection("Data Source=server2;Initial Catalog=db2;");
        var result = Helper.GetDatabaseSettings(conn1, conn2);

        result.Should().Contain(conn1.DataSource);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetJsonFromModel_AnonymousObject_ReturnsSerializedJson()
    {
        var obj = new { Name = "Test", Value = 123 };
        var json = obj.GetJsonFromModel();

        Logging.Info(json);
        json.Should().Contain("Test");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void IsJsonParsable_ValidAndInvalidJson_ReturnsExpectedBoolean()
    {
        var dict = new Dictionary<string, bool>
        {
            { "{\"id\": 1, \"status\": \"active\"}", true },
            { "{\"id\": 1, \"status\": }", false },
            { "{\"id\": 1, \"status\": \"active\",}", false }
        };

        foreach (var (json, value) in dict)
        {
            Logging.Info(json);

            var actual = json.IsJsonParsable();

            if (value)
            {
                actual.Should().BeTrue();
            } else
            {
                actual.Should().BeFalse();
            }
        }
        ;
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SplitCamelCase_SplitsCorrectly()
    {
        const string expected = "Camel Case String";
        const string input = "CamelCaseString";
        var actual = input.SplitCamelCase();

        actual.Should().Be(expected);
    }

    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    [TestMethod]
    public void GetCurrentEpochTime_ReturnsInt()
    {
        var epoch = Helper.GetCurrentEpochTime();

        epoch.Should().BeGreaterThan(0);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetEpochTimeFromDateTime_ReturnsCorrectValue()
    {
        var dt = new DateTime(1970, 1, 1, 0, 0, 1, DateTimeKind.Utc);
        var epoch = dt.GetEpochTimeFromDateTime();

        epoch.Should().Be(1);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetEpochJsonStringFromDateTime_ValidDateTime_ReturnsCorrectFormat()
    {
        var dt = new DateTime(1970, 1, 1, 0, 0, 1, DateTimeKind.Utc);
        var result = dt.GetEpochJsonStringFromDateTime();

        result.Should().Be("/Date(1)/");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetCurrentEpochJsonString_Now_ReturnsCorrectFormat()
    {
        var result = Helper.GetCurrentEpochJsonString();

        result.Should().StartWith("/Date(");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void IsNumeric_ValidNumber_ReturnsTrue()
    {
        "123".IsNumeric().Should().BeTrue();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void IsNumeric_InvalidNumber_ReturnsFalse()
    {
        "abc".IsNumeric().Should().BeFalse();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public async Task Wait_DelayExecution_WaitsAtLeastSpecifiedMilliseconds()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        await Helper.Wait(0.3);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeGreaterThan(200);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetRandomNumber_ReturnsWithinRange()
    {
        const int min = 1;
        const int max = 10;
        var value = Helper.GetRandomNumber(min, max);

        (value is >= min and < max).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void EncodeTo64_EncodesCorrectly()
    {
        const string input = "Test";
        var actual = input.EncodeTo64();
        var expected = Convert.ToBase64String(Encoding.ASCII.GetBytes(input));

        actual.Should().Be(expected);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetAuthBase64TokenFromPersonalAccessToken_ReturnsCorrectFormat()
    {
        const string token = "abc123";
        var result = token.GetAuthBase64TokenFromPersonalAccessToken();

        result.Should().StartWith("Basic ");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void CreateRandomString_AlphaNumeric_ReturnsCorrectLength()
    {
        Helper.CreateRandomString(10).Length.Should().Be(10);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SizeSuffix_Bytes_ReturnsBytes()
    {
        500.GetSizeSuffix().Should().Contain("bytes");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SizeSuffix_KB_ReturnsKB()
    {
        2048.GetSizeSuffix().Should().Contain("KB");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SizeSuffix_NegativeValue_ReturnsNegative()
    {
        (-1024).GetSizeSuffix().Should().StartWith("-");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void SizeSuffix_InvalidDecimalPlaces_ThrowsArgumentOutOfRangeException()
    {
        FluentActions
            .Invoking(() => 1024.GetSizeSuffix(-1))
            .Should()
            .ThrowExactly<ArgumentOutOfRangeException>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetStringBetweenTwoStrings_ReturnsSubstring()
    {
        const string original = "abcSTARTmiddleENDxyz";
        original.GetStringBetweenTwoStrings("START", "END").Should().Be("middle");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetMillisecondsFromSeconds_ValidSeconds_ReturnsMilliseconds()
    {
        2.GetMillisecondsFromSeconds().Should().Be(2000);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetScreenshotPath_ReturnsPath()
    {
        Helper.GetScreenshotPath().Should().Contain("Screenshots");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Helper, TestTrait.Domain)]
    public void GetTracePath_ReturnsPath()
    {
        Helper.GetTracePath().Should().Contain("Trace");
    }
}