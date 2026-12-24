using System.ComponentModel;

namespace Upmc.Automation.Logins.Web.Tests.TestEnums;

internal enum PageHeaders
{
    [Description("Account lookup")] AccountLookup,
    [Description("Create a new password")] CreateANewPassword,
    [Description("Edit your profile")] EditYourProfile,
    [Description("Email sent")] EmailSent,
    [Description("Enter your employee number")] EnterYourEmployeeNumber,
    [Description("Login")] Login,
    [Description("Member information")] MemberInformation,
    [Description("Two-step authentication")] TwoStepAuthentication,
    [Description("Username found")] UsernameFound,
    [Description("")] WpConsumerMemberInformation
}