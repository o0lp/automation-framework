# Contributing

Install the .NET 11 SDK and the .NET 8, 9, and 10 runtimes to run the full test suite. Follow `.editorconfig`, add focused tests for behavior changes, and update the documentation and changelog for user-facing changes.

Run the restore, format, build, test, and pack commands in the [README](README.md#development) before submitting changes. The tests fail if line coverage of `Softly.Automation.Execution` drops below 91%.

Changes must not break existing users of the packages. [AGENTS.md](AGENTS.md) lists the compatibility and design rules; they apply to people as well as to coding agents.

Planned work is in the [backlog](docs/BACKLOG.md). Add new work there before you build it.

Report security problems as described in [SECURITY.md](SECURITY.md). This project has a [code of conduct](CODE_OF_CONDUCT.md).
