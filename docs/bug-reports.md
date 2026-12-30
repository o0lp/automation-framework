# Bug reports from failed tests

When a test fails, its message is a finished bug report. Copy it from the output of your pipeline and paste it into Jira, Azure Boards, or a GitHub issue. There is nothing to edit.

You get it without a line of code, [once the package is set up](getting-started.md). In C#, this needs version 0.8.0 or later. This test:

```csharp
public sealed class OrderTests : SoftlyTest
{
    [Test]
    public async Task AcceptsAnOrder()
    {
        await new Waiter(TimeSpan.FromSeconds(30), TimeSpan.FromMilliseconds(200)) { Description = "the shop to start" }
            .UntilAsync(token => Shop.IsReadyAsync(token));

        using var response = await new ServiceRequest { Route = "https://shop.test/orders", Method = HttpMethod.Post }
            .WithBearerToken(Shop.Token)
            .WithJsonBody(new { item = "chair", password = "a secret" })
            .ExecuteAsync();

        response.HttpStatusCode.IsCreated("the order is accepted");
    }
}
```

```python
import os

import fetchly
from softly import verify
from waitr import wait_until

shop = fetchly.Client("https://shop.test/")


def test_accepts_an_order():
    wait_until(lambda: shop.get("health").ok, 30, description="the shop to start")

    response = shop.post(
        "orders",
        json={"item": "chair", "password": "a secret"},
        headers={"Authorization": f"Bearer {os.environ['SHOP_TOKEN']}"},
    )

    verify(response, "the order is accepted").is_created()
```

```typescript
import { Client } from "@o0lp/fetchly";
import { verify } from "@o0lp/softly";
import { waitUntil } from "@o0lp/waitr";
import { test } from "vitest";

const shop = new Client("https://shop.test/");

test("accepts an order", async () => {
    const isUp = async () => (await shop.get("health")).ok;
    await waitUntil(isUp, { timeout: 30_000, description: "the shop to start" });

    const response = await shop.post("orders", {
        json: { item: "chair", password: "a secret" },
        headers: { Authorization: `Bearer ${process.env.SHOP_TOKEN}` },
    });

    verify(response, "the order is accepted").isCreated();
});
```

```java
import static com.o0lp.softly.Softly.verify;

import com.o0lp.fetchly.Client;
import com.o0lp.waitr.Waiter;
import java.time.Duration;
import java.util.Map;
import org.junit.jupiter.api.Test;

class OrderTest {
    final Client shop = new Client("https://shop.test/");

    @Test
    void acceptsAnOrder() {
        Waiter.upTo(Duration.ofSeconds(30))
                .describedAs("the shop to start")
                .until(() -> shop.get("health").isSuccess());

        var response = shop.post("orders", it -> it
                .json(Map.of("item", "chair", "password", "a secret"))
                .header("Authorization", "Bearer " + System.getenv("SHOP_TOKEN")));

        verify(response, "the order is accepted").isCreated();
    }
}
```

writes a report when it fails, between two lines that say what to copy. This is the one of C#. In Python, TypeScript and Java it has the same parts, with their own command, runtime and values:

````markdown
# OrderTests.AcceptsAnOrder: the order is accepted (expected Created, but was InternalServerError)

- **Test:** `Shop.Tests.OrderTests.AcceptsAnOrder`
- **Failed:** 2026-12-30 14:03:11 UTC

## Steps to reproduce

1. Wait for the shop to start. This succeeds.
2. Send `POST https://shop.test/orders`. The answer is 500 Internal Server Error.
3. To do all of this automatically, run the test: `dotnet test --filter "FullyQualifiedName=Shop.Tests.OrderTests.AcceptsAnOrder"`

## Expected result

the order is accepted: `Created`

## Actual result

the order is accepted: `InternalServerError`

