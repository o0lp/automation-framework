# How to test an API from start to finish

This guide builds a small API test project: one place for the address and the data of each test, a test of the normal case, and a test of an error. The examples use the free API of [Testers Playground](https://testersplayground.com/api-docs), so you can run them as they are.

## 1. Make the project

<!-- only:csharp -->

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser none
```

If you have a test project already, [add the package to it](getting-started.md#an-existing-test-project).

<!-- end -->

<!-- only:python -->

```shell
pip install softly-automation
```

<!-- end -->

<!-- only:typescript -->

```shell
npm install --save-dev @o0lp/softly-automation vitest typescript @types/node
```

Add the package to `vitest.config.ts`, as in [Getting started](getting-started.md).

<!-- end -->

<!-- only:java -->

Add the package to your `pom.xml`, and the line for JUnit, as in [Getting started](getting-started.md).

<!-- end -->

## 2. Put what all tests need in one place

- The address comes from the environment variable `BASE_URL`, so that the same tests can check your test server and the live site. In TypeScript it is `API_URL`, because Vitest uses `BASE_URL` for something else.
- Each test gets its own data. The practice API keeps the data of each `X-Sandbox-Id` apart. With your own API, make a new user or a new order in each test.
- When a check fails, the [bug report](bug-reports.md) has the last requests and their answers, and a `curl` command. Tokens in it are hidden. No code is needed for that.

```csharp
using Fetchly;
using Fetchly.Extensions;
using NUnit.Framework;
using Softly.Automation.NUnit;

public abstract class ShopApiTests : SoftlyTest
{
    private static readonly string BaseUrl =
        Environment.GetEnvironmentVariable("BASE_URL") ?? "https://testersplayground.com/api/";

    private string _sandbox = "";
    private ServiceResponse? _last;

    [SetUp]
    public void StartWithFreshData() => _sandbox = $"test-{Guid.NewGuid():N}";

    [TearDown]
    public void DisposeTheLastAnswer() => _last?.Dispose();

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

```python
# tests/conftest.py
import os
import uuid

import fetchly
import pytest


@pytest.fixture
def shop():
    return fetchly.Client(
        os.environ.get("BASE_URL", "https://testersplayground.com/api/"),
        headers={"X-Sandbox-Id": f"test-{uuid.uuid4().hex}"},
        timeout=20,
    )
```

```typescript
// tests/shop.ts
import { randomUUID } from "node:crypto";
import { Client } from "@o0lp/fetchly";

/** Call it once in each test, so that each has its own data. */
export function openShop(): Client {
    return new Client(process.env.API_URL ?? "https://testersplayground.com/api/", {
        headers: { "X-Sandbox-Id": `test-${randomUUID()}` },
        timeout: 20_000,
    });
}
```

```java
// src/test/java/shop/Shop.java
package shop;

import com.o0lp.fetchly.Client;
import java.time.Duration;
import java.util.UUID;

final class Shop {
    /** Call it once in each test, so that each has its own data. */
    static Client open() {
        var address = System.getenv().getOrDefault("BASE_URL", "https://testersplayground.com/api/");
        return new Client(address, it -> it.header("X-Sandbox-Id", "test-" + UUID.randomUUID())
                .timeout(Duration.ofSeconds(20)));
    }
}
```

## 3. Test the normal case

`EnsureSuccess` (`ensure_success` in Python, `ensureSuccess` in TypeScript and Java) is for a step that only prepares the test: without it, the rest makes no sense. Everything that the test is about is a check, and one failed check doesn't hide the next.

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

```python
# tests/test_cart.py
from softly import verify


def test_keeps_what_was_added(shop):
    shop.post("cart/items", json={"productId": 1, "quantity": 2}).ensure_success()

    response = shop.get("cart")

    verify(response).is_ok()
    items = response.json()["items"]
    verify(items, "items in the cart").has_count(1)
    verify(items, "two of each").all_satisfy(lambda item: item["quantity"] == 2)
```

```typescript
// tests/cart.test.ts
import { verify } from "@o0lp/softly";
import { test } from "vitest";
import { openShop } from "./shop.js";

interface Cart {
    items: { productId: number; quantity: number }[];
}

test("keeps what was added", async () => {
    const shop = openShop();
    (await shop.post("cart/items", { json: { productId: 1, quantity: 2 } })).ensureSuccess();

    const response = await shop.get("cart");

    verify(response).isOk();
    const { items } = response.json<Cart>();
    verify(items, "items in the cart").hasCount(1);
    verify(items, "two of each").allSatisfy((item) => item.quantity === 2);
});
```

```java
// src/test/java/shop/CartTest.java
package shop;

import static com.o0lp.softly.Softly.verify;

import java.util.List;
import java.util.Map;
import org.junit.jupiter.api.Test;

class CartTest {
    record Item(int productId, int quantity) {}

    record Cart(List<Item> items) {}

    @Test
    void keepsWhatWasAdded() {
        var shop = Shop.open();
        shop.post("cart/items", it -> it.json(Map.of("productId", 1, "quantity", 2))).ensureSuccess();

        var response = shop.get("cart");

        verify(response).isOk();
        var items = response.json(Cart.class).items();
        verify(items, "items in the cart").hasCount(1);
        verify(items, "two of each").allSatisfy((Item item) -> item.quantity() == 2);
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

```python
# tests/test_cart_errors.py
from softly import verify


def test_refuses_a_product_that_does_not_exist(shop):
    refused = shop.post("cart/items", json={"productId": 999999})
    verify(refused).is_not_found()

    cart = shop.get("cart")
    verify(cart.text, "cart after the error").does_not_contain_text("999999")
```

```typescript
// tests/cart-errors.test.ts
import { verify } from "@o0lp/softly";
import { test } from "vitest";
import { openShop } from "./shop.js";

test("refuses a product that does not exist", async () => {
    const shop = openShop();
    const refused = await shop.post("cart/items", { json: { productId: 999999 } });
    verify(refused).isNotFound();

    const cart = await shop.get("cart");
    verify(cart.text, "cart after the error").doesNotContainText("999999");
});
```

```java
// src/test/java/shop/CartErrorTest.java
package shop;

import static com.o0lp.softly.Softly.verify;

import java.util.Map;
import org.junit.jupiter.api.Test;

class CartErrorTest {
    @Test
    void refusesAProductThatDoesNotExist() {
        var shop = Shop.open();
        var refused = shop.post("cart/items", it -> it.json(Map.of("productId", 999999)));
        verify(refused).isNotFound();

        var cart = shop.get("cart");
        verify(cart.text(), "cart after the error").doesNotContainText("999999");
    }
}
```

## 5. Run it

<!-- only:csharp -->

```shell
dotnet test
BASE_URL=https://test.example.com/api/ dotnet test
```

<!-- end -->

<!-- only:python -->

```shell
pytest
BASE_URL=https://test.example.com/api/ pytest
```

<!-- end -->

<!-- only:typescript -->

```shell
npx vitest run
API_URL=https://test.example.com/api/ npx vitest run
```

<!-- end -->

<!-- only:java -->

```shell
mvn test
BASE_URL=https://test.example.com/api/ mvn test
```

<!-- end -->

## Next steps

- [Sign in once for all tests](https://fetchly.o0lp.com/docs/sign-in), and [test uploads](https://fetchly.o0lp.com/docs/send-files) or [lists with several pages](https://fetchly.o0lp.com/docs/read-pages).
- [Wait for work in the background](https://waitr.o0lp.com/docs/wait-for-api), such as an email or a report.
- [Run the tests at the same time](parallel-tests.md).
- [Check the same thing in a browser](browser-testing.md).
