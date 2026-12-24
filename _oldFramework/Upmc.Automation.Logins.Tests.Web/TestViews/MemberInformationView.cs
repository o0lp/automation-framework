using Upmc.Automation.Logins.Web.Tests.TestInterfaces;

namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class MemberInformationView : MemberSiteBaseView
{
    public MemberInformationView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(GetHeaderLocator(PageHeaders.MemberInformation), nameof(MemberInformationView), LongTimeout);
        LogoImageBy.WaitUntilVisible(SeleniumBaseInstance, MediumTimeout, FastTimeout);
    }

    public TwoStepAuthenticationView SubmitMemberInformation(IMemberSiteTestUser member)
    {
        EnterFirstName(member.FirstName);
        EnterLastName(member.LastName);
        EnterZipCode(member.ZipCode);
        EnterBirthDate(member.DateOfBirth);
        SubmitValues();
        return CreatePage<TwoStepAuthenticationView>();
    }

    private static By NextButtonBy => By.CssSelector("#continue");
    private Button NextButton => GetWebControlWhenVisible<Button>(NextButtonBy);
    private TextInput FirstNameTextBox => GetWebControlWhenVisible<TextInput>(By.CssSelector("#givenName"));
    private TextInput LastNameTextBox => GetWebControlWhenVisible<TextInput>(By.CssSelector("#surname"));
    private TextInput ZipCodeTextBox => GetWebControlWhenVisible<TextInput>(By.CssSelector("#zip"));
    private TextInput DateOfBirthMonth => GetWebControlWhenVisible<TextInput>(By.CssSelector("#dateOfBirth_month"));
    private TextInput DateOfBirthDay => GetWebControlWhenVisible<TextInput>(By.CssSelector("#dateOfBirth_day"));
    private TextInput DateOfBirthYear => GetWebControlWhenVisible<TextInput>(By.CssSelector("#dateOfBirth_year"));

    private void EnterBirthDate(DateTime value)
    {
        var month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(value.Month);

        DateOfBirthMonth.SendKeys(month);
        DateOfBirthDay.SendKeys(value.Day.ToString());
        DateOfBirthYear.SendKeys(value.Year.ToString());
    }

    private void EnterFirstName(string value) => FirstNameTextBox.SendKeys(value);

    private void EnterLastName(string value) => LastNameTextBox.SendKeys(value);

    private void EnterZipCode(string value) => ZipCodeTextBox.SendKeys(value);

    private void SubmitValues()
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Submitting user values for account lookup");
        SeleniumBaseInstance.DoPageTransition(ClickAction, false, LongTimeout, QuickTimeout);
        return;
        void ClickAction()
        {
            NextButton.Click();
            NextButtonBy.WaitUntilNoLongerExists(SeleniumBaseInstance);
        }
    }
}