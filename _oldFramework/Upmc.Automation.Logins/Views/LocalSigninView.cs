using Microsoft.AspNetCore.WebUtilities;
using System.Diagnostics;

namespace Upmc.Automation.Logins.Views;

public class LocalSigninView : LoginsPageObjectsBase
{
    public LocalSigninView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(PasswordTextInputBy, nameof(LocalSigninView));
    }

    public T SignInLocalUser<T>(string username, string password)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Information, $"Logging in as \"{username}\"");
            EnterUserName(username);
            EnterPassword(password);
            SubmitSignIn(username);
            SeleniumBaseInstance.WriteEvent(LogEventType.Information, $"Completed login for \"{username}\"");
            return ParseQueryStringValues<T>(WebDriver.Url);
        } catch (Exception e)
        {
            if (!ErrorMessageBy.DoesElementExist(SeleniumBaseInstance))
            {
                throw new WebDriverException($@"Login failed after {sw.Elapsed:hh\:mm\:ss} (hh:mm:ss): {e.HResult} - {e.Message}");
            }

            var errMsg = GetWebControl<TextBox>(ErrorMessageBy).Text;
            throw new WebDriverException($@"Login failed after {sw.Elapsed:hh\:mm\:ss} (hh:mm:ss): {errMsg}");
        }
    }

    #region Page Objects

    private const string PreferredUsernameQueryParam = "preferred_username={0}";
    private static By BrainManagerSpanBy => By.CssSelector("#nav > div > a > span");
    private static By ErrorMessageBy => By.CssSelector("div > #claimVerificationServerError");
    private static By SignInButtonBy => By.Id("continue");
    private static By SimpleModalOverLayBy => By.CssSelector("div#simplemodal-overlay");

    private Button SignInButton => GetWebControl<Button>(SignInButtonBy);
    private TextInput SignInNameTextInput => GetWebControl<TextInput>(By.Id("signInName"));
    private TextInput PasswordTextInput => GetWebControl<TextInput>(PasswordTextInputBy);

    #endregion

    private void EnterPassword(string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new WebDriverArgumentException("The password value cannot be null or empty!");
        }

        PasswordTextInput.EnterValueByScript(value);
    }

    private void EnterUserName(string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new WebDriverArgumentException("The username value cannot be null or empty!");
        }

        SignInNameTextInput.EnterValueByScript(value);
    }

    private static T ParseQueryStringValues<T>(string url) => QueryHelpers
        .ParseQuery(new Uri(url).Query)
        .SelectMany(x => x.Value, (col, value) => new KeyValuePair<string, string>(col.Key, value))
        .ToObject<T>();

    private void SubmitSignIn(string value)
    {
        var queryParam = PreferredUsernameQueryParam.FormatWith(value);
        var condition = new Func<IWebDriver, bool>(d => d.Url.HasValue(queryParam));

        SignInButton.ClickButton();
        SignInButtonBy.WaitUntilNoLongerVisible(SeleniumBaseInstance, MediumShortTimeout, FastTimeout);
        SimpleModalOverLayBy.WaitUntilStale(SeleniumBaseInstance, IntermediateTimeout, FastTimeout);
        BrainManagerSpanBy.WaitUntilExists(SeleniumBaseInstance);
        SeleniumBaseInstance.WaitFor(condition, IntermediateTimeout, FastTimeout);
    }
}