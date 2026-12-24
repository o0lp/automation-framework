namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class CreateNewPasswordView : MemberSiteBaseView
{
    public CreateNewPasswordView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(GetHeaderLocator(PageHeaders.CreateANewPassword), nameof(CreateNewPasswordView), ApplicationTimeouts.Extended);
        LogoImageBy.WaitUntilVisible(SeleniumBaseInstance, MediumTimeout, FastTimeout);
    }

    public T UpdateAndSubmitMemberPassword<T>(string value)
    {
        NewPasswordLocators
            .ForEach(by =>
            {
                by.WaitUntilExists(SeleniumBaseInstance);
                GetWebControl<TextBox>(by).EnterValue(value);
            });
        SeleniumBaseInstance.DoPageTransition(ClickActions, false, LongTimeout, MediumQuickTimeout);
        return CreatePage<T>();
        static void ClickActions()
        {
            NextButtonBy.WaitUntilVisible(SeleniumBaseInstance);
            GetWebControl<Button>(NextButtonBy).JScriptClick();
            NextButtonBy.WaitUntilStale(SeleniumBaseInstance);
        }
    }

    private static By ConfirmPasswordTextBoxBy => By.CssSelector("#reenterPassword");
    private static By NewPasswordTextBoxBy => By.CssSelector("#newPassword");
    private static By NextButtonBy => By.CssSelector("#continue");

    private static List<By> NewPasswordLocators =>
    [
        NewPasswordTextBoxBy,
        ConfirmPasswordTextBoxBy
    ];
}