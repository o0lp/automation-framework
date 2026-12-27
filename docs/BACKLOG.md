# Backlog

Work on Softly.Automation that is planned or unfinished. Being on the list is no promise: the owner picks what is built.
Items follow the [backlog standard](https://github.com/o0lp/o0lp-site/blob/main/docs/backlog-standard.md).

## Waiting for a person

- [ ] **Publish version 0.6.0 (Release).** Built: `CoverageEvidence`, the pipeline guide and the new website address. Still needed: the owner's yes and the `v0.6.0` release. Acceptance criteria: every package is on nuget.org as 0.6.0; `changelog.md` has the date; `PackageValidationBaselineVersion` is 0.6.0; the o0lp.com tile is still true. After that, [o0lp-site](https://github.com/o0lp/o0lp-site/blob/main/docs/BACKLOG.md) and [practice-automation](https://github.com/o0lp/practice-automation/blob/main/docs/BACKLOG.md) can use `CoverageEvidence`.

## Website

- [ ] **Firefox and WebKit (Website tests).** The suites in `website/tests` only run in Chromium. Acceptance criteria: the smoke and regression suites pass in all three browsers in CI.

## Suggested order

1. **Version 0.6.0,** because two other repositories wait for it.
2. **Firefox and WebKit.**
