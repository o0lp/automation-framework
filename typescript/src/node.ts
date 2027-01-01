/** Everything of Softly.Automation in node:test. Run `node --import @o0lp/softly-automation/node --test`. */

import "@o0lp/softly/node";
import { beforeEach } from "node:test";
import { setUp } from "./current-test.ts";

setUp();

// A test that ends the process with process.exit(0) would pass its whole file, and the tests after it would never run.
const running = new Set<unknown>();
beforeEach((test) => {
    running.add(test);
    // Without the types of node:test, which say that this is the context of a suite too.
    (test as { after(hook: () => void): void }).after(() => void running.delete(test));
});
process.on("exit", (code) => {
    if (code !== 0 || !running.size) return;
    process.stderr.write("The process was ended while a test was running, so tests may not have run.\n");
    process.exitCode = 1;
});
