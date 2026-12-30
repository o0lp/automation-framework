import { defineConfig } from "vitest/config";

export default defineConfig({
    test: {
        pool: "forks",
        // As when the package is installed. Here it is outside of node_modules.
        server: { deps: { external: [/typescript\/dist\/.*\.js$/] } },
        include: ["test/suites/*.vitest.ts"],
        setupFiles: ["@o0lp/softly-automation/vitest"],
    },
});
