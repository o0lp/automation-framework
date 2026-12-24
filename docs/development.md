# Development and releases

The solution contains a framework-independent package, four adapter packages, and one test project per runner. Versions are managed in `Directory.Packages.props`; shared build and package metadata are in `Directory.Build.props`.

CI checks formatting, builds and tests on Linux and Windows, packs the packages, and audits dependencies. The test projects target .NET 8, 9, 10, and 11, while the package projects additionally build .NET Standard 2.0 and 2.1 assets. Passing those builds alone does not establish support for all compatible runtimes.

Automated publication is not configured. Before a release, verify package IDs and ownership and configure an appropriately protected publishing workflow and NuGet credentials.
