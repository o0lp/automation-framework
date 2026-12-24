using Upmc.Automation.Domain.DataModels;

namespace Upmc.Automation.Selenium.Tests.TestModels;

internal class ChallengingDomTableUiModel
{
    [Alias("Lorem")] public string ColLorem { get; set; }
    [Alias("Ipsum")] public string ColIpsum { get; set; }
    [Alias("Dolor")] public string ColDolor { get; set; }
    [Alias("Sit")] public string ColSit { get; set; }
    [Alias("Amet")] public string ColAmet { get; set; }
    [Alias("Diceret")] public string ColDiceret { get; set; }
    [Alias("Action")] public string ColAction { get; set; }
}
