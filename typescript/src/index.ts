/** Softly.Automation for TypeScript: run and report test suites, on top of Softly, Fetchly and Waitr. */

export { type Budget, checkBudgets } from "./budget.ts";
export {
    CoverageEvidence,
    type CoverageItem,
    coverageToMarkdown,
    coverageToResults,
    EVIDENCE_DIRECTORY,
} from "./coverage.ts";
export { attach, evidence } from "./current-test.ts";
export { type ProgramDetails, type ProgramOptions, ProgramResult, runProgram } from "./program.ts";
export { recording, recordTests } from "./recorder.ts";
export {
    type ReportOptions,
    type TestCaseResult,
    type TestOutcome,
    TestReport,
    toJUnit,
    toMarkdown,
    writeReport,
} from "./report.ts";
export { runTests, type RunOptions, type TestRunner } from "./runner.ts";
