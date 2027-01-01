// What the tests of every test runner in this folder use.
const { existsSync, writeFileSync } = require("node:fs");
const { join } = require("node:path");
const { Client } = require("@o0lp/fetchly");

const transport = ({ method }) => ({ status: method === "POST" ? 500 : 200, body: '{"stock":1}' });
const shop = new Client("https://shop.test/", { transport });

/** True the first time that a test asks, so that the test only fails once. */
function isFirstTime(name) {
    const file = join(process.env.FIRST_TIMES, name);
    if (existsSync(file)) return false;
    writeFileSync(file, "");
    return true;
}

const screenshot = "test/suites/shot.txt";

const mode = process.env.GO_WRONG;

async function goWrong(isInOwnProcess = true) {
    if (mode === "crash") process.kill(isInOwnProcess ? process.ppid : process.pid, "SIGKILL");
    if (mode === "hang") for (;;);
    if (mode === "exit") process.exit(0);
    if (mode === "unhandled") Promise.reject(new Error("nobody waits"));
    await new Promise((done) => setTimeout(done, 100));
}

module.exports = { goWrong, isFirstTime, mode, screenshot, shop };