Checked at [`tests/OrderTests.cs:21`](https://github.com/acme/shop/blob/0123456/tests/OrderTests.cs#L21).

## Last request and its response

```text
> POST https://shop.test/orders
> Authorization: [REDACTED]
> Content-Type: application/json; charset=utf-8

{"item":"chair","password":"***"}

< 500 Internal Server Error, after 84 ms
< Content-Type: application/json; charset=utf-8

{"error":"no stock"}
```

## Command that repeats the last request

```text
curl 'https://shop.test/orders' \
  -H 'Authorization: [REDACTED]' \
  -H 'Content-Type: application/json; charset=utf-8' \
  --data-raw '{"item":"chair","password":"***"}'
```

## Environment

- **Repository:** acme/shop
- **Branch:** main
- **Commit:** 0123456
- **Build:** https://github.com/acme/shop/actions/runs/42 (GitHub Actions)
- **System:** Ubuntu 24.04.5 LTS, X64
- **Runtime:** .NET 10.0.16
- **Culture:** en-US, time zone Etc/UTC
````

## What is in it

| Part | Where it comes from |
|---|---|
| Title | The test and its first failure. It works as the title of the work item. |
| Steps to reproduce | Each request that the test sends with Fetchly, each wait that it makes with Waitr, and the steps that you describe yourself. |
| Expected and actual result | Every failed Softly assertion, or the exception that stopped the test. |
| Waits that failed | What was awaited, how long, how often it was checked, and the last value. |
| Last requests | The last three requests and responses with their bodies, and a `curl` command for the last one. Requests in a row with the same result count as one. |
| Environment | The build, branch, commit, system, and runtime. The build comes from GitHub Actions, Azure Pipelines, GitLab, or Jenkins. |

Add the version or the address of the system that you test once, before the tests run:

```csharp
BugReport.SetEnvironment("Shop version", "4.2.0");
```

```python
from softly import set_environment

set_environment("Shop version", "4.2.0")
```

```typescript
import { setEnvironment } from "@o0lp/softly";

setEnvironment("Shop version", "4.2.0");
```

```java
import static com.o0lp.softly.Softly.setEnvironment;

setEnvironment("Shop version", "4.2.0");
```

In a test, describe a step of your own, and add evidence. Evidence is only read when the test fails:

```csharp
Logging.Step("Add two chairs to the cart");
Logging.AddReportSection("Text on the page", () => page.Text);
```

```python
from softly import add_report_section, step

step("Add two chairs to the cart")
add_report_section("Text on the page", lambda: page.text)
```

```typescript
import { addReportSection, step } from "@o0lp/softly";

step("Add two chairs to the cart");
addReportSection("Text on the page", () => page.text);
```

```java
import static com.o0lp.softly.Softly.addReportSection;
import static com.o0lp.softly.Softly.step;

step("Add two chairs to the cart");
addReportSection("Text on the page", () -> page.innerText("body"));
```

## Copy it with one click

On GitHub, the summary of a run shows a copy button on each report. Set this variable for the test step:

<!-- only:csharp -->

```yaml
- run: SOFTLY_BUG_REPORT_FILE="$GITHUB_STEP_SUMMARY" dotnet test
  shell: bash
```

<!-- end -->

<!-- only:python -->

```yaml
- run: SOFTLY_BUG_REPORT_FILE="$GITHUB_STEP_SUMMARY" pytest
  shell: bash
```

<!-- end -->

<!-- only:typescript -->

```yaml
- run: SOFTLY_BUG_REPORT_FILE="$GITHUB_STEP_SUMMARY" npx vitest run
  shell: bash
```

<!-- end -->

<!-- only:java -->

```yaml
- run: SOFTLY_BUG_REPORT_FILE="$GITHUB_STEP_SUMMARY" mvn -B test
  shell: bash
```

<!-- end -->

If you run your suites [with one command](running-and-reporting.md), you don't need the variable. [Its summary](running-and-reporting.md#reports) has the report of every failure, also of tests without Softly, of programs, and of budgets.

## Keep secrets out

Authorization headers, cookies, tokens, API keys, and passwords are masked in headers, addresses, bodies, and messages. They are found by their names and by known patterns. A secret under another name, and personal data such as an email address, are not. So use test accounts, and look at a report before it leaves your team.

An exception that your test throws is also printed by the test runner itself, outside the report. That text is not masked.

If response bodies must not be in your test output, switch the recording of requests and waits off before the tests run:

```csharp
TestRecorder.Enabled = false;
```

```python
from softly_automation import TestRecorder

TestRecorder.enabled = False
```

```typescript
import { recording } from "@o0lp/softly-automation";

recording.enabled = false;
```

```java
import com.o0lp.automation.Recording;

Recording.setEnabled(false);
```

Set the environment variable `SOFTLY_BUG_REPORTS=false` to get the short list of failures instead of reports. This also stops the recording.

## Limits

- Requests that don't go through Fetchly, and waits of Selenium, Playwright, or Appium, are not recorded. Describe them as steps.

<!-- only:csharp -->

- xUnit v2 doesn't tell a base class about an exception, so a test that ends with one has no report there. A failed assertion has. The summary of `Softly.Automation.Execution` makes one from the message.
- With a base class of your own, call `TestRecorder.Start` as shown in [Extending the base class](extending.md#keep-a-base-class-that-you-already-have).

<!-- end -->

<!-- only:python -->

- A thread that your test starts is only recorded when you start it with `asyncio.to_thread` or a copy of the current context.

<!-- end -->

<!-- only:typescript -->

- When tests of one file run at the same time, such as with `test.concurrent`, put each in `softScope` of Softly. Otherwise nobody can tell whose requests they are.

<!-- end -->

<!-- only:java -->

- Threads that your test starts belong to it. A thread of a shared pool can't know its test, so when several tests run at the same time, a check there throws an error that says so.

<!-- end -->

The packages do the same on their own: [Softly](https://softly.o0lp.com), [Fetchly](https://fetchly.o0lp.com), and [Waitr](https://waitr.o0lp.com).
