using AwesomeAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Logins;

namespace Upmc.Automation.Logins.Web.Tests.TestViews;

// ReSharper disable MemberCanBeMadeStatic.Local
internal class TwoStepAuthenticationView : LoginsPageObjectsBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TwoStepAuthenticationView"/> class.
    /// </summary>
    /// <param name="seleniumBase">
    /// An instance of <see cref="SeleniumBase"/> used to interact with the web driver and manage timeouts.
    /// </param>
    public TwoStepAuthenticationView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(TwoStepAuthenticationHeaderBy, nameof(TwoStepAuthenticationView), ApplicationTimeouts.Extended);
    }

    /// <summary>
    /// Authenticates a member using a two-step authentication process.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the page object to return after successful authentication.
    /// </typeparam>
    /// <param name="phoneNumber">
    /// The phone number of the member to authenticate. If <c>null</c>, the process assumes
    /// that the phone number is already provided or not required.
    /// </param>
    /// <returns>
    /// An instance of the specified page object type <typeparamref name="T"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when an invalid authentication step is encountered during the process.
    /// </exception>
    public T AuthenticateMember<T>(string phoneNumber = null)
    {
        var authenticationSteps = SetAuthenticationSteps(phoneNumber);

        authenticationSteps
            .ForEach(step =>
            {
                switch (step)
                {
                    case AuthenticationStep.EnterPhoneNumber:
                        EnterPhoneNumber(phoneNumber);
                        break;
                    case AuthenticationStep.SendCode:
                        SendNewVerificationCode();
                        break;
                    case AuthenticationStep.VerifyCode:
                        SubmitCodeForVerification();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(step), step, null);
                }
            });
        return CreatePage<T>();
    }

    #region Page Objects

    private static By BtnSendCodeBy => By.CssSelector("#sendCode");
    private static By BtnVerifyCodeBy => By.CssSelector("button#verifyCode");
    private static By CodeVerificationDivErrorBy => By.CssSelector("#codeVerification > div.error.itemLevel[style*='block;']");
    private static By PhoneNumberTextBoxBy => By.CssSelector("#number");
    private static By VerificationCodeTextBoxBy => By.CssSelector("input#verificationCode");

    private static string AccountFqdn => "ctqa_mail@upmc.edu";
    private static string SearchParam => "Use verification code ";

    #endregion

    private void EnterCode(string value)
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Entering the new MFA code \"{value}\"");
        VerificationCodeTextBoxBy.WaitUntilEnabled(SeleniumBaseInstance, MediumFastTimeout, UltraFastTimeout);
        GetWebControl<TextInput>(VerificationCodeTextBoxBy).SendKeys(value);
    }

    private void EnterPhoneNumber(string value)
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Entering the phone number {value}");
        PhoneNumberTextBoxBy.WaitUntilEnabled(SeleniumBaseInstance, MediumFastTimeout, UltraFastTimeout);
        GetWebControl<TextInput>(PhoneNumberTextBoxBy).SendKeys(value);
    }

    private MfaCodeMessage GetNewMfsCodeMessage(ApplicationTimeouts delay, ApplicationTimeouts timeout)
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.Information, $"Waiting for the new verification code. The last verification code was {InitialMfsCodeMessage.Code}; ");
        return MfaApis.WaitForNewMfaCodeMessage(InitialMfsCodeMessage, AccountFqdn, SearchParam, delay: delay, timeout: timeout);
    }

    private MfaCodeMessage InitialMfsCodeMessage { get; set; }

    private void SendNewVerificationCode()
    {
        SetInitialMfsCodeMessage();
        SeleniumBaseInstance.DoPageTransition(ClickActions);
        return;
        static void ClickActions()
        {
            BtnSendCodeBy.WaitUntilVisible(SeleniumBaseInstance);
            GetWebControl<Button>(BtnSendCodeBy).JScriptClick();
            SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked the button located by \"{BtnSendCodeBy.Criteria}\" to send a new verification code");
            BtnSendCodeBy.WaitUntilStale(SeleniumBaseInstance);
        }
    }

    private List<AuthenticationStep> SetAuthenticationSteps(
        string phoneNumber) => phoneNumber.IsNullOrEmpty()
        ? [
            AuthenticationStep.SendCode,
            AuthenticationStep.VerifyCode
        ]
        : [
            AuthenticationStep.SendCode,
            AuthenticationStep.VerifyCode,
            AuthenticationStep.EnterPhoneNumber,
            AuthenticationStep.SendCode,
            AuthenticationStep.VerifyCode
        ];

    private void SetInitialMfsCodeMessage()
    {
        InitialMfsCodeMessage = MfaApis.GetLatestMfaCodeMessage();
        InitialMfsCodeMessage.ReceivedDateTime = DateTimeOffset.UtcNow.AddSeconds(-1);
    }

    private void SubmitCodeForVerification()
    {
        MfaCodeMessage codeMessage = null;
        string lastVerificationCode = null;

        for (var i = 0; i < 5; i++)
        {
            try
            {
                codeMessage = GetNewMfsCodeMessage(ImplicitTimeout, SuperLongTimeout);

                if (!lastVerificationCode.IsNullOrEmpty() && codeMessage.Code == lastVerificationCode!)
                {
                    SeleniumBaseInstance.WriteEvent(LogEventType.Warning, $"Received same verification code \"{codeMessage.Code}\" as last attempt \"{lastVerificationCode}\". [Attempt {i + 1} of 5]");
                    continue;
                }

                EnterCode(codeMessage.Code);
                SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Submitting the new verification code \"{codeMessage.Code}\"");
                BtnVerifyCodeBy.WaitUntilEnabled(SeleniumBaseInstance, ShortTimeout, UltraFastTimeout);
                GetWebControl<Button>(BtnVerifyCodeBy).JScriptClick();
                SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked the button located by \"{BtnVerifyCodeBy.Criteria}\" to submit the verification code");
                CodeVerificationDivErrorBy.ElementExists(SeleniumBaseInstance, MediumFastTimeout, SuperFastTimeout).Should().BeFalse();
                BtnVerifyCodeBy.WaitUntilStale(SeleniumBaseInstance, MediumFastTimeout, SuperFastTimeout);
                return;
            } catch (Exception ex)
            {
                if (ex is AssertFailedException)
                {
                    var errorText = GetWebControls<Divider>(CodeVerificationDivErrorBy).FirstOrDefault()?.InnerText;
                    SeleniumBaseInstance.WriteEvent(LogEventType.Warning, errorText);
                }

                InitialMfsCodeMessage = codeMessage;
                lastVerificationCode = codeMessage!.Code;
            }
        }

        throw new ApplicationException("Unable to submit a valid verification code after multiple attempts!");
    }
}