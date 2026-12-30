package com.o0lp.automation;

import org.testng.ITestNGListener;

/** Records requests, waits and evidence in every test. TestNG finds and makes it by itself. */
public final class AutomationTestNgListener implements ITestNGListener {
    /** Made by TestNG. */
    public AutomationTestNgListener() {
        CurrentTest.setUp();
    }
}
