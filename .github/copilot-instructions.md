# Copilot repository instructions

Follow [AGENTS.md](../AGENTS.md) in the repository root. It covers the project layout, compatibility and design rules, and the checks to run. In short:

- Never break a consumer: do not remove, rename, or change a public API, package ID, or target framework.
- Do not wrap Softly, Fetchly, Waitr, Selenium, Playwright, or Appium, and keep `Softly.Automation.Execution` free of dependencies.
- Add tests for each change, keep the coverage threshold, and build with no warnings.

## Documentation audit for pull requests

Before creating or finalizing every pull request:

- Audit the repository's documentation, including the README and any docs directory, against the current implementation and the changes in the PR.
- Update documentation affected by the PR, and correct other stale or inaccurate documentation when appropriate. Report unrelated issues that are outside the PR's scope.
- In the PR description, summarize the documentation audit and updates. If no updates are needed, explain why; disclose anything that could not be verified.
