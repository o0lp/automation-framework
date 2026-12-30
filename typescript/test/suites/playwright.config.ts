import { defineConfig } from "@playwright/test";

export default defineConfig({
    testMatch: "*.playwright.ts",
    outputDir: "../../test-results/playwright",
    projects: [{ name: "one" }, { name: "two" }],
});
