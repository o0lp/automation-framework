using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Api.Tests.TestMethods.ReportingTests.Dev;

public static class TestContextExtensions
{
    public static void SetDev(this TestContext context)
    {
        context.Properties["PcAutomationUrl"] = "https://hp-tools-dev.upmchp.com/Automation";
        context.Properties["PcAutomationUri"] = "https://hp-tools-dev.upmchp.com/AutomationService";
        context.Properties["PcAutomationBaseUri"] = "https://hp-tools-dev.upmchp.com";
        context.Properties["PC_AUTOMATION_DBServer"] = "SWHTHPDB5020";
        context.Properties["PC_AUTOMATION_DBName"] = "PC_Automation_DEV";
        context.Properties["PC_AUTOMATION_DB_USERNAME"] = "qdaf+0topkN+rqHSEUoAgHccljlcMbxL8qwPx9vCbig=";
        context.Properties["PC_AUTOMATION_DB_PASSWORD"] = "WXDHR8WMv4yS8pK+QlYQfYbyWy/r8INN";
    }
}