# Backlog

Work on Softly.Automation that is planned or unfinished. Being on the list is no promise: the owner picks what is built.
Items follow the [backlog standard](https://github.com/o0lp/o0lp-site/blob/main/docs/backlog-standard.md).

## Releases

- [ ] **Audit dependencies in a release (Release).** Built on 2026-12-28: the release stops when a dependency of a package is vulnerable or deprecated. Before, only the checks of a pull request did that. Acceptance criteria: the step passed in the next release.
- [x] **Publish version 0.7.0 (Release).** Done on 2026-12-27: all ten packages can be downloaded from nuget.org as 0.7.0, new changes are compared with it, and the o0lp.com tile says that mobile apps can be tested.
- [x] **Publish version 0.6.0 (Release).** Done on 2026-12-27: all nine packages can be downloaded from nuget.org as 0.6.0, and new changes are compared with it.

## Website

- [x] **Copyright notice (Website).** Asked for by the owner on 2026-12-27. Done that day: every page shows “© 2026 o0lp” at the bottom, and the smoke suite checks it.
- [x] **Firefox and WebKit (Website tests).** Done on 2026-12-28: the smoke and regression suites pass in Chromium, Firefox, and WebKit in the `website.yml` workflow.
- [ ] **A video demo on the home page (Website).** Asked for by the owner on 2026-12-30. Built: a real browser test that finds four bugs, with its real output, and a test that plays it. Acceptance criteria: the owner approved it; it plays on the live site, on a computer and an iPhone; it is filmed again with the new failure output once that is released.
- [ ] **More guides, with a choice of programming language (Website).** Asked for by the owner on 2026-12-30: advanced documentation, a dropdown for the language, and instructions for agents that keep the languages in sync. Built: guides for testing an API, running tests in parallel and finding out why a test failed, whose C# examples ran with 0.7.0, and the dropdown, which appears on a page with code in two languages. Acceptance criteria: the suites pass on the live site; the dropdown works there with the first real second language.
- [ ] **An icon and a readable name in Google's results (Website).** Asked for by the owner on 2026-12-28, after Google showed a blank globe and the address twice. Built: the name in the data for search engines on the home page. The icon was a PNG already. Google takes days to weeks to show a change. Acceptance criteria: the suites pass on the live site, and Google's results show the icon and the name.

## Suggested order

Nothing is planned at the moment.
