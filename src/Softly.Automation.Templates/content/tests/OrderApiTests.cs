using Fetchly;
#if (NUNIT)
using NUnit.Framework;
#elif (MSTEST)
using Microsoft.VisualStudio.TestTools.UnitTesting;
#endif
using Softly.Extensions;
#if (XUNIT)
using Xunit;
#endif

namespace Company.Tests;

#if (MSTEST)
[TestClass]
#endif
#if (XUNIT)
public sealed class OrderApiTests(ITestOutputHelper output) : SiteTests(output)
#else
public sealed class OrderApiTests : SiteTests
#endif
{
#if (NUNIT)
    [Test]
#elif (MSTEST)
    [TestMethod]
#else
    [Fact]
#endif
    public async Task ReturnsTheOrder()
    {
        var request = new ServiceRequest { Route = $"{BaseUrl}/api/orders/42" };
#if (XUNIT)
        using var response = await request.ExecuteAsync(TestContext.Current.CancellationToken);
#else
        using var response = await request.ExecuteAsync();
#endif

        // Each check is recorded. When several fail, the test reports all of them.
        response.HttpStatusCode.IsOk();
        response.Content.ContainsText("\"id\":42");
        response.Content.ContainsText("Shipped");
    }
}
