#!/usr/bin/env bash
# Pushes every package in a folder to nuget.org. Reads the key from NUGET_API_KEY.
#
# A version that is already published is skipped, so that a failed release can be run again. This does not use
# --skip-duplicate, because nuget.org also answers 409 for a reserved package ID, and that option hides the reason.
set -uo pipefail

shopt -s nullglob
packages=("${1:?Usage: push-packages.sh <folder>}"/*.nupkg)
if [ ${#packages[@]} -eq 0 ]; then
  echo "::error::No packages found in $1."
  exit 1
fi

failed=0
for package in "${packages[@]}"; do
  if output=$(dotnet nuget push "$package" --api-key "$NUGET_API_KEY" --source https://api.nuget.org/v3/index.json 2>&1); then
    echo "$output"
  elif grep -qiE "409.*already exists and cannot be modified" <<< "$output"; then
    echo "$output"
    echo "::notice::$(basename "$package") is already published."
  else
    echo "$output"
    echo "::error::nuget.org did not accept $(basename "$package"). The reason is in the log above."
    failed=1
  fi
done
exit $failed
