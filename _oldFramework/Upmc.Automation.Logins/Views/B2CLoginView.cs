namespace Upmc.Automation.Logins.Views;

// ReSharper disable MemberCanBeMadeStatic.Local
public class B2CLoginView : LoginsPageObjectsBase
{
    #region Page Objects

    public B2CLoginView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(PasswordTextInputBy, nameof(B2CLoginView), ExtendedTimeout);
    }

    public B2CLoginView EnterPasswordValue(string value)
    {
        EnterPassword(value);
        return this;
    }

    public B2CLoginView EnterUserNameValue(string value)
    {
        EnterUserName(value);
        return this;
    }

    public T EditProfile<T>()
    {
        SeleniumBaseInstance.DoPageTransition(Action);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "The \"Edit profile\" button has been clicked");
        return CreatePage<T>();
        void Action()
        {
            EditProfileButton.JScriptClick();
            EditProfileButtonBy.WaitUntilNoLongerExists(SeleniumBaseInstance);
        }
    }

    public T ForgotUsername<T>()
    {
        SeleniumBaseInstance.DoPageTransition(Action);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "The \"Forgot your username?\" button has been clicked");
        return CreatePage<T>();
        void Action()
        {
            ForgotUsernameButton.JScriptClick();
            ForgotUsernameButtonBy.WaitUntilNoLongerExists(SeleniumBaseInstance);
        }
    }

    public T Login<T>(string userId, string password)
    {
        EnterUserName(userId);
        EnterPassword(password);
        SubmitLogin();
        return CreatePage<T>();
    }

    public T Login<T>(
        string userId,
        string password,
        string appTitle,
        ApplicationTimeouts timeout = ApplicationTimeouts.Long,
        ApplicationTimeouts interval = ApplicationTimeouts.MediumQuick)
    {
        EnterUserName(userId);
        EnterPassword(password);
        SubmitLogin(appTitle, timeout, interval);
        return CreatePage<T>();
    }

    public B2CLoginView Login(string userId, string password)
    {
        EnterUserName(userId);
        EnterPassword(password);
        SubmitLogin();
        return this;
    }

    public B2CLoginView Login(
        string userId,
        string password,
        string appTitle,
        ApplicationTimeouts timeout = ApplicationTimeouts.Long,
        ApplicationTimeouts interval = ApplicationTimeouts.MediumQuick)
    {
        EnterUserName(userId);
        EnterPassword(password);
        SubmitLogin(appTitle, timeout, interval);
        return this;
    }

    public T ResetPassword<T>()
    {
        SeleniumBaseInstance.DoPageTransition(Action);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "The \"Reset your password\" button has been clicked");
        return CreatePage<T>();
        void Action()
        {
            ResetPasswordButton.JScriptClick();
            ResetPasswordButtonBy.WaitUntilNoLongerExists(SeleniumBaseInstance);
        }
    }

    public T SubmitLoginForm<T>(
        string appTitle,
        ApplicationTimeouts timeout = ApplicationTimeouts.Long,
        ApplicationTimeouts interval = ApplicationTimeouts.MediumQuick)
    {
        SubmitLogin(appTitle, timeout, interval);
        return CreatePage<T>();
    }

    private static By EditProfileButtonBy => By.CssSelector("div.selfhelp > #b2ceditprofile");
    private static By ForgotUsernameButtonBy => By.CssSelector("div.selfhelp > #b2cforgotUserId");
    private static By ResetPasswordButtonBy => By.CssSelector("div.selfhelp > #b2cresetPassword");

    private Button ContinueButton => GetWebControl<Button>(By.CssSelector("#continue"));
    private Button EditProfileButton => GetWebControl<Button>(EditProfileButtonBy);
    private Button ForgotUsernameButton => GetWebControl<Button>(ForgotUsernameButtonBy);
    private Button ResetPasswordButton => GetWebControl<Button>(ResetPasswordButtonBy);
    private TextInput PasswordTextInput => GetWebControl<TextInput>(PasswordTextInputBy);
    private TextInput UserNameTextBox => GetWebControl<TextInput>(By.CssSelector("#usernameOrEmail"));

    private void EnterUserName(string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new WebDriverArgumentException("The username value cannot be null or empty!");
        }

        UserNameTextBox.Clear();
        UserNameTextBox.SendKeys(value);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set username to '{value}'");
    }

    private void EnterPassword(string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new WebDriverArgumentException("The password value cannot be null or empty!");
        }

        PasswordTextInput.Clear();
        PasswordTextInput.SendKeys(value);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set password to '{value}'");
    }

    private void SubmitLogin()
    {
        SeleniumBaseInstance.DoPageTransition(ClickAction, false, LongTimeout, QuickTimeout);
        return;
        void ClickAction()
        {
            ContinueButton.Click();
            SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "The login form was submitted");
        }
    }

    private void SubmitLogin(
        string appTitle,
        ApplicationTimeouts timeout,
        ApplicationTimeouts interval)
    {
        SeleniumBaseInstance.DoPageTransition(ClickAction, false, timeout, interval);
        return;
        void ClickAction()
        {
            ContinueButton.Click();
            SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"The login form was submitted, waiting for \"{appTitle}\"");
            SeleniumBaseInstance.WaitFor(d => d.Title.HasValue(appTitle), ExtendedTimeout, SuperShortTimeout);
        }
    }

    #endregion
}