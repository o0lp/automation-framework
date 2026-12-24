# QA.Automation documentation

This repository starts with the same solution, centrally managed package versions, multi-targeted projects, and CI layout as Softly.

- [Getting started](getting-started.md): test-framework base classes and dependency usage.
- [Development and releases](development.md): project layout, validation, and publication.

The adapters inherit Softly's lifecycle rather than implementing a second assertion scope. Fetchly and Waitr are consumed through their own APIs; this scaffold does not introduce wrapper APIs or browser automation.
