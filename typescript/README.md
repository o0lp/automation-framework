# Softly.Automation for TypeScript

QA automation for Vitest, Jest, Playwright and `node:test`: [Softly](https://softly.o0lp.com) for soft assertions, [Fetchly](https://fetchly.o0lp.com) for API requests and [Waitr](https://waitr.o0lp.com) for waits, installed as one package. A failed test is a finished bug report, and a run of many suites is one report that you can trust.

```shell
npm install --save-dev @o0lp/softly-automation
```

It needs Node.js 22.21, 24.5 or later, and works from TypeScript and JavaScript, with `import` and `require`. For TypeScript, also install `@types/node`.

## Set it up

One line, for the test runner that you have:

| Test runner | Setup                                                                                         |
| ----------- | --------------------------------------------------------------------------------------------- |
| Vitest      | `setupFiles: ["@o0lp/softly-automation/vitest"]` in `test` of `vitest.config.ts`              |
| Jest        | `setupFilesAfterEnv: ["@o0lp/softly-automation/jest"]` in `jest.config.js`                    |
| Playwright  | `import { test, expect, verify } from "@o0lp/softly-automation/playwright"` in each test file |
| `node:test` | `node --import @o0lp/softly-automation/node --test`                                           |

It has everything of the setup of Softly, so you don't need that one.

## A test

```ts
import { Client } from "@o0lp/fetchly";
import { verify } from "@o0lp/softly";
import { waitUntil } from "@o0lp/waitr";
import { test } from "vitest";

const practice = new Client("https://testersplayground.com/api");
const isUp = async () => (await practice.get("todos")).status === 200;

test("adds a task", async () => {
    await waitUntil(isUp, { timeout: 30_000, description: "the practice site to answer" });

    const response = await practice.post("todos", { json: { title: "Buy paint" } });

    verify(response.status, "the task is added").isEqualTo(201);
    verify(response.json().title, "the title").isEqualTo("Buy paint");
});
```

It runs as it is, against our [practice site](https://testersplayground.com), which is made for trying out tests. Send an empty title, and every failed check is reported, not only the first. The report also has what the test did, without a line of code for it. This one is shortened:

```markdown
# todos > adds a task: the task is added (expected 201, but was 422) and 1 more

## Steps to reproduce

1. Send `GET https://testersplayground.com/api/todos`. The answer is 200 OK.
2. Wait for the practice site to answer. This succeeds.
3. Send `POST https://testersplayground.com/api/todos`. The answer is 422 Unprocessable Entity.
4. To do all of this automatically, run the test: `npx vitest run tests/todos.test.ts -t "adds a task"`

## Last request and its response

...

## Command that repeats the last request

...
```

Passwords, tokens and cookies are masked by their names. A secret under another name isn't, so use test accounts. To keep requests and waits out of the output, put this in a setup file of your own:

```ts
import { recording } from "@o0lp/softly-automation";

recording.enabled = false;
```

When tests of one file run at the same time, such as with `test.concurrent`, put each in `softScope` of Softly. Otherwise nobody can tell whose requests they are.

## One command for everything

This is a whole `checks.mjs`. It runs a suite, runs a program with a self-test, checks its numbers, and ends with 0 or 1:

```js
import { checkBudgets, runProgram, runTests, TestReport, writeReport } from "@o0lp/softly-automation";

const results = await runTests("vitest", "test-results", { retries: 1, timeout: 20 * 60_000 });

const game = await runProgram(["builds/game", "--self-test", "numbers.json"], {
    timeout: 10 * 60_000,
    resultFile: "numbers.json",
});
results.push(game.toTestResult("Game", "Self-test"));
if (game.succeeded) {
    const budgets = [
        { name: "Frame time", limit: 16.6, unit: "ms" },
        { name: "Frames per second", limit: 60, isMinimum: true },
    ];
    results.push(...checkBudgets("Speed", budgets, game.readResultFile()));
}

const report = new TestReport("Game checks", results);
writeReport(report, "test-results/report");
process.exitCode = report.exitCode;
```

The first argument is `"vitest"`, `"jest"`, `"playwright"` or `"node:test"`. Call `runTests` more than once to have several of them in one report. `files` picks test files, and `args` are more options for the test runner, such as `["--project=firefox"]`.

`writeReport` makes `summary.md`, `junit.xml` and a folder with attachments. On GitHub Actions, add the summary to the page of the job, and each failure has a copy button:

```yaml
- run: node checks.mjs
- run: cat test-results/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
```

A run never looks better than it was:

- **A crash is a failure.** When the test process crashes or reaches its time limit, a retry can't clear it. The tests that were found and have no result are failures too. Jest and `node:test` only tell which tests a file has when it ends, so with those a crash is one failure for the whole run.
- **A test that passes on a retry is flaky.** The report lists it with its first failure. `new TestReport(title, results, { failOnFlaky: true })` makes it fail.
- **What goes wrong outside of a test is a failure,** such as a file that can't be loaded.
- **A budget without a measurement fails,** and a report in which no test ran fails too.
- **An empty `node:test` file is skipped.** A run of only empty files fails, while tests in other files still determine the result.
- **An old result file is never read.** `runProgram` deletes it before the program starts.

On Windows, `runProgram` can't start a `.cmd` file such as `npx`. Start the program itself, for example `["node", "app.js"]`.

## Files and evidence

```ts
import { attach, evidence } from "@o0lp/softly-automation";

test("the cart opens", async ({ page }) => {
    await page.goto("/cart");
    await page.screenshot({ path: "cart.png" });
    attach("cart.png"); // In the report, next to the result of this test.
    evidence.add("Pages", "/cart");
});
```

`evidence` finds what has no test. Compare what the passing tests did with everything that should be tested:

```js
import { CoverageEvidence, coverageToResults, EVIDENCE_DIRECTORY, runTests } from "@o0lp/softly-automation";

CoverageEvidence.clear("test-results/evidence");
const env = { [EVIDENCE_DIRECTORY]: "test-results/evidence" };
const results = await runTests("playwright", "test-results", { env });
const done = CoverageEvidence.readPassed("test-results/evidence", results);
results.push(...coverageToResults(done.check("Pages", ["/", "/cart", "/checkout"])));
```

## Working on it

```shell
cd typescript
npm ci
npm run check && npm test
```

[`spec/`](https://github.com/o0lp/automation-framework/tree/main/spec) has the cases that Softly.Automation must pass in every language. Read it before you change a report or what counts as a failure.
