package com.o0lp.automation.examples.crash;

import org.junit.jupiter.api.MethodOrderer;
import org.junit.jupiter.api.Order;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.TestMethodOrder;

/** The second test ends the process, or never ends. */
@TestMethodOrder(MethodOrderer.OrderAnnotation.class)
public class HangsExample {
    @Test
    @Order(1)
    void passes() {}

    @Test
    @Order(2)
    void stops() throws Exception {
        System.out.println("before the end");
        Thread.sleep(60_000);
    }

    @Test
    @Order(3)
    void neverRuns() {}
}
