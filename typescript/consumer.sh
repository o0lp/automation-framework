#!/bin/sh
# Installs the packed package in a new project, and uses it from TypeScript, and from JavaScript with import and require.
# The other arguments are packages that aren't on npm yet.
set -eu
packages=$(realpath "$@")
folder=$(mktemp -d)
cd "$folder"
npm init -y > /dev/null
npm install --no-audit --no-fund $packages typescript@7 @types/node@26 vitest@5 > /dev/null
mkdir tests
cat > vitest.config.mts <<'TS'
import { defineConfig } from "vitest/config";
export default defineConfig({ test: { setupFiles: ["@o0lp/softly-automation/vitest"] } });
TS
cat > tests/shop.test.ts <<'TS'
import { Client } from "@o0lp/fetchly";
import { verify } from "@o0lp/softly";
import { attach } from "@o0lp/softly-automation";
import { test } from "vitest";
const shop = new Client("https://shop.test/", { transport: () => ({ status: 200 }) });
test("fails", async () => {
  attach("package.json");
  verify((await shop.get("stock")).status).isEqualTo(201);
});
TS
cat > use.mts <<'TS'
import { runTests, type TestCaseResult, TestReport, toMarkdown } from "@o0lp/softly-automation";
async function main(): Promise<void> {
  const results: TestCaseResult[] = await runTests("vitest", "test-results", { retries: 1 });
  const text: string = toMarkdown(new TestReport("Shop", results));
  const wanted = ["Ran 2 times", "Send `GET https://shop.test/stock`. The answer is 200 OK.", "(expected 201, but was 200)", "[package.json]"];
  for (const part of wanted) if (!text.includes(part)) throw new Error(`'${part}' is not in this report:\n${text}`);
}
void main();
TS
npx tsc --strict --module nodenext --target es2024 --lib es2024,dom --types node use.mts
cp use.mts use.cts
npx tsc --strict --module nodenext --target es2024 --lib es2024,dom --types node use.cts
node use.mjs
node use.cjs
echo "The package works."
