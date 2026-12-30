import { test } from "@o0lp/softly-automation/playwright";
import { goWrong, mode } from "./shop.mjs";

if (mode === "load") throw new Error("not loaded");

test("before", () => {});

test("goes wrong", () => goWrong());

test("after", () => {});
