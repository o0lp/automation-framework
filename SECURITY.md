# Security policy

Security fixes are released for the latest published minor version.

Report vulnerabilities privately through GitHub's [private vulnerability reporting](https://github.com/o0lp/automation-framework/security/advisories/new) rather than in a public issue. For a problem in Softly, Fetchly, or Waitr, report it in that project's repository.

`Softly.Automation.Execution` starts the programs and test assemblies you name, with the permissions of the current user. Do not pass it paths or arguments from an untrusted source.
