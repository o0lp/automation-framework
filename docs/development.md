# Development and releases

The solution contains a framework-independent package, an execution and reporting package, four runner adapters, two optional browser packages, an optional mobile package, a package of `dotnet new` templates, and their test projects. Versions are managed in `Directory.Packages.props`; shared build and package metadata are in `Directory.Build.props`. Dependabot checks NuGet packages and GitHub Actions weekly.

CI checks formatting, builds and tests on Linux, Windows, and macOS, packs the packages, and audits dependencies. The tests fail when line coverage of `Softly.Automation.Execution` is below 91%. CodeQL scans that package too. CI also runs `eng/package-check`, small projects outside the solution that use the packed packages as another repository would. Between them they cover every package except the templates, which `eng/template-check.sh` covers: it creates a project for each test runner and browser choice, and one with the mobile sample for each runner, and runs their tests. The mobile test in them runs in the `mobile.yml` workflow instead, on an Android emulator and an iPhone simulator. The test projects target .NET 8, 9, 10, and 11, while the package projects, except `Softly.Automation.Execution`, additionally build .NET Standard 2.0 and 2.1 assets. The `Softly.Automation.SampleTests*` projects hold tests that fail, crash, or hang on purpose; the execution tests run them, and `dotnet test` on the solution does not. Passing those builds alone does not establish support for all compatible runtimes.

## Using the packages before a release

Pack them into a folder, with a version that does not exist yet and is higher than the published one:

```shell
dotnet pack Softly.Automation.slnx -c Release -p:Version=0.8.0-local.1 -o artifacts
```

