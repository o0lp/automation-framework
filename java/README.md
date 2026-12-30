# Softly.Automation for Java

QA automation for JUnit and TestNG: [Softly](https://softly.o0lp.com) for soft assertions, [Fetchly](https://fetchly.o0lp.com) for API requests and [Waitr](https://waitr.o0lp.com) for waits, installed as one package. A failed test is a finished bug report, and a run of many suites is one report that you can trust.

> **Not released yet.** The package will be `com.o0lp:softly-automation` on Maven Central. Until then, build it from a copy of this repository: run `./unreleased.sh && mvn install -DskipTests` in `java`, and add version `0.1.0` to your project.

## Set it up

It needs Java 17 or later:

```xml
<dependency>
  <groupId>com.o0lp</groupId>
  <artifactId>softly-automation</artifactId>
  <version>0.1.0</version>
  <scope>test</scope>
</dependency>
```

| Test framework | Setup |
|---|---|
| JUnit 5 or 6 | `junit.jupiter.extensions.autodetection.enabled=true` in `src/test/resources/junit-platform.properties` |
| TestNG 7.5 or later | Nothing |

This is also the setup of Softly, so you don't need another one. The package brings Gson, so that Fetchly can read and write JSON. When your project has Jackson, Fetchly takes that.

## A test

```java
import static com.o0lp.softly.Softly.verify;

import com.o0lp.fetchly.Client;
import com.o0lp.waitr.Waiter;
import java.time.Duration;
import java.util.Map;
import org.junit.jupiter.api.Test;

class TodoTest {
    final Client practice = new Client("https://practice-automation.o0lp.com/api");

    @Test
    void addsATask() {
        Waiter.upTo(Duration.ofSeconds(30))
                .describedAs("the practice site to answer")
                .until(() -> practice.get("todos").status() == 200);

        var response = practice.post("todos", it -> it.json(Map.of("title", "Buy paint")));

        verify(response.status(), "the task is added").isEqualTo(201);
        verify(response.json(Map.class).get("title"), "the title").isEqualTo("Buy paint");
    }
}
```

It runs as it is, against our [practice site](https://practice-automation.o0lp.com), which is made for trying out tests. Send an empty title, and every failed check is reported, not only the first. The report also has what the test did, without a line of code for it. This one is shortened:

```markdown
# TodoTest.addsATask: the task is added (expected 201, but was 422) and 1 more

## Steps to reproduce

1. Send `GET https://practice-automation.o0lp.com/api/todos`. The answer is 200 OK.
2. Wait for the practice site to answer. This succeeds.
3. Send `POST https://practice-automation.o0lp.com/api/todos`. The answer is 422 Unprocessable Entity.
4. To do all of this automatically, run the test: `mvn test -Dtest=shop.TodoTest#addsATask`

## Last request and its response

...

## Command that repeats the last request

...
```

Passwords, tokens and cookies are masked by their names. A secret under another name isn't, so use test accounts. To keep requests and waits out of the output, call `Recording.setEnabled(false)` once, before the tests.

## One command for everything

This is a whole program, next to the tests in `src/test/java`. It runs the tests, runs a program with a self-test, checks its numbers, and ends with 0 or 1:

```java
import com.o0lp.automation.*;

public class Checks {
    public static void main(String[] args) throws Exception {
        var results = new ArrayList<>(TestRunner.run(Path.of("target/results"), it -> it.retries(1)));

        var game = Program.run(
                List.of("builds/game", "--self-test", "numbers.json"),
                it -> it.timeout(Duration.ofMinutes(10)).resultFile(Path.of("numbers.json")));
        results.add(game.toTestResult("Game", "Self-test"));
        if (game.succeeded()) {
            var budgets = List.of(Budget.atMost("Frame time", 16.6, "ms"), Budget.atLeast("Frames per second", 60, ""));
            results.addAll(Budget.check("Speed", budgets, game.readResultFile()));
        }

        var report = new TestReport("Game checks", results);
        report.write(Path.of("target/report"));
        System.exit(report.exitCode());
    }
}
```

`TestRunner` needs `org.junit.platform:junit-platform-launcher` in the tests, in the version of your JUnit. For TestNG, also add `org.junit.support:testng-engine`. Then run it with Maven:

```shell
mvn test-compile exec:java -Dexec.mainClass=shop.Checks -Dexec.classpathScope=test
```

Or with Gradle, as `./gradlew checks`:

```groovy
tasks.register('checks', JavaExec) {
    classpath = sourceSets.test.runtimeClasspath
    mainClass = 'shop.Checks'
}
```

`TestRunner` starts the tests in a Java process of their own. `packages("shop.cart")`, `classes(CartTest.class)` and `tags("smoke")` pick tests, and `javaArguments("-Xmx2g")` and `parameter(...)` set up Java and JUnit. It doesn't read the settings of Surefire or of the `test` task.

`TestReport.write` makes `summary.md`, `junit.xml` and a folder with attachments. On GitHub Actions, add the summary to the page of the job, and each failure has a copy button:

```yaml
- run: cat target/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
```

A run never looks better than it was:

- **A crash is a failure.** When the test process crashes, reaches its time limit or is ended by `System.exit`, a retry can't clear it. The tests that were found and have no result are failures too.
- **A test that passes on a retry is flaky.** The report lists it with its first failure. `new TestReport(title, results, true)` makes it fail.
- **What goes wrong outside of a test is a failure,** such as a `@BeforeAll` that throws.
- **A budget without a measurement fails,** and a report in which no test ran fails too.
- **An old result file is never read.** `Program.run` deletes it before the program starts.

## Files and evidence

```java
import static com.o0lp.automation.CurrentTest.attach;
import static com.o0lp.automation.CurrentTest.evidence;

@Test
void theCartOpens() {
    page.navigate("/cart");
    page.screenshot(new Page.ScreenshotOptions().setPath(Path.of("target/cart.png")));
    attach(Path.of("target/cart.png")); // In the report, next to the result of this test.
    evidence("Pages", "/cart");
}
```

The evidence finds what has no test. Compare what the passing tests did with everything that should be tested:

```java
var folder = Path.of("target/evidence").toAbsolutePath();
CoverageEvidence.clear(folder);
var results = new ArrayList<>(TestRunner.run(
        Path.of("target/results"), it -> it.variable(CoverageEvidence.DIRECTORY, folder.toString())));
var done = CoverageEvidence.readPassed(folder, results);
results.addAll(CoverageItem.toResults(done.check("Pages", List.of("/", "/cart", "/checkout"))));
```

## Working on it

```shell
cd java
./unreleased.sh
mvn spotless:apply verify
```

[`spec/`](https://github.com/o0lp/automation-framework/tree/main/spec) has the cases that Softly.Automation must pass in every language. Read it before you change a report or what counts as a failure.
