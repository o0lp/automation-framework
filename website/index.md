---
_layout: landing
title: QA automation testing framework
---

<section class="hero" data-testid="hero">
<h1>A QA automation testing framework for C#, Python, <span class="word">TypeScript</span> and Java</h1>
<p>Write API, browser, mobile, and end-to-end tests in the test framework that you have. When a test fails, it writes the bug report for you, with every problem it found.</p>
<p class="actions"><a class="go" href="#install" data-testid="get-started-link">Install and use</a> <a href="../docs/getting-started.md" data-testid="guide-link">Read the guide</a> <a href="https://github.com/o0lp/automation-framework" data-testid="github-link">See it on GitHub</a> <button type="button" data-tour data-testid="tour-start">Take the tour</button></p>
<svg viewBox="0 0 900 400" role="img" aria-label="Eighteen example tests run in three processes and end in one report: sixteen passed, one failed, and one was flaky">
<path d="M590 96h26q24 0 24 24v176q0 24-24 24h-26M590 208h60" class="pipe"/><path d="M640 208h40" class="pipe"/>
<text x="34" y="56" class="lbl">Process 1</text><rect x="30" y="70" width="560" height="52" rx="26" class="rail"/><rect x="42" y="104" width="536" height="8" rx="4" class="slot"/>
<g transform="translate(76 96)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(168 96)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(260 96)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(352 96)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(444 96)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(536 96)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<text x="34" y="168" class="lbl">Process 2</text><rect x="30" y="182" width="560" height="52" rx="26" class="rail"/><rect x="42" y="216" width="536" height="8" rx="4" class="slot"/>
<g transform="translate(76 208)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(168 208)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(260 208)"><circle r="24" class="puck bad"/><circle r="17" class="face"/><path d="M-6-6L6 6M6-6L-6 6" class="cross"/></g>
<g transform="translate(352 208)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(444 208)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(536 208)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<text x="34" y="280" class="lbl">Process 3</text><rect x="30" y="294" width="560" height="52" rx="26" class="rail"/><rect x="42" y="328" width="536" height="8" rx="4" class="slot"/>
<g transform="translate(76 320)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(168 320)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(260 320)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(352 320)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<g transform="translate(444 320)"><circle r="24" class="puck flaky"/><circle r="17" class="face"/><path d="M7-4A8 8 0 1 0 8 3M8-10v7h-7" class="again"/></g>
<g transform="translate(536 320)"><circle r="24" class="puck"/><circle r="17" class="face"/><path d="M-7 0l5 6 9-11" class="tick"/></g>
<rect x="680" y="60" width="196" height="296" rx="6" class="paper"/><rect x="680" y="60" width="196" height="44" rx="6" class="paper-top"/><text x="698" y="89" class="paper-title">One report</text>
<text x="698" y="146" class="num">16</text><text x="750" y="146" class="lbl">passed</text>
<text x="698" y="200" class="num hot">1</text><text x="750" y="200" class="lbl">failed</text>
<text x="698" y="254" class="num">1</text><text x="750" y="254" class="lbl">flaky, listed</text>
<text x="698" y="276" class="lbl">by name</text>
<rect x="698" y="306" width="160" height="32" rx="4" class="stamp"/><text x="778" y="327" text-anchor="middle" class="stamp-text">Run failed</text>
</svg>
</section>

<section class="film" data-testid="demo-section">
<h2 id="demo">One browser test finds four bugs</h2>
<p>A real test of the <a href="https://testersplayground.com/practice/bug-hunt" data-testid="demo-page-link">bug hunt page</a> of Testers Playground, with its real output, shortened to fit.</p>
<!-- demo:start -->
<div class="demo" data-demo="tour" data-autoplay data-testid="demo-tour">
<div class="demo-screen">
<video controls muted playsinline preload="none" width="1600" height="1000" poster="/video/tour.webp" aria-label="One browser test checks four rules of a ticket shop that has bugs on purpose. The browser fills in the form for each rule. All four checks fail, and one report lists each with its line, the expected price and the price on the page. The report is pasted into a bug tracker as it is. Then the test runs against the fixed shop and passes." data-testid="demo-tour-video"><source src="/video/tour-phone.webm" type="video/webm; codecs=av01.0.08M.08" media="(max-width: 620px)"><source src="/video/tour-phone.mp4" type="video/mp4" media="(max-width: 620px)"><source src="/video/tour.webm" type="video/webm; codecs=av01.0.08M.08"><source src="/video/tour.mp4" type="video/mp4"></video>
<button type="button" class="demo-play" data-play hidden data-testid="demo-tour-play"><span>Watch the demo</span> <small>0:43</small></button>
</div>
<ol class="demo-chapters"><li><button type="button" data-at="0" data-testid="demo-tour-chapter-1">Write a browser test</button></li><li><button type="button" data-at="5.9" data-testid="demo-tour-chapter-2">Watch it run</button></li><li><button type="button" data-at="15.9" data-testid="demo-tour-chapter-3">Four bugs in one report</button></li><li><button type="button" data-at="24.2" data-testid="demo-tour-chapter-4">Paste it as a bug</button></li><li><button type="button" data-at="31.2" data-testid="demo-tour-chapter-5">Test the fixed version</button></li></ol>
</div>
<!-- demo:end -->
</section>

