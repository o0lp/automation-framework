package com.o0lp.automation.examples.crash;

import org.junit.jupiter.api.MethodOrderer;
import org.junit.jupiter.api.Order;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.TestMethodOrder;

/** The second test ends the process, or never ends. */
@TestMethodOrder(MethodOrderer.OrderAnnotation.class)
public class HaltsExample {
    @Test
    @Order(1)
    void passes() {}

    @Test
    @Order(2)
    void stops() throws Exception {
        System.out.println("before the end");
        Runtime.getRuntime().halt(134);
    }

    @Test
    @Order(3)
    void neverRuns() {}
}
