# Agent instructions

For any coding agent that works in this repository. `CLAUDE.md` and `.github/copilot-instructions.md` point here, so change the rules in this file.

## What this is

A QA automation testing framework for .NET, published as NuGet packages named `Softly.Automation*`. It is built on Softly (soft assertions), Fetchly (HTTP), and Waitr (waits):

- `src/Softly.Automation`: shared dependencies, and `TestRecorder`, which puts requests and waits into the log and the bug report of a test. `SoftlyTest` starts it.
- `src/Softly.Automation.{MSTest,NUnit,XUnit,XUnit.V3}`: `SoftlyTest`, which inherits the matching Softly adapter, and the older name `Automation*Tests`, which inherits `SoftlyTest`. Use `SoftlyTest` in docs and new code. A class cannot be named `Softly`, because that is a namespace.
- `src/Softly.Automation.{Selenium,Playwright}`: optional browser dependencies, no code.
- `src/Softly.Automation.Appium`: optional dependencies for Android and iOS tests, no code. The `mobile.yml` workflow runs `eng/mobile-check.sh` on an emulator and a simulator. Appium's client can break with a new Selenium version, so look at that workflow after an update of either.
- `src/Softly.Automation.Execution`: runs programs and test suites, checks budgets, compares what passing tests did with what should be tested, and writes reports. It has no dependencies.
- `src/Softly.Automation.Templates`: the `dotnet new softly-tests` template. `content/` is not compiled with the solution, so check a change with `eng/template-check.sh`. Keep its package versions equal to `Directory.Packages.props`; the check compares them.
- `src/Softly.Automation.Sample*`: programs and tests that the execution tests start. Some fail, crash, or hang on purpose. Do not fix them.
- `website/`: the documentation site, built from `docs/` and the XML comments with `eng/build-website.sh`. `eng/sitemap.mjs` dates the pages in the sitemap by what changed on them, never by the time of the build. The build fails on a broken link. The address comes from the GitHub Pages settings, so do not write it into the build. `docs/BACKLOG.md` is not part of the site. In `docs/`, link to files outside that folder with absolute GitHub links, and give a new page an entry in `docs/toc.yml` and a description in `website/docfx.json`.
- `website/tests`: smoke and regression suites for that site, in Chromium, Firefox, and WebKit, outside the solution. They use the packages from `src`. A page or a control without a passing test fails the run, so add its test there. `website/template/public/main.js` gives the parts that DocFX makes their test ids.
- `website/video`: the demo on the home page. Film it again after a release that changes what a failed test prints, as [the development guide](docs/development.md#documentation-website) says. Do not edit the part of `website/index.md` between the `demo` comments.
- The tour of the home page has its steps in `website/template/public/main.js`. Check them when you change that page. `tour.js` and `tour.css` there are copies: change them in o0lp/o0lp-site first.
- `python/`: Softly.Automation for Python, one package with its own version. `spec/` has the cases for every language.
- `typescript/`: Softly.Automation for TypeScript and JavaScript, one package with its own version. `src/reporters` runs inside Vitest, Jest, Playwright and `node:test`. The tests in `test/suites` fail, crash or hang on purpose. Do not fix them.
- `java/`: Softly.Automation for Java, one package with its own version. The tests in `examples` fail, crash or hang on purpose. Do not fix them.
- `eng/package-check`: uses the packed packages as another repository would. It is outside the solution.

## Do not break consumers

- Do not remove, rename, or change the signature of a public type or member. Add a new one, and mark the old one `[Obsolete]` if it must go.
- Packing compares each package with the last published version and fails on a breaking API change. Do not suppress that error.
- Do not remove a target framework, rename a package, or change a base class's parent to an unrelated type.
- Adding a positional parameter to a public record changes its constructor. Add an `init` property instead.
- Treat documented outcomes, exit codes, and report file names as part of the API.

## Design rules

- Keep `Softly.Automation.Execution` free of package dependencies and independent of any test framework.
- A failure is a bug report that people paste without editing, so test what it says. `BugReports` in Execution repeats the marker lines of Softly, because it has no dependencies: keep them equal. See [docs/bug-reports.md](docs/bug-reports.md).
- Do not wrap Softly, Fetchly, Waitr, Selenium, Playwright, or Appium. Consumers use those APIs directly, and own their browsers and devices.
- A run must never look better than it was. A crash, a timeout, a missing result, or a missing measurement is a failure.
- Fixes to Softly, Fetchly, or Waitr belong in their own repositories.

## Keeping the languages in sync

Softly.Automation exists for .NET and, in `python/`, `typescript/` and `java/`, for Python, TypeScript and Java. A user must get the same rules, the same report and the same bug report in each. Read [spec/README.md](spec/README.md) before you change a report, a budget, coverage, retries, or what is recorded in any of them.

1. **Start in `spec/`.** Add the case for a new option, a changed rule or a bug there first. The tests of every
   language run it, so they fail until each language does it.
2. **Change every language in the same pull request.** If one has to wait, say so in the table of
   `spec/README.md` and add a backlog item. Never leave it out silently.
3. **A bug in one language is a question for all.** Check the others, and say in the pull request what you found.
4. **Follow each language where it differs,** such as seconds in Python, milliseconds in TypeScript, `Duration` in Java and `TimeSpan` in C#. What counts as a failure, and what a report says,
   never differs.
5. **Never delete or weaken a case** to get a language to pass.
6. **Documentation too.** Update the README and examples of each language that you changed. In the pull request,
   list each language with "changed", "nothing needed" or "waits, see backlog".
7. **A new language** gets its own folder, a runner for `spec/`, its column in the table, a workflow that also
   runs when `spec/` changes, and a line here.

After a change in `python/` or `spec/`, run in the `python` folder:
`pip install -e . --group dev`, then `ruff format --check && ruff check && mypy && pytest`.
After a change in `typescript/` or `spec/`, run in the `typescript` folder: `npm ci`, then `npm run check && npm test`.
After a change in `java/` or `spec/`, run in the `java` folder: `./unreleased.sh` once, then `mvn spotless:check verify`. `mvn spotless:apply` formats the code.

## Before finishing a change

Run these with the .NET 11 SDK and the .NET 8, 9, and 10 runtimes installed:

```shell
dotnet format Softly.Automation.slnx
dotnet build Softly.Automation.slnx -c Release
dotnet test Softly.Automation.slnx -c Release --no-build
```

- The build must have no warnings. Follow `.editorconfig`, and do not suppress a diagnostic to get past it.
- `Softly.Automation.Execution` must keep at least 91% line coverage. Do not lower the threshold or exclude hand-written code.
- Add a regression test for each fix. Test changes to `DotNetTestRunner` or `TestResultFiles` with NUnit, MSTest, and xUnit, because their result files differ.
- After a packaging change, also run the [package and template checks](docs/development.md#using-the-packages-before-a-release).

## Backlog

Planned work is in [docs/BACKLOG.md](docs/BACKLOG.md), in the format of the [backlog standard](https://github.com/o0lp/o0lp-site/blob/main/docs/backlog-standard.md).

- When asked what to do next, use its suggested order. A direct request from the owner comes first.
- When asked for new work, look for it there first. If an item covers it, tell the owner which one. If not, add it with acceptance criteria before you build it.
- Update the item in the same pull request. Tick it only when its acceptance criteria were checked, not when the code is written. Add follow-up work that you find but don't do.

## Documentation and versions

- `README.md` in a `src/Softly.Automation.*` folder is that package's page on nuget.org. Use absolute links in it, to the website for guides, and compile its examples when you change them.
- **Keep the languages in sync.** A guide shows each example in every programming language that can be installed, directly below each other in `docs/`, and the website makes a dropdown of them. A change to an example, a guide or a package is a change in all of them, in the same pull request. Text for one language stands between `<!-- only:python -->` and `<!-- end -->`. Say so when something exists in one language only. Never show a language before its package can be installed. The languages are `csharp`, `python`, `typescript` and `java`.
- Run the examples of a guide that you change. `node eng/guide-examples.mjs` runs the Python and TypeScript blocks that start with the name of their file, such as `# tests/test_cart.py`. Never rename or remove a guide, because people link to it. The guides of Softly, Fetchly and Waitr are in [o0lp/o0lp-site](https://github.com/o0lp/o0lp-site/blob/main/packages/README.md), and need the same change when they show the same thing.
- For every pull request, audit `README.md`, the package READMEs, `docs/`, `changelog.md`, `CONTRIBUTING.md`, and this file against the code. Fix what is stale, and summarize the audit in the pull request.
- A change to a shipped package needs an entry in `changelog.md`. `<Version>` in `Directory.Build.props` follows SemVer and must match the release tag.
- Do not say that a package is published, or that a platform is supported, unless you checked.
- Merging to `main` publishes the website. When a change affects what a visitor reads, check `website/index.md` as well as `docs/`.
- o0lp.com also describes this project, in [o0lp/o0lp-site](https://github.com/o0lp/o0lp-site). When a change makes that wrong, open a pull request there too and link the two. Follow [its guide](https://github.com/o0lp/o0lp-site/blob/main/docs/keeping-in-step.md). Say in the pull request here what the website and o0lp.com need, or that they need nothing.
