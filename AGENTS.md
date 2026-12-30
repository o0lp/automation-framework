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
- `website/`: the documentation site, built from `docs/` and the XML comments with `eng/build-website.sh`. The build fails on a broken link. The address comes from the GitHub Pages settings, so do not write it into the build. `docs/BACKLOG.md` is not part of the site. In `docs/`, link to files outside that folder with absolute GitHub links, and give a new page an entry in `docs/toc.yml` and a description in `website/docfx.json`.
- `website/tests`: smoke and regression suites for that site, in Chromium, Firefox, and WebKit, outside the solution. They use the packages from `src`. A page or a control without a passing test fails the run, so add its test there. `website/template/public/main.js` gives the parts that DocFX makes their test ids.
- `website/video`: the demo on the home page. Film it again after a release that changes what a failed test prints, as [the development guide](docs/development.md#documentation-website) says. Do not edit the part of `website/index.md` between the `demo` comments.