## A failed test is a finished bug report

Copy the output of your pipeline and paste it into Jira, Azure Boards, or a GitHub issue. There is nothing to edit:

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

## Environment

- **Build:** https://github.com/acme/shop/actions/runs/42 (GitHub Actions)
- **Commit:** 0123456
- **System:** Ubuntu 24.04.5 LTS, X64
- **Runtime:** .NET 10.0.16
````

- **Somebody else can repeat it.** The steps, the request that failed, and the command that runs the test are in it.
- **It says where and when.** The build, branch, commit, and system come from your pipeline.
- **Secrets stay out.** Tokens, passwords, and cookies are masked.

You get this without a line of code, in every language. [How bug reports work](../docs/bug-reports.md)

<h2 id="install">Install and use Softly.Automation</h2>

<div data-languages></div>

<!-- only:csharp -->

You need the [.NET SDK](https://dotnet.microsoft.com/download), version 8 or later.

### Start a new test project

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser selenium
dotnet test Shop.Tests
```

These commands create a test project with a working API test and a browser test, and run them. The runner can be `nunit`, `mstest`, or `xunit`, and the browser can be `none`, `playwright`, or `selenium`. Add `--mobile` for a [test of an Android or iOS app](../docs/mobile-testing.md).

### Or add it to a project that you have

Run the command for your test framework in the folder of your test project:

| Framework | Command |
|---|---|
| NUnit | `dotnet add package Softly.Automation.NUnit` |
| MSTest | `dotnet add package Softly.Automation.MSTest` |
| xUnit v2 | `dotnet add package Softly.Automation.XUnit` |
| xUnit v3 | `dotnet add package Softly.Automation.XUnit.V3` |

With MSTest, run `dotnet add package MSTest` first. An older MSTest finds no tests next to this package.

In Visual Studio or Rider, search for the same package name in the NuGet window.

<!-- end -->

<!-- only:python -->

You need [Python](https://www.python.org/downloads/), version 3.11 or later:

```shell
pip install softly-automation
```

pytest finds the package by itself, so there is nothing to set up.

<!-- end -->

<!-- only:typescript -->

You need [Node.js](https://nodejs.org), version 22.21, 24.5 or later. For example, with Vitest:

```shell
npm install --save-dev @o0lp/softly-automation vitest typescript @types/node
```

Then add `setupFiles: ["@o0lp/softly-automation/vitest"]` to `test` in `vitest.config.ts`. [Getting started](../docs/getting-started.md) has the line for Jest, Playwright and `node:test`.

<!-- end -->

<!-- only:java -->

You need [Java](https://adoptium.net), version 17 or later, and JUnit or TestNG. Add this to the dependencies in your `pom.xml`:

```xml
<dependency>
  <groupId>com.o0lp</groupId>
  <artifactId>softly-automation</artifactId>
  <version>0.1.0</version>
  <scope>test</scope>
</dependency>
```

With JUnit, also add the line `junit.jupiter.extensions.autodetection.enabled=true` to `src/test/resources/junit-platform.properties`. [Getting started](../docs/getting-started.md) has Gradle and TestNG too.

<!-- end -->

### Write a test

This example calls the free API of [Testers Playground](https://testersplayground.com/), so you can run it as it is:

```csharp
using Fetchly;
using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Extensions;

public sealed class ProductTests : SoftlyTest
{
    [Test]
    public async Task ReadsAProduct()
    {
        var request = new ServiceRequest { Route = "https://testersplayground.com/api/products/1" };
        request.Headers["X-Sandbox-Id"] = "my-first-test"; // Your own copy of the shop's data
        using var response = await request.ExecuteAsync();

        response.HttpStatusCode.IsOk();
        response.Content.ContainsText("price");
        response.Content.ContainsText("stock");
    }
}
```

```python
# tests/test_products.py
import fetchly
from softly import verify

# The header gives you your own copy of the shop's data.
shop = fetchly.Client("https://testersplayground.com/api/", headers={"X-Sandbox-Id": "my-first-test"})


def test_reads_a_product():
    response = shop.get("products/1")

    verify(response).is_ok()
    verify(response.text).contains_text("price")
    verify(response.text).contains_text("stock")
```

```typescript
// tests/products.test.ts
import { Client } from "@o0lp/fetchly";
import { verify } from "@o0lp/softly";
import { test } from "vitest";

// The header gives you your own copy of the shop's data.
const shop = new Client("https://testersplayground.com/api/", {
    headers: { "X-Sandbox-Id": "my-first-test" },
});

test("reads a product", async () => {
    const response = await shop.get("products/1");

    verify(response).isOk();
    verify(response.text).containsText("price");
    verify(response.text).containsText("stock");
});
```

```java
// src/test/java/shop/ProductTest.java
package shop;

import static com.o0lp.softly.Softly.verify;

import com.o0lp.fetchly.Client;
import org.junit.jupiter.api.Test;

class ProductTest {
    // The header gives you your own copy of the shop's data.
    final Client shop = new Client(
            "https://testersplayground.com/api/", it -> it.header("X-Sandbox-Id", "my-first-test"));

    @Test
    void readsAProduct() {
        var response = shop.get("products/1");

        verify(response).isOk();
        verify(response.text()).containsText("price");
        verify(response.text()).containsText("stock");
    }
}
```

Run it with `dotnet test`, `pytest`, `npx vitest run` or `mvn test`. Each check is recorded and the test continues. At the end, the test fails with every check that failed.

<!-- only:csharp -->

### Add more when you need it

| Package | What it adds |
|---|---|
| `Softly.Automation.Playwright` | Playwright, and waits for it |
| `Softly.Automation.Selenium` | Selenium, and waits for it |
| `Softly.Automation.Appium` | [Tests of Android and iOS apps](../docs/mobile-testing.md), and waits for them |
| `Softly.Automation.Execution` | [Parallel runs, retries, and one report](../docs/running-and-reporting.md), from a small console project |

<!-- end -->

## What you get

- **Bug reports you can paste.** [A failed test](../docs/bug-reports.md) has the steps, the requests, and the environment in its message.
- **Every failure from one run.** Soft assertions come from [Softly](https://github.com/o0lp/Softly). Your tests keep the form that your test framework gives them.
- **API and browser checks in one test.** Send requests with [Fetchly](https://github.com/o0lp/fetchly), and use [Playwright or Selenium](../docs/browser-testing.md) directly, without a wrapper.
- **Phones too.** [Test Android and iOS apps](../docs/mobile-testing.md) with Appium, and websites on phone screens.
- **No fixed delays.** [Waitr](https://github.com/o0lp/waitr) waits until a condition is met.
- **Honest reports.** [Run your suites with one command](../docs/running-and-reporting.md), retry failures, and see flaky tests by name. A crash or a missing result always counts as a failure.
- **The same in every language.** C#, Python, TypeScript and Java have the same rules and the same report, so a team can mix them.

## Practice on a site that is made for tests

You need no app of your own to start. [Testers Playground](https://testersplayground.com/) is our free site for trying out tests, and the examples here use it. It needs no account and has:

- [pages to test in a browser](https://testersplayground.com/), such as forms, tables, pop-ups, and things that show up late,
- [an API](https://testersplayground.com/api-docs) with sign-in, files, slow answers, and errors on demand,
- [a course](https://testersplayground.com/learn) that goes from the first test to a full suite.

## Common questions

### Which test frameworks does it work with?

In C#: NUnit, MSTest, xUnit v2, and xUnit v3. In Python: pytest. In TypeScript and JavaScript: Vitest, Jest, Playwright, and `node:test`. In Java: JUnit 5 and 6, and TestNG.

### Can I add it to tests that I already have?

Yes. In C#, add the package for your test framework and change the base class of one test class at a time. In Python, TypeScript and Java, install the package and use `verify` where you want it. Your other tests keep working as before.

### Can it test mobile apps?

Yes, Android and iOS apps, and websites in the browser of a phone. This uses Appium, so you need its free server and a device, an emulator, or a simulator. iOS also needs a Mac. [Mobile testing](../docs/mobile-testing.md) shows how to set it up in C#. The other languages have no example for phones yet.

### Which versions are supported?

Python 3.11 or later, Node.js 22.21, 24.5 or later, and Java 17 or later. The C# packages target .NET 8, 9, 10, and 11, and .NET Standard 2.0 and 2.1. `Softly.Automation.Execution` needs .NET 8 or later.

### What does it cost?

Nothing. It is open source under the MIT license.
