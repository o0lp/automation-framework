# Development and releases

The solution contains a framework-independent package, four runner adapters, two optional browser packages, and their test projects. Versions are managed in `Directory.Packages.props`; shared build and package metadata are in `Directory.Build.props`. Dependabot checks NuGet packages and GitHub Actions weekly.

CI checks formatting, builds and tests on Linux and Windows, packs the packages, and audits dependencies. The test projects target .NET 8, 9, 10, and 11, while the package projects additionally build .NET Standard 2.0 and 2.1 assets. Passing those builds alone does not establish support for all compatible runtimes.

Automated publication is not configured. Before a release, verify package IDs and ownership and configure an appropriately protected publishing workflow and NuGet credentials.
