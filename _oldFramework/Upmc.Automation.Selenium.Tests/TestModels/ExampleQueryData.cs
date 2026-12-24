using Upmc.Automation.Domain.DataModels;

namespace Upmc.Automation.Selenium.Tests.TestModels;

internal class ExampleQueryParamData
{
    [Alias("city")] public string City { get; set; }
    [Alias("email")] public string EmailAddress { get; set; }
    [Alias("state")] public string State { get; set; }
}