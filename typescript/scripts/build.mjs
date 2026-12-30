// The package is CommonJS, which every test runner can load, Jest included. Only what Vitest loads isn't.
import { execSync } from "node:child_process";
import { mkdirSync, readFileSync, rmSync, writeFileSync } from "node:fs";

const compile = (project) => execSync(`npx tsc -p ${project}`, { stdio: "inherit" });

rmSync("dist", { recursive: true, force: true });
compile("tsconfig.build.json");
writeFileSync("dist/package.json", '{ "type": "commonjs" }\n');

mkdirSync("dist/esm");
writeFileSync("dist/esm/package.json", '{ "type": "module" }\n');
compile("tsconfig.esm.json");
// It has to use the file above, because two copies wouldn't see each other's tests.
const setup = readFileSync("dist/esm/vitest.js", "utf8");
writeFileSync(
    "dist/esm/vitest.js",
    setup.replace('"@o0lp/softly-automation/current-test"', '"../current-test.js"'),
);
