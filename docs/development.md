# Development and releases

The solution contains a framework-independent package, an execution and reporting package, four runner adapters, two optional browser packages, a package of `dotnet new` templates, and their test projects. Versions are managed in `Directory.Packages.props`; shared build and package metadata are in `Directory.Build.props`. Dependabot checks NuGet packages and GitHub Actions weekly.

CI checks formatting, builds and tests on Linux, Windows, and macOS, packs the packages, and audits dependencies. The tests fail when line coverage of `Softly.Automation.Execution` is below 91%. CodeQL scans that package too. CI also runs `eng/package-check`, small projects outside the solution that use the packed packages as another repository would. Between them they cover every package except the templates, which `eng/template-check.sh` covers: it creates a project for each test runner and browser choice and runs its tests. The test projects target .NET 8, 9, 10, and 11, while the package projects, except `Softly.Automation.Execution`, additionally build .NET Standard 2.0 and 2.1 assets. The `Softly.Automation.SampleTests*` projects hold tests that fail, crash, or hang on purpose; the execution tests run them, and `dotnet test` on the solution does not. Passing those builds alone does not establish support for all compatible runtimes.

## Using the packages before a release

Pack them into a folder, with a version that does not exist yet and is higher than the published one:

```shell
dotnet pack Softly.Automation.slnx -c Release -p:Version=0.6.0-local.1 -o artifacts
```

In the other repository, add that folder as a package source next to nuget.org and reference the version. A `nuget.config` like the one in [`eng/package-check`](https://github.com/o0lp/automation-framework/blob/main/eng/package-check/nuget.config) does this and makes sure that `Softly.Automation*` packages only come from the folder. Raise the number each time you pack: NuGet caches packages by version and does not notice that a file changed.

To check the packages themselves:

```shell
dotnet test eng/package-check -p:SoftlyAutomationVersion=0.6.0-local.1
```

To check the template, which needs Chrome and PowerShell:

```shell
eng/template-check.sh artifacts 0.6.0-local.1
```

CI also attaches the packed files to each run as the `packages` artifact, with the version from `Directory.Build.props`.

## Documentation website

[DocFX](https://dotnet.github.io/docfx/) builds a website from `docs/`, `changelog.md`, the home page in `website/`, and the XML comments of the packages:

```shell
eng/build-website.sh
```

Open it with any local web server, for example `python3 -m http.server --directory website/_site`. The build fails on a broken link.

`website/tests` holds smoke and regression suites for the site, built with the packages in `src`. They open every page, use every control, and check accessibility, small screens, links, and what search engines read. With the site from the command above on port 8080:

```shell
python3 -m http.server 8080 --directory website/_site &
cd website/tests
dotnet build -c Release
pwsh Suites/bin/Release/net10.0/playwright.ps1 install chromium
dotnet run --project Runner -c Release --no-build -- smoke
dotnet run --project Runner -c Release --no-build -- regression
```

The report is in `results/<suite>/summary.md`. Set `BASE_URL` to test a published copy, and `CHROMIUM_PATH` to use a browser that you already have. The run also fails when a page or a control has no passing test.

The `website.yml` workflow builds the site for every pull request that changes it, and runs both suites on it. From `main`, it publishes the site to [o0lp.github.io/automation-framework](https://o0lp.github.io/automation-framework/) with GitHub Pages. This needs the source "GitHub Actions" in the repository settings, under Pages. After that, it runs the smoke suite on the published site. To publish without a change, run the workflow by hand.

The colors and type are in `website/template/public/main.css`, the home page is `website/index.md`, and `website/social.png` (1200 × 630) is shown when somebody shares a link.

### Move the site to a subdomain of o0lp.com

The build is ready for `automation-framework.o0lp.com`. The workflow reads the address from the Pages settings and uses it for the canonical links and the sitemap. On that address, the pages also load the analytics, ads, and privacy choices that all o0lp sites share, from o0lp.com. GitHub redirects the old address to the new one, so links in published packages should keep working. Step 5 checks this.

1. Publish o0lp.com first, because the shared script comes from there.
2. In the [Cloudflare DNS records](https://dash.cloudflare.com/?to=/:account/o0lp.com/dns/records), add a CNAME record named `automation-framework` with the target `o0lp.github.io` and the proxy status "DNS only".
3. In this repository, under [Settings > Pages](https://github.com/o0lp/automation-framework/settings/pages), set the custom domain to `automation-framework.o0lp.com`. When GitHub offers it, select "Enforce HTTPS".
4. Run the [Website workflow](https://github.com/o0lp/automation-framework/actions/workflows/website.yml) on `main`, so that the pages get the new address.
5. Check that an old link, such as [the getting started guide](https://o0lp.github.io/automation-framework/docs/getting-started.html), opens the new address. Then change the links in the README files and `PackageProjectUrl` with the next release.

To see the result before the move, run `SITE_URL=https://automation-framework.o0lp.com eng/build-website.sh`.

## NuGet releases

The `publish.yml` workflow publishes packages when a version tag such as `v0.3.0` is pushed. The tag must match the shared `<Version>` in `Directory.Build.props`. The workflow builds, tests, and packs the solution and runs the package and template checks. It then attests where the packages were built, publishes them, and creates a GitHub release with the packages and an SBOM for each package that holds code or dependencies.

The `v0.1.0` and `v0.2.0` tags exist, but nothing was published for them. The first predates this workflow, and nuget.org refused the packages of the second, which were still named `QA.Automation`. The first published version is therefore 0.3.0. Version 0.4.0 has no tag: its changes were released as part of 0.5.0.

To release a version:

1. Set `<Version>` in `Directory.Build.props`, date its heading in `changelog.md`, and merge.
2. Publish a GitHub release with a new tag for that version, such as `v0.6.0`. This starts the workflow.
3. Check that all nine packages appear on nuget.org, then update `PackageValidationBaselineVersion`.

The workflow depends on this setup:

- A NuGet Trusted Publishing policy for this repository, the `publish.yml` workflow, and the `nuget` environment.
- The NuGet account name as a `NUGET_USER` variable, for the repository or for the `nuget` GitHub Actions environment.
- The `nuget` environment itself. Add required reviewers to it if publishing needs manual approval.

The workflow uses NuGet's OIDC login to obtain a short-lived publishing credential; do not store a NuGet API key in repository secrets.

`eng/push-packages.sh` pushes the packages. It skips a version that is already published, so a failed release can be run again, and fails with the reason when nuget.org refuses a package. Do not replace it with `--skip-duplicate`: nuget.org answers 409 for a reserved package ID as well, and that option then reports success although nothing was published. After a release, check that the packages appear on nuget.org.

Packing compares the public API of each package with the version in `PackageValidationBaselineVersion`, in `Directory.Build.props`, and fails when a change would break a consumer of that version. After each release, set it to the version just published.
