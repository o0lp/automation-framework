---
description: Write a new test using the Upmc.Automation framework
---
Write an MSTest test class for the scenario I describe. Inherit the project's base test class (derived from `PlaywrightBase`, `SeleniumBase`, or `ApiBase`); do not add `[ClassInitialize]` or call `SetRunsettings`, because settings are applied in the assembly-level setup class. Put login in the base class `TestInitialize` (or use `EnsureAuthenticatedAsync`) and assert with `Verify(...)` including messages. Follow `docs/templates/test-templates.md`, and only use APIs listed in `docs/api-reference-map.md`.
