import { defineConfig } from "@playwright/test";

export default defineConfig({
    testMatch: "*.playwright.ts",
    // Playwright empties this folder at the start, so runs at the same time each need their own.
    outputDir: process.env.OUTPUT ?? "../../test-results/playwright",
    projects: [{ name: "one" }, { name: "two" }],
});
