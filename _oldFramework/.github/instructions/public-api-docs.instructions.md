---
applyTo: "Upmc.Automation.*/**/*.cs"
---
# Public API changes

When you add, rename, remove, or change the signature of a public or protected type/member in any package project:

1. Run `powershell -NoProfile -File scripts\check-docs.ps1 -Update` to regenerate `docs/api-reference-map.md` and `docs/reference/*.md` (never hand-edit these).
2. Update the relevant guide (`docs/assertions.md`, `docs/framework-adapters.md`, `docs/getting-started.md`) and README if behavior changed.
3. Run `powershell -NoProfile -File scripts\check-docs.ps1` and fix failures.
4. Tick "Documentation updated" in the PR template.
