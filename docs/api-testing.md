# How to test an API from start to finish

This guide builds a small API test project: a base class with the address and the data of each test, a test of the normal case, and a test of an error. The examples use the free API of [Practice Automation](https://practice-automation.o0lp.com/api-docs), so you can run them as they are.

## 1. Make the project

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser none
```

If you have a test project already, [add the package to it](getting-started.md#an-existing-test-project).

## 2. Put what all tests need in one base class

- The address comes from the environment variable `BASE_URL`, so that the same tests can check your test server and the live site.
- Each test gets its own data. The practice API keeps the data of each `X-Sandbox-Id` apart. With your own API, make a new user or a new order in each test.
- When a check fails, the last exchange is printed. Tokens in it are hidden.

```csharp
using Fetchly;
using Fetchly.Extensions;
using NUnit.Framework;
using Softly.Automation.NUnit;

public abstract class ShopApiTests : SoftlyTest
{
    private static readonly string BaseUrl =
        Environment.GetEnvironmentVariable("BASE_URL") ?? "https://practice-automation.o0lp.com/api/";

    private string _sandbox = "";
    private ServiceResponse? _last;

    [SetUp]
    public void StartWithFreshData() => _sandbox = $"test-{Guid.NewGuid():N}";

    [TearDown]
    public void ShowTheLastExchange()
    {
        if (Logging.FailCount > 0 && _last is not null)
        {
            TestContext.Out.WriteLine(_last.ToDiagnosticString(includeBodies: true));
        }

        _last?.Dispose();
    }

    protected async Task<ServiceResponse> SendAsync(HttpMethod method, string route, object? body = null)
    {
        var request = new ServiceRequest { BaseUrl = BaseUrl, Route = route, Method = method, DataObject = body }
            .WithHeader("X-Sandbox-Id", _sandbox)
            .WithTimeout(TimeSpan.FromSeconds(20));
        _last?.Dispose();
        _last = await request.ExecuteAsync();
        return _last;
    }
}
```

## 3. Test the normal case

`EnsureSuccess` is for a step that only prepares the test: without it, the rest makes no sense. Everything that the test is about is a check, and one failed check doesn't hide the next.

```csharp
using Fetchly.Extensions;
using NUnit.Framework;
using Softly.Extensions;

public sealed class CartTests : ShopApiTests
{
    private sealed record Item(int ProductId, int Quantity);

    private sealed record Cart(Item[] Items);

    [Test]
    public async Task KeepsWhatWasAdded()
    {
        (await SendAsync(HttpMethod.Post, "cart/items", new { productId = 1, quantity = 2 })).EnsureSuccess();

        var response = await SendAsync(HttpMethod.Get, "cart");

        response.HttpStatusCode.IsOk();
        var items = response.ReadJson<Cart>()!.Items;
        items.HasCount(1, "items in the cart");
        items.AllSatisfy(item => item.Quantity == 2, "two of each");
    }
}
```

## 4. Test an error

An error is an answer like any other. Check its status, and that nothing changed.

```csharp
using NUnit.Framework;
using Softly.Extensions;

public sealed class CartErrorTests : ShopApiTests
{
    [Test]
    public async Task RefusesAProductThatDoesNotExist()
    {
        var refused = await SendAsync(HttpMethod.Post, "cart/items", new { productId = 999999 });
        refused.HttpStatusCode.IsNotFound();

        var cart = await SendAsync(HttpMethod.Get, "cart");
        cart.Content.DoesNotContainText("999999", "cart after the error");
    }
}
```

## 5. Run it

```shell
dotnet test
BASE_URL=https://test.example.com/api/ dotnet test
```

## Next steps

- [Sign in once for all tests](https://fetchly.o0lp.com/docs/sign-in), and [test uploads](https://fetchly.o0lp.com/docs/send-files) or [lists with several pages](https://fetchly.o0lp.com/docs/read-pages).
- [Wait for work in the background](https://waitr.o0lp.com/docs/wait-for-api), such as an email or a report.
- [Run the tests at the same time](parallel-tests.md).
- [Check the same thing in a browser](browser-testing.md).
