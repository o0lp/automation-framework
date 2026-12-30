const { attach, evidence } = require("@o0lp/softly-automation");
const { verify } = require("@o0lp/softly");
const { isFirstTime, screenshot, shop } = require("./shop.cjs");

describe("cart (new)", () => {
    test("passes", async () => {
        evidence.add("Pages", "/cart");
        verify((await shop.get("stock")).status).isEqualTo(200);
    });

    test("fails $1", async () => {
        attach(screenshot);
        evidence.add("Pages", "/failed");
        const order = await shop.post("orders", { json: { item: "pen", password: "hidden" } });
        verify(order.status, "the order is accepted").isEqualTo(201);
        verify(order.json().stock).isEqualTo(2);
    });

    test("throws", () => {
        throw new Error("no stock");
    });

    test("works the second time", () => {
        evidence.add("Pages", "/flaky");
        verify(isFirstTime("jest")).isFalse();
    });

    test.skip("later", () => {});
});