In the other repository, add that folder as a package source next to nuget.org and reference the version. A `nuget.config` like the one in [`eng/package-check`](https://github.com/o0lp/automation-framework/blob/main/eng/package-check/nuget.config) does this and makes sure that `Softly.Automation*` packages only come from the folder. Raise the number each time you pack: NuGet caches packages by version and does not notice that a file changed.

To check the packages themselves:

```shell
dotnet test eng/package-check -p:SoftlyAutomationVersion=0.8.0-local.1
```

To check the template, which needs Chrome and PowerShell:

```shell
eng/template-check.sh artifacts 0.8.0-local.1
```

To run the mobile tests, start an Android emulator or an iOS simulator. The script installs Appium in a temporary folder:

```shell
eng/mobile-check.sh artifacts 0.8.0-local.1 android
MOBILE_DEVICE=<ID of the simulator> eng/mobile-check.sh artifacts 0.8.0-local.1 ios
```

CI also attaches the packed files to each run as the `packages` artifact, with the version from `Directory.Build.props`.

## Documentation website

[DocFX](https://dotnet.github.io/docfx/) builds a website from `docs/`, `changelog.md`, the home page in `website/`, and the XML comments of the packages:

```shell
eng/build-website.sh
```

Open it with any local web server, for example `python3 -m http.server --directory website/_site`. The build fails on a broken link.

The Python and TypeScript examples of the guides that start with the name of their file are run with the released packages, on Linux or a Mac:

```shell
node eng/guide-examples.mjs
```

`website/tests` holds smoke and regression suites for the site, built with the packages in `src`. They open every page, use every control, and check accessibility, small screens, links, and what search engines read. With the site from the command above on port 8080:

```shell
python3 -m http.server 8080 --directory website/_site &
cd website/tests
dotnet build -c Release
pwsh Suites/bin/Release/net10.0/playwright.ps1 install chromium firefox webkit
dotnet run --project Runner -c Release --no-build -- smoke
dotnet run --project Runner -c Release --no-build -- regression
dotnet run --project Runner -c Release --no-build -- regression firefox
```

The last word is the browser: `chromium`, which is the default, `firefox`, or `webkit`, the engine of Safari. The report is in `results/<browser>/<suite>/summary.md`. Set `BASE_URL` to test a published copy, and `CHROMIUM_PATH` to use a Chromium that you already have. The run also fails when a page or a control has no passing test.

The `website.yml` workflow builds the site for every pull request that changes it, and runs both suites on it in all three browsers. From `main`, it publishes the site to [automation-framework.o0lp.com](https://automation-framework.o0lp.com/) with GitHub Pages. This needs the source "GitHub Actions" in the repository settings, under Pages. After that, it runs the smoke suite on the published site in Chromium. To publish without a change, run the workflow by hand.

The colors and type are in `website/template/public/main.css`, the home page is `website/index.md`, and `website/social.png` (1200 × 630) is shown when somebody shares a link. `eng/build-website.sh` adds the tags for search engines, such as the name that Google shows above the address. `eng/sitemap.mjs`, which needs [Node.js](https://nodejs.org/), then dates the pages in the sitemap: a published build compares each page with the one online, and `/pages.json` holds what it compares. A page without a known date gets none, because search engines stop trusting a sitemap with wrong dates. The file named after `INDEX_NOW_KEY` lets [IndexNow](https://www.indexnow.org/documentation) tell Bing about changed pages. A job in [o0lp/o0lp-site](https://github.com/o0lp/o0lp-site) does that twice an hour. Test the script with `node --test eng/sitemap.test.mjs`.

The home page has a demo video. It is filmed in [o0lp/o0lp-site](https://github.com/o0lp/o0lp-site/blob/main/docs/demo-videos.md#film-the-packages), from a real test with the published packages. That writes the files in `website/video` and the part of `website/index.md` between the two `demo` comments, so do not edit that part by hand. Film it again after a release that changes what a failed test prints. `website/template/public/demo.js` is a copy of `shared/demo.js` there.

The home page offers people a short tour on their first visit, and "Take the tour" starts it again. Its steps are in `website/template/public/main.js`, so check them when you change the home page. An automated browser is never asked. `tour.js` and `tour.css` beside it are copies from [o0lp/o0lp-site](https://github.com/o0lp/o0lp-site/blob/main/docs/tour.md): change them there first.

### The address

The site moved from `o0lp.github.io/automation-framework` to `automation-framework.o0lp.com` in December 2026. GitHub redirects the old address, which is in packages up to 0.5.1. Keep the custom domain in [Settings > Pages](https://github.com/o0lp/automation-framework/settings/pages), and the CNAME record `automation-framework` to `o0lp.github.io` with the proxy status "DNS only" in Cloudflare, or those links stop working.

The workflow reads the address from the Pages settings and uses it for the canonical links and the sitemap. On a subdomain of o0lp.com, the pages also load the analytics, ads, and privacy choices that all o0lp sites share, from o0lp.com. To build for another address, set `SITE_URL`.

## NuGet releases

The `publish.yml` workflow publishes packages when a version tag such as `v0.3.0` is pushed. The tag must match the shared `<Version>` in `Directory.Build.props`. The workflow builds, tests, and packs the solution and runs the package and template checks. It stops when a dependency of a package is vulnerable or deprecated. It then attests where the packages were built, publishes them, and creates a GitHub release with the packages and an SBOM for each package that holds code or dependencies.

The `v0.1.0` and `v0.2.0` tags exist, but nothing was published for them. The first predates this workflow, and nuget.org refused the packages of the second, which were still named `QA.Automation`. The first published version is therefore 0.3.0. Version 0.4.0 has no tag: its changes were released as part of 0.5.0.

To release a version:

1. Set `<Version>` in `Directory.Build.props`, date its heading in `changelog.md`, and merge.
2. Publish a GitHub release with a new tag for that version, such as `v0.7.0`. This starts the workflow.
3. Check that all ten packages appear on nuget.org, then update `PackageValidationBaselineVersion`.

The workflow depends on this setup:

- A NuGet Trusted Publishing policy for this repository, the `publish.yml` workflow, and the `nuget` environment.
- The NuGet account name as a `NUGET_USER` variable, for the repository or for the `nuget` GitHub Actions environment.
- The `nuget` environment itself. Add required reviewers to it if publishing needs manual approval.

The workflow uses NuGet's OIDC login to obtain a short-lived publishing credential; do not store a NuGet API key in repository secrets.

`eng/push-packages.sh` pushes the packages. It skips a version that is already published, so a failed release can be run again, and fails with the reason when nuget.org refuses a package. Do not replace it with `--skip-duplicate`: nuget.org answers 409 for a reserved package ID as well, and that option then reports success although nothing was published. After a release, check that the packages appear on nuget.org.

Packing compares the public API of each package with the version in `PackageValidationBaselineVersion`, in `Directory.Build.props`, and fails when a change would break a consumer of that version. After each release, set it to the version just published.

## The Python package

`softly-automation` is in [`python/`](https://github.com/o0lp/automation-framework/tree/main/python), with its own version in `python/pyproject.toml`. The `python-publish.yml` workflow runs on a `python-vX.Y.Z` tag that matches it, tests the built package, and publishes it to PyPI with Trusted Publishing, from the `pypi` environment. Softly, Fetchly and Waitr have to be on PyPI first.

## The TypeScript package

`@o0lp/softly-automation` is in [`typescript/`](https://github.com/o0lp/automation-framework/tree/main/typescript), with its own version in `typescript/package.json`. The `typescript-publish.yml` workflow runs on a `typescript-vX.Y.Z` tag that matches it, tests the packed package, and publishes it to npm with a trusted publisher, from the `npm` environment. npm trusts a workflow only for a package that exists, so the first version is published from a computer. Softly, Fetchly and Waitr have to be on npm first.

## The Java package

`com.o0lp:softly-automation` is in [`java/`](https://github.com/o0lp/automation-framework/tree/main/java), with its own version in `java/pom.xml`. The `java-publish.yml` workflow runs on a `java-vX.Y.Z` tag that matches it, tests the finished package, signs it, and sends it to Maven Central from the `maven-central` environment. Somebody then publishes it at [central.sonatype.com](https://central.sonatype.com/publishing/deployments). Softly, Fetchly and Waitr have to be on Maven Central first.
