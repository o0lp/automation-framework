package com.o0lp.automation.examples;

import static com.o0lp.automation.CurrentTest.evidence;
import static com.o0lp.softly.Softly.verify;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import org.testng.annotations.AfterMethod;
import org.testng.annotations.DataProvider;
import org.testng.annotations.Test;

/** Tests of TestNG that fail on purpose. TestRunnerTest runs them. */
public class TestNgExample {
    @Test
    public void passes() {
        evidence("Pages", "/ng");
    }

    @Test
    public void fails() {
        verify(100, "total").isEqualTo(108);
    }

    @DataProvider
    public Object[][] prices() {
        return new Object[][] {{1.5}, {2.0}};
    }

    @Test(dataProvider = "prices")
    public void adds(double price) throws IOException {
        var file = Path.of(System.getenv("STATE"), "price");
        var isFirst = price == 1.5 && !Files.exists(file);
        if (isFirst) Files.createFile(file);
        verify(isFirst, "price").isFalse();
    }

    @AfterMethod
    public void close() {
        verify(1, "closed").isEqualTo(1);
    }
}
