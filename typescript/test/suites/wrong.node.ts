import { test } from "node:test";
import { verify } from "@o0lp/softly";
import { goWrong, mode } from "./shop.mjs";

if (mode === "load") throw new Error("not loaded");

test("before", () => {});

test("goes wrong", () => goWrong());

test("after", () => {});

if (mode === "twins") for (const number of [1, 2]) test("twin", () => void verify(number).isEqualTo(1));
