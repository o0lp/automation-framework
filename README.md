# Softly.Automation

[![CI](https://github.com/o0lp/automation-framework/actions/workflows/ci.yml/badge.svg)](https://github.com/o0lp/automation-framework/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Softly.Automation.svg)](https://www.nuget.org/packages/Softly.Automation)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/o0lp/automation-framework/blob/main/LICENSE)
[![Sponsor](https://img.shields.io/badge/sponsor-GitHub%20Sponsors-ea4aaa?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/o0lp)
[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-support-FFDD00?logo=buymeacoffee&logoColor=black)](https://buymeacoffee.com/greggismonb)

Softly.Automation is a QA automation testing framework for .NET. Use it to write API, browser, mobile, and end-to-end tests in C#, with [Softly](https://github.com/o0lp/Softly) for soft assertions, [Fetchly](https://github.com/o0lp/fetchly) for HTTP requests, and [Waitr](https://github.com/o0lp/waitr) for condition-based waits.

Also for [Python](https://github.com/o0lp/automation-framework/tree/main/python) (`pip install softly-automation`), [TypeScript](https://github.com/o0lp/automation-framework/tree/main/typescript) (`npm install --save-dev @o0lp/softly-automation`) and [Java](https://github.com/o0lp/automation-framework/tree/main/java) (`com.o0lp:softly-automation` on Maven Central), with the same rules and the same reports. This page is about .NET.

**[Documentation](https://automation-framework.o0lp.com/)** · [Getting started](https://automation-framework.o0lp.com/docs/getting-started.html) · [API reference](https://automation-framework.o0lp.com/api/Softly.Automation.Execution.html) · [Changelog](https://automation-framework.o0lp.com/changelog.html)

- **One base class.** Inherit `SoftlyTest` and every Softly assertion in the test is recorded, so a test reports all of its failures and not only the first.
- **A failed test is a finished bug report.** Copy it from the pipeline into Jira, Azure Boards, or GitHub. It has the steps, the expected and actual results, the last requests with a `curl` command, and the build, with secrets masked. [See one](#a-failed-test-is-a-finished-bug-report).
- **API, browser, and mobile checks together.** Fetchly and Waitr are ready to use, with optional Selenium, Playwright, and Appium packages.
- **Reports you can trust.** `Softly.Automation.Execution` splits and retries a suite, lists flaky tests instead of hiding them, and treats a crash, a timeout, or a missing result as a failure.
- **Your runner, your browser, your device.** Works with MSTest, NUnit, xUnit v2, and xUnit v3, and does not wrap the libraries that you already know.

## A failed test is a finished bug report

This is the output of a failed test. Copy it from the log and paste it into a work item. There is nothing to edit:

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

You get this by inheriting `SoftlyTest`, without any code. [How it works](https://automation-framework.o0lp.com/docs/bug-reports.html)

> **Support Softly.Automation.** Softly.Automation is free and MIT licensed. If it helps your team, please consider [sponsoring on GitHub](https://github.com/sponsors/o0lp) or [buying me a coffee](https://buymeacoffee.com/greggismonb). Your support helps fund maintenance and improvements.

## Packages

| Package | Purpose |
|---|---|
| `Softly.Automation` | Shared dependencies, and the recorder that puts requests and waits into a bug report. |
| `Softly.Automation.Execution` | Runs desktop programs and test suites, checks measured budgets, finds what has no test, and writes merged reports. |
| `Softly.Automation.MSTest` | MSTest base class `SoftlyTest`. |
| `Softly.Automation.NUnit` | NUnit base class `SoftlyTest`. |
| `Softly.Automation.XUnit` | xUnit v2 base class `SoftlyTest`. |
| `Softly.Automation.XUnit.V3` | xUnit v3 base class `SoftlyTest`. |
| `Softly.Automation.Selenium` | Optional Selenium dependencies and Waitr Selenium waits. |
| `Softly.Automation.Playwright` | Optional Playwright dependencies and Waitr Playwright waits. |
| `Softly.Automation.Appium` | Optional Appium dependencies for Android and iOS, and Waitr waits. |
| `Softly.Automation.Templates` | `dotnet new softly-tests`, which creates a test project to start from. |

All packages share one version. `Softly.Automation.Execution` has no dependencies. Each adapter depends on `Softly.Automation` and the matching Softly adapter. Install a test runner and its test SDK separately in your test project. The browser and mobile packages are independent of the runner adapters and can be added alongside whichever adapter you use.

## Install

Start a new test project from the template. Its sample tests pass right away:

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser selenium
dotnet test Shop.Tests
```

`--runner` is `nunit`, `mstest`, or `xunit`, and `--browser` is `none`, `playwright`, or `selenium`. Playwright also needs its [browsers](https://playwright.dev/dotnet/docs/browsers) installed. Add `--mobile` for an Android and iOS test, which needs [Appium and a device or emulator](https://automation-framework.o0lp.com/docs/mobile-testing.html).

Or add the package for your test runner to an existing test project:

```shell
dotnet add package Softly.Automation.NUnit       # or .MSTest, .XUnit, .XUnit.V3
dotnet add package Softly.Automation.Playwright  # optional, or .Selenium
dotnet add package Softly.Automation.Appium      # optional, for Android and iOS
dotnet add package Softly.Automation.Execution   # optional, for a console project that runs and reports suites
```

## Quick start

For example, with MSTest, inherit from the adapter base class. It delegates per-test assertion setup and cleanup to Softly. Fetchly and Waitr APIs remain directly available:

```csharp
using Fetchly;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
using Softly.Extensions;

[TestClass]
public sealed class ExampleTests : SoftlyTest
{
    [TestMethod]
    public async Task Example()
    {
        var request = new ServiceRequest { Route = "https://example.test/items/42" };
        using var response = await request.ExecuteAsync();
        response.HttpStatusCode.IsOk();
    }
}
```

Replace the example URL with an accessible endpoint. `await` is still required for asynchronous requests and waits; condition-based waits are not a replacement for awaiting work.

Teams can put shared setup in their own class that inherits `SoftlyTest`, or keep an existing base class. See [extending the base class](https://automation-framework.o0lp.com/docs/extending.html).

See the [documentation guide](https://automation-framework.o0lp.com/docs/) for runner base classes, [a test pipeline from scratch](https://automation-framework.o0lp.com/docs/test-pipeline.html), [running programs and reporting](https://automation-framework.o0lp.com/docs/running-and-reporting.html), [browser support](https://automation-framework.o0lp.com/docs/browser-testing.html), [mobile testing](https://automation-framework.o0lp.com/docs/mobile-testing.html), local builds, and release setup. Packages target .NET Standard 2.0 and 2.1, and .NET 8, 9, 10, and 11, except `Softly.Automation.Execution`, which targets only .NET 8 and later. The NUnit adapter is tested with NUnit 5. This repository has not verified every compatible host, including .NET Framework and Unity; dependencies may impose additional restrictions.

## Development

```shell
dotnet restore Softly.Automation.slnx
dotnet format Softly.Automation.slnx --verify-no-changes --no-restore
dotnet build Softly.Automation.slnx -c Release --no-restore
dotnet test Softly.Automation.slnx -c Release --no-build
dotnet pack Softly.Automation.slnx -c Release --no-build -o artifacts
```

Running all tests requires the .NET 11 SDK and the .NET 8, 9, and 10 runtimes. See [CONTRIBUTING.md](https://github.com/o0lp/automation-framework/blob/main/CONTRIBUTING.md), and [AGENTS.md](https://github.com/o0lp/automation-framework/blob/main/AGENTS.md) if you work with a coding agent. Report security problems as described in [SECURITY.md](https://github.com/o0lp/automation-framework/blob/main/SECURITY.md).
