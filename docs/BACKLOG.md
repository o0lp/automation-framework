# Backlog

Work on Softly.Automation that is planned or unfinished. Being on the list is no promise: the owner picks what is built.
Items follow the [backlog standard](https://github.com/o0lp/o0lp-site/blob/main/docs/backlog-standard.md).

## Releases

- [x] **Publish version 0.7.0 (Release).** Done on 2026-12-27: all ten packages can be downloaded from nuget.org as 0.7.0, new changes are compared with it, and the o0lp.com tile says that mobile apps can be tested.
- [x] **Publish version 0.6.0 (Release).** Done on 2026-12-27: all nine packages can be downloaded from nuget.org as 0.6.0, and new changes are compared with it.

## Website

- [x] **Copyright notice (Website).** Asked for by the owner on 2026-12-27. Done that day: every page shows “© 2026 o0lp” at the bottom, and the smoke suite checks it.
- [ ] **Firefox and WebKit (Website tests).** The suites in `website/tests` only run in Chromium. Acceptance criteria: the smoke and regression suites pass in all three browsers in CI.
- [ ] **An icon and a readable name in Google's results (Website).** Asked for by the owner on 2026-12-28, after Google showed a blank globe and the address twice. Built: the name in the data for search engines on the home page. The icon was a PNG already. Google takes days to weeks to show a change. Acceptance criteria: the suites pass on the live site, and Google's results show the icon and the name.

## Suggested order

1. **Firefox and WebKit.**
