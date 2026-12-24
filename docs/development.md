# Development and releases

The solution contains a framework-independent package, four runner adapters, two optional browser packages, and their test projects. Versions are managed in `Directory.Packages.props`; shared build and package metadata are in `Directory.Build.props`. Dependabot checks NuGet packages and GitHub Actions weekly.

CI checks formatting, builds and tests on Linux and Windows, packs the packages, and audits dependencies. The test projects target .NET 8, 9, 10, and 11, while the package projects additionally build .NET Standard 2.0 and 2.1 assets. Passing those builds alone does not establish support for all compatible runtimes.

## NuGet releases

The `publish.yml` workflow publishes packages when a version tag such as `v0.1.0` is pushed. The tag must match the shared `<Version>` in `Directory.Build.props`. The workflow builds, tests, and packs the solution before publishing the packages and creating a GitHub release.

Before the first release:

- Verify the package IDs and NuGet ownership.
- Configure NuGet Trusted Publishing for this repository's GitHub Actions workflow and add the NuGet account name as the `NUGET_USER` variable in the `nuget` GitHub Actions environment.
- Create the `nuget` environment and protect it with required reviewers if publication needs a manual approval gate.

The workflow uses NuGet's OIDC login to obtain a short-lived publishing credential; do not store a NuGet API key in repository secrets.
