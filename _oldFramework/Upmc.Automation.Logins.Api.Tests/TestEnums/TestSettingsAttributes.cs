using System.ComponentModel;

namespace Upmc.Automation.Logins.Api.Tests.TestEnums;

internal enum TestSettingsAttributes
{
    [Description("environment")] Environment,
    [Description("workflow")] Workflow,
}