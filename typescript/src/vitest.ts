/** Everything of Softly.Automation in Vitest. Add "@o0lp/softly-automation/vitest" to `setupFiles`. */

// Vitest can't be used from CommonJS, so this file is an ES module. It has to share the rest of the package.
import "@o0lp/softly/vitest";
import { setUp } from "@o0lp/softly-automation/current-test";

setUp();
