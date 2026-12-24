using Upmc.Automation.Domain.DataModels;

namespace Upmc.Automation.Selenium.Tests.TestModels;

internal class DataTablesUiModel
{
    [Alias("Last Name")] public string LastName { get; set; }
    [Alias("First Name")] public string FirstName { get; set; }
    [Alias("Email")] public string Email { get; set; }
}