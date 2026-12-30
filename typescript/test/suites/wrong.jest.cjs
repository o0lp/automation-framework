const { verify } = require("@o0lp/softly");
const { goWrong, mode } = require("./shop.cjs");

if (mode === "load") throw new Error("not loaded");

test("before", () => {});

test("goes wrong", () => goWrong(false));

test("after", () => {});

if (mode === "twins") for (const number of [1, 2]) test("twin", () => void verify(number).isEqualTo(1));
