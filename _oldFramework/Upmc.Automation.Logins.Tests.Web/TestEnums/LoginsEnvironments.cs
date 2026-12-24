using System.ComponentModel;

namespace Upmc.Automation.Logins.Web.Tests.TestEnums;

internal enum LoginsEnvironments
{
    [Description("dev")] Development,
    [Description("mholdev")] MholDev,
    [Description("mholtst")] MholTst,
    [Description("mholstg")] MholStg,
    [Description("prd")] Production,
    [Description("stg")] Staging,
    [Description("tst")] Test,
}