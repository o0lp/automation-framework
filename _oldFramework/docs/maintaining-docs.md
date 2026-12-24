# Maintaining the docs

Documentation is version controlled with the code. Public API changes must update docs in the same pull request.

## What is generated and what is hand-written

| Path | Kind |
|---|---|
| `docs/api-reference-map.md`, `docs/reference/*.md` | **Generated** by `scripts/check-docs.ps1 -Update`. Do not edit by hand. |
| `README.md`, `docs/*.md` guides, `docs/templates/*` | Hand-written |

The generated pages cover every public type and public/protected member in the five NuGet packages (Api, Domain, Logins, Playwright, Selenium) plus `Framework.Settings`. Test projects are excluded. Members are extracted by a text scan, so signatures are approximate; the linked source file is authoritative.

## Docs check script

[`scripts/check-docs.ps1`](../scripts/check-docs.ps1) needs only PowerShell (Windows PowerShell 5.1 or `pwsh`), no extra modules.

```powershell
# After adding/changing/removing public types or members
powershell -NoProfile -File scripts\check-docs.ps1 -Update

# Verify (CI-friendly): exit code 0 = pass, 1 = fail with a list
powershell -NoProfile -File scripts\check-docs.ps1
```

The check fails when:

- a public type or member in a package is missing from the generated map/reference,
- the generated pages contain stale entries that no longer exist in source,
- a relative link in `README.md`, `docs/**/*.md`, or `.github/**/*.md` does not resolve to a file.

Heading anchors (`#section`) are not verified; check them when renaming headings.

## Pull request checklist

The Azure DevOps PR template has a required **Documentation updated** item. Tick it after updating README/docs/the API map, or mark **N/A - no public API change**.

## Enforcing the check with a branch policy (admin setup)

[`docs-check-pr.yml`](../docs-check-pr.yml) is a standalone pipeline that only runs `scripts/check-docs.ps1`. It has `trigger: none` and performs no build, test, pack, or publish steps. A project or repository admin wires it up:

1. Pipelines > New pipeline > Azure Repos Git > this repo > Existing Azure Pipelines YAML file > `/docs-check-pr.yml`. Save (rename it, for example "Upmc.Automation - Docs check").
2. Repos > Branches > `main` > **Branch policies** > **Build validation** > Add:
   - Build pipeline: the pipeline from step 1
   - Trigger: Automatic
   - Policy requirement: **Required**
   - Path filter (optional, semicolon separated): `/docs/*;/README.md;/Upmc.Automation.*/*;/scripts/check-docs.ps1`
   - Display name: Docs check
3. Optional: on the same page add **Automatically included reviewers** for documentation ownership, with path filters such as `/docs/*;/README.md` and, if a docs owner should review public API changes, `/Upmc.Automation.Api/*;/Upmc.Automation.Domain/*;/Upmc.Automation.Logins/*;/Upmc.Automation.Playwright/*;/Upmc.Automation.Selenium/*`.

With the policy in place, a PR that changes public types or members without running `scripts/check-docs.ps1 -Update`, or that breaks a relative link, fails validation.

## Writing guidelines

- Keep the README short and link into `docs/`.
- Use relative links to source files so they work in any clone.
- Never document an API you have not confirmed in source.
