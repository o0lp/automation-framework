# Backlog

Work on Softly.Automation that is planned or unfinished. Being on the list is no promise: the owner picks what is built.
Items follow the [backlog standard](https://github.com/o0lp/o0lp-site/blob/main/docs/backlog-standard.md).

## Reports

- [ ] **Failures that are finished bug reports (Reports).** Built on 2026-12-30 for 0.8.0, the owner's request: copy the output of a failed test into a work item without editing. Acceptance criteria: a failed test in each of the four frameworks has the steps, the results, the last request, the build, and no secret in its message; the summary has a report for every failure; the copy button was tried in a real job summary on GitHub; Softly, Fetchly, and Waitr 1.2.0 and this version are on nuget.org. Checked on 2026-12-30: 0.8.0 and the versions of Softly, Fetchly, and Waitr that it needs are on nuget.org, and a failed NUnit test with the packages from there has the right report. Still open: the copy button in a real job summary.

## Languages

- [ ] **Softly.Automation for Python (Languages).** Asked for by the owner on 2026-12-30: support the top testing languages. Built that day in `python/`, with `spec/` for the rules that C# shares. Acceptance criteria: the checks pass on Windows and Linux; `pip install softly-automation` works, checked with version 0.1.0 on 2026-12-30; the website has Python in its guides, built on 2026-12-30 and open until it is live.
- [ ] **Browsers, phones and a template for Python (Languages).** Selenium, Playwright and Appium next to the Python package, and a command that makes a new test project, as in .NET. Acceptance criteria: a test for each in CI, and the table in `spec/README.md` is updated.
- [ ] **Read other result files in Python (Languages).** Add the results of .NET, Unity and JUnit files to a report, as `TestResultFiles` does. Acceptance criteria: shared cases in `spec/` that both languages pass.
- [x] **Softly.Automation for TypeScript (Languages).** On npm as `@o0lp/softly-automation`, for Vitest, Jest, Playwright and `node:test`. Checked on 2026-12-30: the checks pass on Windows and Linux, version 0.1.0 installs from npm and works, and the live website has TypeScript in its guides.
- [ ] **Phones, a template and other result files for TypeScript (Languages).** As the two items for Python above. Browsers need nothing, because Playwright is one of the test runners. Acceptance criteria: the same.
- [x] **Softly.Automation for Java (Languages).** On Maven Central as `com.o0lp:softly-automation`, for JUnit and TestNG. Checked on 2026-12-30: the checks pass on Java 17, 21 and 25 and on Windows, version 0.1.0 and the three packages in it come from Maven Central and work in a new project, and the live website has Java in its guides.
- [ ] **Browsers, phones, a template and other result files for Java (Languages).** As the two items for Python above. Acceptance criteria: the same.
- [x] **An empty `node:test` file is not a pass (Languages).** Found on 2027-01-01: `runTests('node:test', ...)` reports a file without tests as one passed test, as Node.js itself does, so a run of only such files succeeds. Checked on 2027-01-01: an empty file is skipped with a reason, a run with only empty files fails, and a passing test still succeeds when run beside an empty file.

## Releases

- [ ] **Review vulnerable TypeScript development dependencies (Release).** Found on 2027-01-01: `npm audit` reports 18 moderate advisories in Jest and its transitive development dependencies; `npm audit --omit=dev` reports no runtime vulnerabilities. The available Jest fix suggests an out-of-range downgrade to 30.2.0. Acceptance criteria: verify advisory details and compatible fix versions, then update the development dependencies or document why no safe compatible update exists; run `npm run check && npm test` in `typescript/`.
- [ ] **Audit dependencies in a release (Release).** Built on 2026-12-28: the release stops when a dependency of a package is vulnerable or deprecated. Before, only the checks of a pull request did that. Acceptance criteria: the step passed in the next release.
- [x] **Publish version 0.7.0 (Release).** Done on 2026-12-27: all ten packages can be downloaded from nuget.org as 0.7.0, new changes are compared with it, and the o0lp.com tile says that mobile apps can be tested.
- [x] **Publish version 0.6.0 (Release).** Done on 2026-12-27: all nine packages can be downloaded from nuget.org as 0.6.0, and new changes are compared with it.

## Mobile

- [ ] **The Safari test on the iPhone simulator fails (Mobile).** Found on 2026-12-30, on `main` too; it last passed on 2026-12-27. Appium's log shows that Safari opens the page, and that every search for an element after that fails within milliseconds, as if Appium still looked at the page before. `mobile-check.sh` installs the newest `xcuitest` driver, so it may come from a newer version of that or of iOS. Acceptance criteria: the cause is known; the iPhone job passes on `main`; `docs/mobile-testing.md` says what people have to do, if anything.

## Website

- [x] **Copyright notice (Website).** Asked for by the owner on 2026-12-27. Done that day: every page shows “© 2026 o0lp” at the bottom, and the smoke suite checks it.
- [x] **Firefox and WebKit (Website tests).** Done on 2026-12-28: the smoke and regression suites pass in Chromium, Firefox, and WebKit in the `website.yml` workflow.
- [ ] **A tour for new visitors (Website).** Asked for by the owner on 2026-12-30 for every site. Built: a small card offers four short steps on the first visit to the home page, and “Take the tour” starts it again. The regression suite passes in Chromium. Acceptance criteria: the suites pass in all three browsers; on the published site, somebody new is asked once, after the question about privacy where there is one; “Take the tour” works on a phone.
- [ ] **A video demo on the home page (Website).** Asked for by the owner on 2026-12-30. Built: a real browser test that finds four bugs, with its real output, and a test that plays it. The owner approved it on 2026-12-29, and it was filmed again for the bug reports of 0.8.0. Acceptance criteria: it plays on the live site, on a computer and an iPhone.
- [x] **More guides, with a choice of programming language (Website).** Asked for by the owner on 2026-12-30. Checked that day: the home page and five guides have a dropdown for C#, Python, TypeScript and Java, the smoke and regression suites pass on the live site, and `eng/guide-examples.mjs` runs all examples that are not C#.
- [ ] **Python, TypeScript and Java in the other guides (Website).** Found on 2026-12-30: parallel tests, shared setup, browser testing, mobile testing and the test pipeline have C# examples only, and the list of guides says so. Acceptance criteria: each has all languages that can do it, or says which can't; `eng/guide-examples.mjs` runs the new examples.
- [ ] **True dates in the sitemap (Website).** Asked for by the owner on 2026-12-30 for every website. DocFX dated every page with the time of the build, and listed the home page by an address that it doesn’t call itself. Built: dates from comparing with the published pages, and the key that lets Bing hear about changes. Acceptance criteria: `/pages.json` is live; after a later change, only the changed pages have a new date; the job in o0lp-site says that IndexNow took the pages.
- [ ] **An icon and a readable name in Google's results (Website).** Asked for by the owner on 2026-12-28, after Google showed a blank globe and the address twice. Built: the name in the data for search engines on the home page. The icon was a PNG already. Google takes days to weeks to show a change. Acceptance criteria: the suites pass on the live site, and Google's results show the icon and the name.

## Suggested order

1. **Failures that are finished bug reports.** Version 0.8.0 is published. Try the copy button in a real job summary on GitHub.
2. **Python, TypeScript and Java in the other guides of the website.** Then their browsers, phones and templates.
