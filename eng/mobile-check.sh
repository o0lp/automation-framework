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
clean_up() {
  status=$?
  [ -z "$appium" ] || kill "$appium" 2> /dev/null || true
  if [ "$status" != 0 ] && [ -f "$results/appium.log" ]; then
    echo "The end of Appium's log:"
    tail -n 400 "$results/appium.log" | cut -c 1-400
  fi
  rm -rf "$root"
}
trap clean_up EXIT

if [ "$MOBILE_PLATFORM" = android ]; then
  # On a slow emulator, Android shows "Pixel Launcher isn't responding" on top of the app under test.
  adb shell settings put global hide_error_dialogs 1
fi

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

if [ "$MOBILE_PLATFORM" = ios ]; then
  # The first build of Appium's helper app takes minutes. Without this, the first test waits for it.
  ios=$(xcrun simctl list devices | awk '/^-- /{version=$3} /\(Booted\)/ && !found++ {print version}')
  ./server/node_modules/.bin/appium driver run xcuitest build-wda --sdk "$ios" > "$results/build-wda.log" 2>&1 \
    || { tail -n 100 "$results/build-wda.log"; exit 1; }
  # The first start of Safari on a new simulator is slow too.
  xcrun simctl openurl "${MOBILE_DEVICE:-booted}" https://testersplayground.com/
fi

# The option lets Appium download the ChromeDriver that fits the Chrome on the device.
./server/node_modules/.bin/appium --address 127.0.0.1 --allow-insecure uiautomator2:chromedriver_autodownload > "$results/appium.log" 2>&1 &
appium=$!
# On a busy Mac, Appium has taken more than 30 seconds to start.
curl --silent --show-error --fail --output /dev/null --retry 180 --retry-delay 1 --retry-all-errors http://127.0.0.1:4723/status

if [ "$MOBILE_PLATFORM" = android ]; then
  # Closes a message that was there before the setting above.
  adb shell am broadcast -a android.intent.action.CLOSE_SYSTEM_DIALOGS
fi

dotnet test Shop.Mobile --no-build --logger "trx;LogFileName=mobile.trx" --results-directory "$results" | tee "$results/tests.log"
# An API test, a test of an app, and a test in the browser. Fewer means that one did not run.
grep -qE 'Passed! .*Passed: +3,' "$results/tests.log"
