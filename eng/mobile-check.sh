#!/usr/bin/env bash
# Creates a project from the packed template, and runs its mobile tests on a running emulator or simulator.
# Needs Node.js, and for Android the Android SDK and Java, or for iOS a Mac with Xcode.
# Set MOBILE_DEVICE to the ID of the device, if there is more than one.
set -euo pipefail

usage='Usage: mobile-check.sh <folder> <version> android|ios'
artifacts=$(cd "${1:?$usage}" && pwd)
version=${2:?$usage}
export MOBILE_PLATFORM=${3:?$usage}
framework=${TEMPLATE_FRAMEWORK:-net10.0}
repository=$(cd "$(dirname "$0")/.." && pwd)
results=$repository/TestResults/mobile-$MOBILE_PLATFORM
root=$(mktemp -d)
mkdir -p "$results"
export DOTNET_CLI_HOME="$root/home" # Keeps the template out of the computer's own list.
export NUGET_PACKAGES="$root/packages"
export APPIUM_HOME="$root/appium"
appium=
trap '[ -z "$appium" ] || kill "$appium" 2> /dev/null || true; rm -rf "$root"' EXIT

sed "s#../../artifacts#$artifacts#; /globalPackagesFolder/d" "$repository/eng/package-check/nuget.config" > "$root/nuget.config"
cd "$root"
dotnet new install "$artifacts/Softly.Automation.Templates.$version.nupkg"
dotnet new softly-tests -n Shop.Mobile --runner nunit --mobile --framework "$framework"
cp "$repository/eng/mobile-check/MobileBrowserTests.cs" Shop.Mobile/
dotnet build Shop.Mobile -warnaserror

# Keep these versions the same as in docs/mobile-testing.md.
npm install --prefix server --no-fund --no-audit appium@4
case $MOBILE_PLATFORM in
  android) ./server/node_modules/.bin/appium driver install uiautomator2 ;;
  ios) ./server/node_modules/.bin/appium driver install xcuitest ;;
  *) echo "$usage"; exit 2 ;;
esac
# The option lets Appium download the ChromeDriver that fits the Chrome on the device.
./server/node_modules/.bin/appium --address 127.0.0.1 --allow-insecure uiautomator2:chromedriver_autodownload > "$results/appium.log" 2>&1 &
appium=$!
curl --silent --show-error --fail --output /dev/null --retry 30 --retry-delay 1 --retry-all-errors http://127.0.0.1:4723/status

# TEMPORARY: finds out why this test sometimes fails.
if [ "$MOBILE_PLATFORM" = android ]; then
  for i in 1 2 3 4 5 6 7 8; do
    dotnet test Shop.Mobile --no-build --filter FullyQualifiedName~SettingsAppTests || { adb shell dumpsys window | grep -E 'mCurrentFocus|mFocusedApp'; grep -iE 'swipe|scroll|not found|StaleObject|exception' "$results/appium.log" | tail -40; }
  done
fi
dotnet test Shop.Mobile --no-build --logger "trx;LogFileName=mobile.trx" --results-directory "$results" | tee "$results/tests.log"
# An API test, a test of an app, and a test in the browser. Fewer means that one did not run.
grep -qE 'Passed! .*Passed: +3,' "$results/tests.log"
