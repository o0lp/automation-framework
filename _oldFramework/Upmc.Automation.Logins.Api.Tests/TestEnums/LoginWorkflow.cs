using System.ComponentModel;

namespace Upmc.Automation.Logins.Api.Tests.TestEnums;

internal enum LoginWorkflow
{
    [Description("forgotUsername")] ForgotUsername,
    [Description("login")] Login,
    [Description("none")] None,
    [Description("resetPassword")] ResetPassword
}