#!/usr/bin/env bash
# Builds the documentation website from website/ and docs/ into website/_site. Fails on a broken link.
set -euo pipefail

cd "$(dirname "$0")/../website"
# The address that the pages, the sitemap and search engines get. The workflow takes it from the GitHub Pages settings.
site=${SITE_URL:-https://automation-framework.o0lp.com}
site=${site%/}
# Proves to Google Search Console who owns the site. It is public, and Google checks it again from time to time: keep it.
export GOOGLE_VERIFICATION=b2Zc_1nS0mYb7qc6CGYfCF5JueTlU1tCMLlzUvsn4_k
rm -rf _site api
dotnet tool restore
dotnet docfx docfx.json --warningsAsErrors

# DocFX does not write these tags. Search engines use the first two, and chat apps and social sites use the others.
find _site -name '*.html' ! -name 'toc.html' | while read -r file; do
  path=${file#_site/}
  SITE_URL="$site/${path/#index.html/}" SITE_ROOT="$site" SITE_IMAGE="$site/social.png" perl -0pi -e '
    my ($title) = /<title>\s*(.*?)\s*<\/title>/s;
    my ($description) = /<meta name="description" content="(.*?)">/s;
    my $tags = qq(<link rel="canonical" href="$ENV{SITE_URL}">\n)
      . qq(      <meta name="google-site-verification" content="$ENV{GOOGLE_VERIFICATION}">\n)
      . qq(      <meta property="og:type" content="website">\n)
      . qq(      <meta property="og:url" content="$ENV{SITE_URL}">\n)
      . qq(      <meta property="og:title" content="$title">\n)
      . (defined $description ? qq(      <meta property="og:description" content="$description">\n) : "")
      . qq(      <meta property="og:image" content="$ENV{SITE_IMAGE}">\n)
      . qq(      <meta name="twitter:card" content="summary_large_image">\n);
    $tags .= qq(      <meta property="og:site_name" content="Softly.Automation">\n);
    # Google shows this name above the address of a result. It reads it from the home page only.
    if ($ENV{SITE_URL} eq "$ENV{SITE_ROOT}/") {
      $tags .= qq(      <script type="application/ld+json">{"\@context":"https://schema.org","\@type":"WebSite","name":"Softly.Automation","url":"$ENV{SITE_ROOT}/"}</script>\n);
    }
    # On a subdomain of o0lp.com, the page shares the analytics, ads and privacy choices of the other o0lp sites.
    if ($ENV{SITE_URL} =~ m{^https://[\w-]+\.o0lp\.com/}) {
      my $ads = $ENV{SITE_URL} =~ m{/api/} ? "false" : "true";
      $tags .= qq(      <script src="https://o0lp.com/shared/site.js" data-ads="$ads" defer></script>\n);
      my $links = qq(<a href="https://o0lp.com/" data-testid="all-projects-link">More from o0lp</a> )
        . qq(<a href="https://o0lp.com/legal#packages" data-testid="legal-link">Legal and disclaimers</a> )
        . qq(<a href="https://o0lp.com/privacy" data-testid="privacy-link">Privacy policy</a> )
        . qq(<button type="button" data-privacy-choices data-testid="privacy-choices">Privacy choices</button>);
      s/(>Buy me a coffee<\/a>)/$1 $links/;
    }
    s/\s*<\/head>/\n      $tags  <\/head>/;' "$file"
done

sed -i.bak "s|https://automation-framework.o0lp.com|$site|g" _site/sitemap.xml
rm _site/sitemap.xml.bak
node ../eng/sitemap.mjs _site "$site"
printf 'User-agent: *\nAllow: /\n\nSitemap: %s/sitemap.xml\n' "$site" > _site/robots.txt
echo "Built website/_site for $site"
