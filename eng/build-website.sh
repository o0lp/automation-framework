#!/usr/bin/env bash
# Builds the documentation website from website/ and docs/ into website/_site. Fails on a broken link.
set -euo pipefail

cd "$(dirname "$0")/../website"
site=https://o0lp.github.io/automation-framework
rm -rf _site api
dotnet tool restore
dotnet docfx docfx.json --warningsAsErrors

# DocFX does not write these tags. Search engines use the first, and chat apps and social sites use the others.
find _site -name '*.html' ! -name 'toc.html' | while read -r file; do
  path=${file#_site/}
  SITE_URL="$site/${path/#index.html/}" SITE_IMAGE="$site/icon.png" perl -0pi -e '
    my ($title) = /<title>\s*(.*?)\s*<\/title>/s;
    my ($description) = /<meta name="description" content="(.*?)">/s;
    my $tags = qq(<link rel="canonical" href="$ENV{SITE_URL}">\n)
      . qq(      <meta property="og:type" content="website">\n)
      . qq(      <meta property="og:url" content="$ENV{SITE_URL}">\n)
      . qq(      <meta property="og:title" content="$title">\n)
      . (defined $description ? qq(      <meta property="og:description" content="$description">\n) : "")
      . qq(      <meta property="og:image" content="$ENV{SITE_IMAGE}">\n);
    s/\s*<\/head>/\n      $tags  <\/head>/;' "$file"
done
echo "Built website/_site"
