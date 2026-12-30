package com.o0lp.automation.examples;

import static com.o0lp.automation.CurrentTest.attach;
import static com.o0lp.automation.CurrentTest.evidence;
import static com.o0lp.softly.Softly.verify;
import static org.junit.jupiter.api.Assertions.assertEquals;

import com.o0lp.fetchly.Client;
import com.o0lp.fetchly.Reply;
import com.o0lp.softly.junit.SoftlyExtension;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;
import org.junit.jupiter.api.Assumptions;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Disabled;
import org.junit.jupiter.api.DynamicTest;
import org.junit.jupiter.api.Nested;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.TestFactory;
import org.junit.jupiter.api.extension.ExtendWith;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.ValueSource;

/** Tests that fail on purpose. TestRunnerTest runs them. */
@ExtendWith(SoftlyExtension.class)
public class CartExample {
    /** Whether this is the first time in this results folder. */
    private static boolean isFirst(String name) throws IOException {
        var file = Path.of(System.getenv("STATE"), name);
        if (Files.exists(file)) return false;
        Files.createFile(file);
        return true;
    }

    @Test
    @Tag("smoke")
    void passes() {
        verify(1).isEqualTo(1);
        evidence("Pages", "/cart");
    }

    @Test
    void fails() throws IOException {
        var client = new Client("https://shop.test", it -> it.transport(request -> Reply.of(500, "no stock")));
        client.get("cart");
        attach(Files.writeString(Path.of(System.getenv("STATE"), "shot 1.txt"), "a picture"));
        evidence("Pages", "/broken");
        verify(100, "total").isEqualTo(108);
    }

    @Test
    void recovers() throws IOException {
        evidence("Pages", "/slow");
        verify(isFirst("recovers"), "slow").isFalse();
    }

    @Test
    void stops() {
        throw new IllegalStateException("no cart", new IOException("gone"));
    }

    @Test
    void asserts() {
        assertEquals(1, 2);
    }

    @ParameterizedTest
    @ValueSource(ints = {1, 2})
    void adds(int count) throws IOException {
        verify(count == 2 && isFirst("adds"), "count").isFalse();
    }

    @TestFactory
    List<DynamicTest> lines() {
        return List.of(
                DynamicTest.dynamicTest("one", () -> evidence("Pages", "/lines")),
                DynamicTest.dynamicTest("two", () -> assertEquals(1, 2)));
    }

    @Test
    @Disabled("not yet")
    void later() {}

    @Test
    void skips() {
        Assumptions.assumeTrue(false, "no shop here");
    }

    @Nested
    class Empty {
        @Test
        void isEmpty() {
            verify(List.of()).isEmpty();
        }
    }

    @Nested
    @Disabled("no coupons")
    class Coupons {
        @Test
        void isValid() {}
    }

    /** Its setup fails. */
    public static class Broken {
        @BeforeAll
        static void open() {
            throw new IllegalStateException("no shop");
        }

        @Test
        void neverRuns() {}
    }
}
