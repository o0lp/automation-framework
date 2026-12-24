using Upmc.Automation.Domain.DataModels;

namespace Upmc.Automation.Selenium.Tests.TestModels;

internal record SortableTableUiModel
{
    [Alias("Company Name")] public string CompanyName { get; set; }
    [Alias("Country")] public string Country { get; set; }
}
