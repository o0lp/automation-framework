#!/bin/sh
# Uses the finished jar as another project would: with an older JUnit, and with TestNG.
set -eu
jar=$(realpath "$1")
pom=$(realpath "$(dirname "$0")/pom.xml")
version=$(basename "$jar" .jar | sed 's/^softly-automation-//')
mvn -q -B -ntp org.apache.maven.plugins:maven-install-plugin:3.1.4:install-file -Dfile="$jar" -DpomFile="$pom"
cd "$(mktemp -d)"
# Paths in a report start in the repository, which is not the one that a build is about.
unset GITHUB_ACTIONS
git init -q .
mkdir -p src/test/java/shop src/test/resources
echo "junit.jupiter.extensions.autodetection.enabled=true" > src/test/resources/junit-platform.properties
cat > pom.xml <<XML
<project xmlns="http://maven.apache.org/POM/4.0.0">
  <modelVersion>4.0.0</modelVersion>
  <groupId>shop</groupId>
  <artifactId>shop</artifactId>
  <version>1</version>
  <properties>
    <maven.compiler.release>17</maven.compiler.release>
    <project.build.sourceEncoding>UTF-8</project.build.sourceEncoding>
  </properties>
  <dependencyManagement>
    <dependencies>
      <dependency>
        <groupId>org.junit</groupId>
        <artifactId>junit-bom</artifactId>
        <version>5.10.0</version>
        <type>pom</type>
        <scope>import</scope>
      </dependency>
    </dependencies>
  </dependencyManagement>
  <dependencies>
    <dependency>
      <groupId>com.o0lp</groupId>
      <artifactId>softly-automation</artifactId>
      <version>$version</version>
      <scope>test</scope>
    </dependency>
    <dependency>
      <groupId>org.junit.jupiter</groupId>
      <artifactId>junit-jupiter</artifactId>
      <scope>test</scope>
    </dependency>
    <dependency>
      <groupId>org.junit.platform</groupId>
      <artifactId>junit-platform-launcher</artifactId>
      <scope>test</scope>
    </dependency>
    <dependency>
      <groupId>org.testng</groupId>
      <artifactId>testng</artifactId>
      <version>7.12.0</version>
      <scope>test</scope>
    </dependency>
    <dependency>
      <groupId>org.junit.support</groupId>
      <artifactId>testng-engine</artifactId>
      <version>1.1.0</version>
      <scope>test</scope>
    </dependency>
  </dependencies>
</project>
XML
write_test() {
    cat > "src/test/java/shop/$1.java" <<JAVA
package shop;

import static com.o0lp.softly.Softly.verify;

import com.o0lp.fetchly.Client;
import com.o0lp.fetchly.Reply;
import java.util.Map;
import $2;

public class $1 {
    @Test
    public void answers() {
        var client = new Client("https://shop.test", it -> it.transport(request -> Reply.of(500, "{\"a\": 1}")));
        var response = client.get("cart?token=hidden");
        verify(response.json(Map.class)).hasCount(1);
        verify(response.status(), "the cart opens").isEqualTo(200);
    }
}
JAVA
}
write_test CartTest org.junit.jupiter.api.Test
write_test OldCartTest org.testng.annotations.Test
cat > src/test/java/shop/Checks.java <<'JAVA'
package shop;

import com.o0lp.automation.TestReport;
import com.o0lp.automation.TestRunner;
import java.nio.file.Path;

public class Checks {
    public static void main(String[] args) throws Exception {
        var results = TestRunner.run(Path.of("target/results"), it -> it.packages("shop").retries(1));
        var report = new TestReport("Shop", results);
        report.write(Path.of("target/report"));
        System.exit(report.exitCode());
    }
}
JAVA
if mvn -B -ntp test-compile org.codehaus.mojo:exec-maven-plugin:3.6.3:java \
    -Dexec.mainClass=shop.Checks -Dexec.classpathScope=test > run.log 2>&1; then
    echo "The tests should fail."; exit 1
fi
for text in "0 passed, 2 failed" "# CartTest.answers: the cart opens (expected 200, but was 500)" \
    "# OldCartTest.answers: the cart opens (expected 200, but was 500)" "Ran 2 times." \
    "1. Send .GET https://shop.test/cart?token=.*. The answer is 500" "mvn test -Dtest=shop.CartTest#answers"; do
    grep -q "$text" target/report/summary.md || { cat run.log target/report/summary.md; echo "No '$text'."; exit 1; }
done
if grep -rq "token=hidden" target/report; then echo "A secret is in the report."; exit 1; fi
# The same without a line of code, in the usual command.
if mvn -B -ntp test > test.log 2>&1; then echo "The tests should fail."; exit 1; fi
grep -q "1. Send .GET https://shop.test/cart" test.log || { cat test.log; echo "Nothing was recorded."; exit 1; }
echo "The package works."
