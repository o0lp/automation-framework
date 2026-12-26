using Fetchly;
using Softly.Extensions;
using Waitr;

namespace Softly.Automation.TestCases;

internal static class SharedScenario
{
    public static async Task RunAsync()
    {
        var request = new ServiceRequest { Route = "items/42" };
        await Wait.UntilAsync(() => request.Route == "items/42", TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(10));
        request.Route.IsEqualTo("items/42");
    }
}
