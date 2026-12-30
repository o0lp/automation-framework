/** Notes the results of Vitest for `runTests`. */

import type { Reporter, TestCase, TestModule } from "vitest/node";
import type { Found, TestError } from "../task.ts";
import { relativePath, write } from "./write.ts";

function find({ name, parent, module }: TestCase): Found {
    const groups: string[] = [];
    for (let group = parent; group.type === "suite"; group = group.parent) groups.unshift(group.name);
    const file = relativePath(module.moduleId);
    const suite = [file, ...groups].join(" > ");
    return { suite, name, id: `${suite} > ${name}`, place: { file, names: [...groups, name] } };
}

/** Errors of a file or a group that belong to no test, such as a hook that failed. */
function writeErrors(suite: string, errors: readonly TestError[]): void {
    for (const { message, stack } of errors)
        write({ suite, name: "Outside of the tests", outcome: "failed", errors: [{ message, stack }] });
}

export default class implements Reporter {
    onTestModuleCollected(module: TestModule): void {
        write({ listed: Array.from(module.children.allTests(), find) });
    }

    onTestCaseResult(test: TestCase): void {
        const { state, errors = [], ...result } = test.result();
        const { duration, flaky, retryCount = 0 } = test.diagnostic() ?? {};
        write({
            ...find(test),
            outcome: state === "pending" ? "failed" : flaky ? "flaky" : state,
            duration,
            attempts: retryCount + 1,
            errors: errors.map(({ message, stack }) => ({ message, stack })),
            reason: "note" in result ? result.note : undefined,
        });
    }

    onTestModuleEnd(module: TestModule): void {
        const file = relativePath(module.moduleId);
        writeErrors(file, module.errors());
        for (const group of module.children.allSuites())
            writeErrors(`${file} > ${group.name}`, group.errors());
    }

    onTestRunEnd(_: unknown, errors: readonly TestError[]): void {
        writeErrors("vitest", errors);
    }
}
