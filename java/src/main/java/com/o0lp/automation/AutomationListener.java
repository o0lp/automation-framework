package com.o0lp.automation;

import org.junit.platform.launcher.TestExecutionListener;

/** Records requests, waits and evidence in every test. JUnit finds and makes it by itself. */
public final class AutomationListener implements TestExecutionListener {
    /** Made by JUnit. */
    public AutomationListener() {
        CurrentTest.setUp();
    }
}
