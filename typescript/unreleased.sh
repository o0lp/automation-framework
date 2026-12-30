#!/bin/sh
# Installs what this package needs, with Softly, Fetchly and Waitr from their branches.
# Until those are on npm. Then remove this file, commit a package-lock.json, and use `npm ci` in the workflows.
set -eu
cd "$(dirname "$0")"
packages=$(mktemp -d)
for name in softly fetchly waitr; do
  git clone --quiet --depth 1 --branch claude/project-thread-33gc0l "https://github.com/o0lp/$name" "$packages/$name"
  (cd "$packages/$name/typescript" && npm ci --no-audit --no-fund && npm pack --pack-destination "$packages") > /dev/null
done
npm install --no-save --no-package-lock --no-audit --no-fund "$packages"/*.tgz
echo "$packages" > node_modules/.unreleased
