#!/usr/bin/env bash
# Creates a project from the packed template for each test runner and browser choice, and one with the mobile sample, and runs its tests.
# Needs Chrome, and a runtime for the framework in TEMPLATE_FRAMEWORK. Set PLAYWRIGHT_INSTALL=false to only build the
# Playwright projects, on a computer that cannot download Playwright's browsers.
set -uo pipefail

artifacts=$(cd "${1:?Usage: template-check.sh <folder> <version>}" && pwd)
version=${2:?Usage: template-check.sh <folder> <version>}
framework=${TEMPLATE_FRAMEWORK:-net8.0}
repository=$(cd "$(dirname "$0")/.." && pwd)
root=$(mktemp -d)
trap 'rm -rf "$root"' EXIT
export DOTNET_CLI_HOME="$root/home" # Keeps the template out of the computer's own list.
export NUGET_PACKAGES="$root/packages"

sed "s#../../artifacts#$artifacts#; /globalPackagesFolder/d" "$repository/eng/package-check/nuget.config" > "$root/nuget.config"
cd "$root" || exit 1
dotnet new install "$artifacts/Softly.Automation.Templates.$version.nupkg" || exit 1

fail() { echo "::error::$1"; touch "$root/failed"; }

create() {
  local name=$1 runner=$2 browser=$3
  shift 3
  dotnet new softly-tests -n "$name" --runner "$runner" --browser "$browser" --framework "$framework" --no-restore "$@" > /dev/null \
    || { fail "$name was not created."; return 1; }
  if grep -rnE '^#(if|elif|else|endif)|<!--#|Company\.Tests|SOFTLY_AUTOMATION_VERSION' "$name"; then
    fail "$name still holds template markers."
  fi
}

check() {
  local name=$1 browser=$2 expected=1 output
  dotnet build "$name" -warnaserror -v quiet || { fail "$name does not build."; return; }
  if [ "$browser" = playwright ] && [ "$install" = false ]; then
    echo "$name builds. Its tests did not run."
    return
  fi
  if [ "$browser" = playwright ]; then
    # The lock keeps two projects from installing the same browser at once.
    flock "$root/lock" pwsh "$name/bin/Debug/$framework/playwright.ps1" install --with-deps chromium || { fail "Playwright's browser was not installed."; return; }
  fi
  [ "$browser" = none ] || expected=2
  # The mobile test needs a device. eng/mobile-check.sh runs it.
  output=$(dotnet test "$name" --no-build --filter 'FullyQualifiedName!~SettingsAppTests' 2>&1)
  if grep -qE "Passed! .*Passed: +$expected," <<< "$output"; then
    echo "$name builds and passes $expected test(s)."
  else
    echo "$output"
    fail "$name did not pass $expected test(s)."
  fi
}

# Dependabot updates Directory.Packages.props, so the template must not fall behind it.
while read -r package; do
  grep -qF "$package" "$repository/Directory.Packages.props" || fail "The template has another version than Directory.Packages.props: $package"
done < <(grep -oE 'Include="[^"]+" Version="[0-9][^"]*"' "$repository/src/Softly.Automation.Templates/content/tests/Company.Tests.csproj")

install=${PLAYWRIGHT_INSTALL:-true}
for runner in nunit mstest xunit; do
  for browser in none selenium playwright; do
    create "Shop.$runner.$browser" "$runner" "$browser"
  done
  create "Shop.$runner.mobile" "$runner" none --mobile
done
for runner in nunit mstest xunit; do
  for browser in none selenium playwright; do
    if [ -d "Shop.$runner.$browser" ]; then
      check "Shop.$runner.$browser" "$browser"
    fi
  done &
  if [ -d "Shop.$runner.mobile" ]; then
    check "Shop.$runner.mobile" none &
  fi
done
wait
[ ! -e "$root/failed" ]
