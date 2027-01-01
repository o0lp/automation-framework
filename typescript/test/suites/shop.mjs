// What the tests of every test runner in this folder use.
import { existsSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { Client } from "@o0lp/fetchly";

const transport = ({ method }) => ({ status: method === "POST" ? 500 : 200, body: '{"stock":1}' });
export const shop = new Client("https://shop.test/", { transport });

/** True the first time that a test asks, so that the test only fails once. */
export function isFirstTime(name) {
    const file = join(process.env.FIRST_TIMES, name);
    if (existsSync(file)) return false;
    writeFileSync(file, "");
    return true;
}

export const screenshot = "test/suites/shot.txt";

export const mode = process.env.GO_WRONG;

export async function goWrong(isInOwnProcess = true) {
    if (mode === "crash") process.kill(isInOwnProcess ? process.ppid : process.pid, "SIGKILL");
    if (mode === "hang") for (;;);
    if (mode === "exit") process.exit(0);
    if (mode === "unhandled") Promise.reject(new Error("nobody waits"));
    await new Promise((done) => setTimeout(done, 100));
}
