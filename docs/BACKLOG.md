# Backlog

Work on Softly.Automation that is planned or unfinished. Being on the list is no promise: the owner picks what is built.
Items follow the [backlog standard](https://github.com/o0lp/o0lp-site/blob/main/docs/backlog-standard.md).

## Releases

- [ ] **Publish version 0.7.0 (Release).** Built: `Softly.Automation.Appium`, `--mobile` in the template, and the mobile testing guide. Still needed: the owner's yes and the `v0.7.0` release. Acceptance criteria: all ten packages are on nuget.org as 0.7.0; `changelog.md` has the date; `PackageValidationBaselineVersion` is 0.7.0, also for the Appium package; the pull request for the o0lp.com tile is merged.
- [x] **Publish version 0.6.0 (Release).** Done on 2026-12-27: all nine packages can be downloaded from nuget.org as 0.6.0, and new changes are compared with it.

## Website

- [ ] **Firefox and WebKit (Website tests).** The suites in `website/tests` only run in Chromium. Acceptance criteria: the smoke and regression suites pass in all three browsers in CI.

## Suggested order

1. **Version 0.7.0.**
2. **Firefox and WebKit.**
