# Development and releases

The solution contains a framework-independent package, an execution and reporting package, four runner adapters, two optional browser packages, and their test projects. Versions are managed in `Directory.Packages.props`; shared build and package metadata are in `Directory.Build.props`. Dependabot checks NuGet packages and GitHub Actions weekly.

CI checks formatting, builds and tests on Linux and Windows, packs the packages, and audits dependencies. It also runs `eng/package-check`, a small project outside the solution that uses the packed packages as another repository would. The test projects target .NET 8, 9, 10, and 11, while the package projects, except `QA.Automation.Execution`, additionally build .NET Standard 2.0 and 2.1 assets. `QA.Automation.SampleTests` holds tests that fail, crash, or hang on purpose; the execution tests run them, and the solution does not. Passing those builds alone does not establish support for all compatible runtimes.

## Using the packages before they are published

Pack them into a folder, with a version that does not exist yet:

```shell
dotnet pack QA.Automation.slnx -c Release -p:Version=0.1.0-local.1 -o artifacts
```

In the other repository, add that folder as a package source next to nuget.org and reference the version. A `nuget.config` like the one in [`eng/package-check`](../eng/package-check/nuget.config) does this and makes sure that `QA.Automation*` packages only come from the folder. Raise the number each time you pack: NuGet caches packages by version and does not notice that a file changed.

To check the packages themselves:

```shell
dotnet test eng/package-check -p:QAAutomationVersion=0.1.0-local.1
```

CI also attaches the packed files to each run as the `packages` artifact, with the version from `Directory.Build.props`.

## NuGet releases

The `publish.yml` workflow publishes packages when a version tag such as `v0.1.0` is pushed. The tag must match the shared `<Version>` in `Directory.Build.props`. The workflow builds, tests, and packs the solution before publishing the packages and creating a GitHub release.

Before the first release:

- Verify the package IDs and NuGet ownership.
- Configure NuGet Trusted Publishing for this repository's GitHub Actions workflow and add the NuGet account name as the `NUGET_USER` variable in the `nuget` GitHub Actions environment.
- Create the `nuget` environment and protect it with required reviewers if publication needs a manual approval gate.

The workflow uses NuGet's OIDC login to obtain a short-lived publishing credential; do not store a NuGet API key in repository secrets.
