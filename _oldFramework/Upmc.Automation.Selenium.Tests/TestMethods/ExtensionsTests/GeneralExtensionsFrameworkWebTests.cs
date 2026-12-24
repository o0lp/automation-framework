using Microsoft.AspNetCore.WebUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.InputSim;
using Upmc.Automation.Selenium.InputSim.Resources.Natives;
using System.Collections;
using System.Drawing.Imaging;
using System.Net.Sockets;
using System.Numerics;
using System.Threading.Tasks;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class GeneralSeleniumExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check if collection contains any non-null elements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void AnyNotNull()
    {
        var condition = new Func<IWebDriver, bool>(d => d.GetElements<Hyperlink>(AvailablePagesLinksBy).AnyNotNull());
        var testStep = $"because the collection was expected to contain all hyperlinks located by \"{AvailablePagesLinksBy.Criteria}\"";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        FluentActions.Invoking(() => SeleniumBaseInstance.WaitFor(condition))
            .Should()
            .NotThrow<WebDriverTimeoutException>(testStep);
    }

    [TestMethod, Description("Can convert a Guid to the equivalent string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions)]
    public void ConvertEmptyGuidToString()
    {
        var guidToString = GeneralExtensions.GetNewGuid(true).ConvertGuidToString();
        var expected = typeof(string);
        var actual = guidToString.GetType().IsAssignableFrom(expected);

        Sa.ShouldBeTrue(actual, $"because \"{guidToString}\" was expected to be of type \"{expected.Name}\"");
        Sa.ShouldBeTrue(Guid.TryParse(guidToString, out _));
    }

    [TestMethod, Description("Can convert a Ulid to the equivalent string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions)]
    public void ConvertEmptyUlidToString()
    {
        var ulidToString = GeneralExtensions.GetNewUlid(true).ToString();
        var expected = typeof(string);
        var actual = ulidToString.GetType().IsAssignableFrom(expected);

        Sa.ShouldBeTrue(actual, $"because \"{ulidToString}\" was expected to be of type \"{expected.Name}\"");
        Sa.ShouldBeTrue(Ulid.TryParse(ulidToString, out _));
    }

    [TestMethod, Description("Can convert a Guid to the equivalent string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions)]
    public void ConvertGuidToString()
    {
        var guidToString = GeneralExtensions.GetNewGuid().ConvertGuidToString();
        var expected = typeof(string);
        var actual = guidToString.GetType().IsAssignableFrom(expected);

        Sa.ShouldBeTrue(actual, $"because \"{guidToString}\" was expected to be of type \"{expected.Name}\"");
        Sa.ShouldBeTrue(Guid.TryParse(guidToString, out _));
    }

    [TestMethod, Description("Can convert a Ulid to the equivalent string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions)]
    public void ConvertUlidToString()
    {
        var ulidToString = GeneralExtensions.GetNewUlid().ToString();
        var expected = typeof(string);
        var actual = ulidToString.GetType().IsAssignableFrom(expected);

        Sa.ShouldBeTrue(actual, $"because \"{ulidToString}\" was expected to be of type \"{expected.Name}\"");
        Sa.ShouldBeTrue(Ulid.TryParse(ulidToString, out _));
    }

    [TestMethod, Description("Can get an available TCP port")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void GetAvailablePort()
    {
        int? availablePort = null;

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrowAsync($"Connecting to the local host on port {availablePort} was expected to complete successfully.");
        return;
        async Task TestActions()
        {
            availablePort = GeneralExtensions.GetAvailablePort();
            using TcpClient client = new();
            await client.ConnectAsync("127.0.0.1", availablePort.Value, TestContext.CancellationToken);
        }
    }

    [TestMethod, Description("Can get the name of the current browser process by name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void GetBrowserProcessName()
    {
        var driverType = SeleniumSettings.SELENIUM_DRIVER_TYPE;
        var expected = driverType.Description();
        var processName = driverType.GetBrowserProcessName();
        var actual = processName.HasValue(expected);

        Sa.ShouldBeTrue(actual, $"because the name of the returned process was \"{processName}\" was expected to contain \"{expected}\"");
    }

    [TestMethod,
     Description("Can get a collection of child processes spawned by the EventFiringWebDriver during test execution")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void GetChildProcesses()
    {
        const string userNameOrPassword = "admin";
        var delay = MediumQuickTimeout;
        var hrefBy = By.LinkText("Digest Authentication");
        var parent = SeleniumBaseInstance.GetBrowserProcessByName();
        var initial = parent.GetChildProcesses().ToList().Count;
        var size = FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.THE_INTERNET_URL)
            .GetWebElement<Hyperlink>(out var link, hrefBy)
            .FindWebElement<ElementBase>(By.CssSelector("html > body"))
            .Size;
        var timeout = ShortTimeout;
        var xOffset = (float)size.Width / 2;
        var vector = new Vector2(xOffset, 100);

        Sa.ShouldNotThrowException(ClickLinkAction);
        TaskEx.WaitFor(Task, delay.TimeoutToInt(), timeout.TimeoutToInt()).AsTaskResultAsync();
        InputSim32.Keyboard.Sleep(MediumQuickTimeout.TimeoutToInt());
        InputSim32.Mouse.SetCursorPositionAbsolute(vector, true);

        for (var i = 0; i <= 2; i++)
        {
            switch (i)
            {
                case 0:
                    InputSim32.Keyboard.TextEntry(userNameOrPassword);
                    this.WriteEvent(LogEventType.Information, $"Entered username \"{userNameOrPassword}\"");
                    break;
                case 1:
                    InputSim32.Keyboard.TextEntry(userNameOrPassword);
                    this.WriteEvent(LogEventType.Information, $"Entered password \"{userNameOrPassword}\"");
                    break;
                case 2:
                    this.WriteEvent(LogEventType.Information, "Submitting credentials");
                    InputSim32.Keyboard.KeyPress(VirtualKeyShort.RETURN);
                    break;
            }

            InputSim32.Keyboard.KeyPress(VirtualKeyShort.TAB);
        }
        return;
        void ClickLinkAction()
        {
            WebDriver.Manage().Cookies.DeleteAllCookies();
            link.MoveToAndClickByOffset();
        }
        bool Task() => parent.GetChildProcesses().Count > initial;
    }

    [TestMethod, Description("Can get the name of the currently executing method")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void GetCurrentMethod()
    {
        var actual = GeneralExtensions.GetCurrentMethod()!;
        var expected = SeleniumBaseInstance.TestContext.TestName!;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a new Guid")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void GetNewGuid()
    {
        var values = new[]
        {
            Guid.Empty,
            GeneralExtensions.GetNewGuid()
        };

        foreach (var guid in values)
        {
            var actual = Guid.TryParse(guid.ToString("D"), out _);

            Sa.ShouldBeTrue(actual, $"because {guid} was expected to be a valid Guid");
        }
    }

    [TestMethod, Description("Can get a Guid as a string")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void GetNewGuidAsString()
    {
        var guid = GeneralExtensions.GetNewGuidAsString();

        Sa.ShouldBeAssignableTo<string>(guid);
        Sa.ShouldBeTrue(Guid.TryParse(guid, out _), $"because {guid} was expected to be a valid Guid");

    }

    [TestMethod, Description("Can determine whether a number is even")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void IsEven()
    {
        var kvp = new List<KeyValuePair<int, bool>>
        {
            new( 0, true ),
            new( 1, false ),
            new( 2, true ),
            new( 5, false ),
            new( 10, true )
        };

        foreach (var (value, expected) in kvp)
        {
            var actual = value.IsEven();
            Sa.ShouldBeTrue(actual.Equals(expected), $"because {value}.IsEven() was expected to be {expected}");
        }
    }

    [TestMethod, Description("Can determine whether a collection contains any elements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void IsNotEmpty()
    {
        var actual = new List<string>();

        Sa.ShouldBeFalse(actual.IsNotEmpty(), "because the collection was expected to be empty");
        actual.AddRange(["Geeks", "for", "Geeks"]);
        Sa.ShouldBeTrue(actual.IsNotEmpty(), "because the collection was not expected to be empty");
    }

    [TestMethod, Description("Can determine whether a number is odd")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void IsOdd()
    {
        var kvp = new List<KeyValuePair<int, bool>>
        {
            new( 1, true ),
            new( 2, false ),
            new( 5, true ),
            new( 8, false),
            new( 10, false ),
            new( 11, true ),
            new( 13, true ),
            new( 18, false )
        };

        foreach (var (value, expected) in kvp)
        {
            var actual = value.IsOdd();
            Sa.ShouldBeTrue(actual.Equals(expected), $"because {value}.IsOdd() was expected to be {expected}");
        }
    }

    [TestMethod, Description("Can encode a bitmap to a Base64String")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ImageToBase64String()
    {
        const int width = 500;
        const int height = 300;
        var image = new Bitmap(width, height);
        var graphics = Graphics.FromImage(image);
        // Draw a red rectangle on the image
        var pen = new Pen(Color.Red);
        var rectangle = new Rectangle(50, 50, 200, 100);

        graphics.DrawRectangle(pen, rectangle);

        var base64 = image.ImageToBase64String(ImageFormat.Bmp);
        var buffer = new Span<byte>(new byte[base64.Length]);

        Convert.TryFromBase64String(base64, buffer, out _).Should().BeTrue("because the result was expected to be a Base64Encoded string");
    }

    [TestMethod, Description("Can get a list of an objects properties")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ListObjectProperties()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(AvailablePagesLinksBy)
            .PickRandom()
            .WrappedElement;

        Sa.ShouldNotThrowException(TestActions, "because the operation was not expected to cause an exception");
        return;
        void TestActions() => hyperlink.ListObjectProperties(this);
    }

    [TestMethod, Description("Can parse value and coerce to specified type")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ParseValue()
    {
        var guid = GeneralExtensions.GetNewGuidAsString();
        var actual = guid.ParseValue(typeof(Guid));

        Sa.ShouldBeAssignableTo<Guid>(actual);
    }

    [TestMethod, Description("Can parse value and coerce to specified type")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void RegExGenerator()
    {
        const string pattern = "^(?!(?:[ '-]?\\d)+$)[A-Za-z0-9]+(?:[ '-][A-Za-z0-9]+)*$";
        const RegexOptions options = (RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace);
        var count = Randomization.GetRandomInt(2, 5);
        var nameGenerator = new RandomNames();
        var list = nameGenerator.GenerateRandomListOfNames(count);

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            list.ForEach(value =>
            {
                var actual = GeneralExtensions.RegExGenerator(pattern, options).IsMatch(value);
                Sa.ShouldBeTrue(actual, $"because the actual value \"{value}\" was expected to be a valid name and surname");
            });
        }
    }

    [TestMethod, Description("Can check that the host is available")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ServerIsAvailable()
    {
        const int port = 80;
        var address = new List<string>
        {
            "amazon.com",
            "apple.com",
            "bing.com",
            "duckduckgo.com",
            "example.com",
            "instagram.com",
            "google.com",
            "linkedin.com",
            "live.com",
            "microsoft.com",
            "mozilla.org",
            "msn.com",
            "pinterest.com",
            "quora.com",
            "reddit.com",
            "sharepoint.com",
            "tiktok.com",
            "weather.com",
            "wikipedia.org",
            "yahoo.com",
            "youtube.com"
        }.PickRandom();
        var actual = address.ServerIsAvailable(port);

        Sa.ShouldBeTrue(actual, $"because the server for \"{address}\" was expected to be available");
    }

    [TestMethod, Description("Can set object property value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void SetObjectProperty()
    {
        var dataTableGrid = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ChallengingDom)
            .FindWebElement<DataTableGrid>(By.CssSelector("div.large-10.columns > table"));
        var expected = dataTableGrid
            .GetDataTableGridData()
            .ToListOfObjects<ChallengingDomTableUiModel>()
            .PickRandom()
            .ColLorem;
        var actual = FrameworkTestsView
            .FindWebElements<TableRow>(By.XPath($"//tr/td[contains(.,'{expected}')]"))
            .FirstOrDefault();

        Sa.ShouldNotBeNull(actual!, $"because the table was expected to contain a row with the text \"{expected}\"");
    }

    [TestMethod, Description("Can convert a string expression to the equivalent value of type double")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void StringToDouble()
    {
        var rndDblValue = Randomization.NextDouble(999, 9999).ToString(CultureInfo.InvariantCulture);
        var actual = rndDblValue.StringToDouble()!;
        var expected = typeof(double);

        Sa.ShouldNotBeNull(actual, $"because the actual value was not expected to be null after converting the string \"{rndDblValue}\" to double");
        Sa.ShouldBeOfType(actual, expected, $"because the actual value {actual} was expected to be of type {expected}");
    }

    [TestMethod, Description("Can convert a value from the ApplicationTimeout enum to an integer")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void TimeoutToInt()
    {
        var expected = typeof(int);
        var timeouts = new[]
        {
            SuperShortTimeout,
            ApplicationTimeouts.Intermediate
        };

        timeouts
            .ForEach(timeout =>
            {
                var actual = timeout.TimeoutToInt();
                Sa.ShouldBeOfType(actual, expected, $"because the actual value {actual} was expected to be of type {expected}");
            });
    }

    [TestMethod, Description("Can convert an enum member to the applicable integer value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ToInteger()
    {
        var kvp = new List<KeyValuePair<Platforms, string>>
        {
            new (Platforms.Android, "0"),
            new (Platforms.Apple, "1"),
            new (Platforms.Windows, "2")
        };

        foreach (var (expected, value) in kvp)
        {
            var actual = (Platforms)Enum.ToObject(typeof(Platforms), value?.ToInteger()!);
            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can convert a collection to a list of the specified objects")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ToListOfObjects()
    {
        var dataTableGrid = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ChallengingDom)
            .FindWebElement<DataTableGrid>(By.CssSelector("div.large-10.columns > table"));
        var actual = dataTableGrid
            .GetDataTableGridData()
            .ToListOfObjects<ChallengingDomTableUiModel>()
            .IsNotEmpty();

        Sa.ShouldBeTrue(actual, "because the collection was not expected to be empty");
    }

    [TestMethod, Description("Can convert to an object of the specified type")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ToObject()
    {
        const string city = "pittsburgh";
        const string state = "pa";
        var email = Randomization.GenerateRandomEmailAddress();
        var url = $"https://www.yourwebsite.com/search?email={email}&city=pittsburgh&state=pa";
        var sampleQueryData = QueryHelpers
            .ParseQuery(new Uri(url).Query)
            .SelectMany(x => x.Value, (col, value) => new KeyValuePair<string, string>(col.Key, value))
            .ToObject<ExampleQueryParamData>();

        Sa.ShouldBe(sampleQueryData.EmailAddress, email);
        Sa.ShouldBeEquivalentTo(sampleQueryData.City, city);
        Sa.ShouldBe(sampleQueryData.State, state);
    }

    [TestMethod, Description("Can convert an IEnumerable collection to a ReadOnlyCollection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ToReadOnlyCollection()
    {
        var list = new List<string>();

        for (var i = 0; i < 5; i++)
        {
            var max = Randomization.GetRandomInt(3, 7);
            list.Add(Randomization.GetRandomAlphaNumericString(i + max));
        }

        var expected = list.AsEnumerable();
        var actual = expected.ToReadOnlyCollection();

        Sa.ShouldNotBeNull(actual.GetType().GetInterface(nameof(ICollection))!);
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can convert an collection of options from a select list to a list of SelectOption")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void ToSelectOptionList()
    {
        const string attribute = "value";
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var actual = multiSelect
            .GetOptions
            .ToSelectOptionList(opt => opt.GetDomAttribute(attribute), opt => opt.Text)
            .ToList();

        Sa.ShouldNotBeNull(actual.GetType().GetInterface(nameof(ICollection))!);
    }

    [TestMethod, Description("Can convert a DateTime to unix time in seconds")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions)]
    public void ToUnixTimeSecondsLong()
    {
        var epoch = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var offset = DateTimeOffset.Now;
        var actual = offset.ToUnixTimeSecondsLong();
        var expected = (int)offset.Subtract(epoch).TotalSeconds;

        Sa.ShouldBe(actual, expected, $"because the actual Unix seconds {actual} should be {expected}");
    }

    [TestMethod, Description("Can convert an IEnumerable collection to a ReadOnlyCollection")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.GeneralExtensions, TestTrait.Selenium, TestTrait.PR)]
    public void WithIndex()
    {
        var friends = new List<string> { "Emma", "Rupert", "Daniel", "Maggie", "Alan" };
        var actual = friends.WithIndex();
        var expected = friends.Select((name, index) => (name, index));

        Sa.ShouldBeEquivalentTo(actual, expected);
    }
}