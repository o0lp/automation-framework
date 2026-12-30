/** Everything of Softly.Automation in Playwright: import `test`, `expect` and `verify` from here. */

import { basename } from "node:path";
import { currentLog, test as base } from "@o0lp/softly/playwright";
import { attachmentsOf, setUp } from "./current-test.ts";

export * from "@o0lp/softly/playwright";
export { attach, evidence } from "./current-test.ts";

setUp({ writesNotes: false });

/** The `test` of Softly, which also shows the files of `attach` in the report of Playwright. */
export const test = base.extend<{ softlyAutomation: void }>({
    softlyAutomation: [
        async ({ softly: _ }, use, info) => {
            await use();
            for (const path of attachmentsOf(currentLog())) await info.attach(basename(path), { path });
        },
        { auto: true, title: "Softly.Automation" },
    ],
});
