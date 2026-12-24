using System.ComponentModel;

namespace Upmc.Automation.Logins.Web.Tests.TestEnums;

internal enum ApplicationTitles
{
    [Description("adminportal")] AdminPortal,
    [Description("Consumer Portal")] ConsumerPortal,
    [Description("Digital Account")] DigitalAccount
}