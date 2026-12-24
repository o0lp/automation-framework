using System.ComponentModel;

namespace Upmc.Automation.Logins.Web.Tests.TestEnums;

internal enum LoginWorkflow
{
    [Description("editProfile")] EditProfile,
    [Description("forgotUsername")] ForgotUsername,
    [Description("login")] Login,
    [Description("none")] None,
    [Description("resetPassword")] ResetPassword
}