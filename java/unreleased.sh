#!/bin/sh
# Installs Softly, Fetchly and Waitr from their branches, for Maven on this computer.
# Until those are on Maven Central. Then remove this file, and its step in the workflow.
set -eu
folder=$(mktemp -d)
for name in softly fetchly waitr; do
  git clone --quiet --depth 1 --branch claude/project-thread-33gc0l "https://github.com/o0lp/$name" "$folder/$name"
  mvn -B -ntp -q -f "$folder/$name/java/pom.xml" -Dmaven.test.skip=true -Dmaven.javadoc.skip=true install
done
