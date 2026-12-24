using System.ComponentModel;

namespace Upmc.Automation.Logins.Api.Tests.TestEnums;

internal enum LoginUrl
{
    [Description("https://login.upmchp{0}.com")] LoginUpmc,
    [Description("https://member{0}.upmchp.com")] MemberSite,
}