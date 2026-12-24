namespace Upmc.Automation.Logins.Web.Tests.TestData;

public class TextVerificationSettings
{
    public string ViewName { get; set; }
    public string CreateANewPasswordHeaderDescription { get; set; }
    public string UsernameFoundHeaderDescription { get; set; }
    public string EditYourProfileHeaderDescription { get; set; }
    public string SignOutMessage { get; set; }
    public string UsernameFound { get; set; }
    public string PhoneNumber { get; set; }

    public static TextVerificationSettings GetHeaderDescriptionText(string viewName) => TextVerificationSettingsList.First(item => item.ViewName == viewName);

    private static IEnumerable<TextVerificationSettings> TextVerificationSettingsList =>
    [
        new()
        {
            ViewName = "CreateANewPasswordView",
            CreateANewPasswordHeaderDescription = "To update your password enter a new one below."
        },
        new()
        {
            ViewName = "UsernameFoundView",
            UsernameFoundHeaderDescription = "Enter the password for your",
            UsernameFound = "23septemberaMOLLOY"
        },
        new()
        {
            ViewName = "EditYourProfileView",
            EditYourProfileHeaderDescription = "To keep your account safe, you will be asked to complete two-step authentication before you can edit your profile."
        },
        new()
        {
            ViewName = "TwoStepAuthenticationEditProfileView",
            EditYourProfileHeaderDescription = "Enter your phone number and select your preferred method of contact. Enter the verification code when you receive it. For more information, please visit our ",
            PhoneNumber = "7244728231"
        },
        new()
        {
            ViewName = "LoggedOutView",
            SignOutMessage = "You have successfully logged out"
        }
    ];
}