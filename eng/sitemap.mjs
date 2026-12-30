// Writes the sitemap of the website with the day on which each page last changed, and /pages.json, which the next build compares with.
// DocFX dates every page with the time of the build, and search engines ignore dates that are wrong.
// Only a build that gets published looks at what is online. Every other one has no dates. A page without a known date gets none.
// Usage: node eng/sitemap.mjs <folder of the built site> <address>
import { createHash } from 'node:crypto';
import { readFile, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

/** Proves to Bing and the other search engines behind IndexNow that a message about a changed page is ours. All o0lp sites share it. It is public, not a secret. */
export const INDEX_NOW_KEY = 'a649f05ddccb55bc89467327bd60fabd';

/** Changes only with what a page says: not with its header, footer, scripts, test ids, or the line on which the code of a member is. */
export function fingerprint(html) {
  const text = html.replace(/\r\n/g, '\n');
  const parts = [/<title>[\s\S]*?<\/title>/, /<meta name="description"[^>]*>/, /<article[\s>][\s\S]*<\/article>/].map((part) => text.match(part)?.[0] ?? '');
  return createHash('sha256').update(parts.join('\n').replace(/\sdata-testid="[^"]*"/g, '').replace(/#L\d+(?=")/g, '')).digest('hex').slice(0, 16);
}

export const sitemap = (address, pages) => `<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">\n${Object.entries(pages).map(([path, { changed }]) => `  <url><loc>${address}${path}</loc>${changed ? `<lastmod>${changed}</lastmod>` : ''}</url>`).join('\n')}\n</urlset>\n`;

/** Keeps the date of each page that says the same as before. `before` is null when the site never had the file. */
export const compare = (before, now, date) => Object.fromEntries(Object.entries(now).map(([path, print]) => {
  const old = before?.[path];
  const changed = old?.print === print ? old.changed : before ? date : undefined;
  return [path, { print, ...(changed && { changed }) }];
}));

/** Takes the pages from the sitemap that DocFX made. */
export async function writeSitemap({ address, out, live, get = fetch, date = new Date().toISOString() }) {
  const files = [...(await readFile(join(out, 'sitemap.xml'), 'utf8')).matchAll(/<loc>https?:\/\/[^/<]+([^<]*)<\/loc>/g)].map(([, path]) => path);
  if (!files.length) throw new Error('The sitemap of DocFX has no pages.');
  const base = new URL(address).pathname.replace(/\/$/, '');
  const now = {};
  for (const file of files) {
    const path = file.slice(base.length);
    // The home page names itself "/", so the sitemap does too.
    now[path === '/index.html' ? '/' : path] = fingerprint(await readFile(join(out, path), 'utf8'));
  }
  let before = null;
  let failed = !live;
  if (live) try {
    const response = await get(`${address}/pages.json`, { signal: AbortSignal.timeout(20_000), headers: { 'cache-control': 'no-cache' } });
    if (response.ok) before = await response.json();
    else if (response.status !== 404) throw new Error(`it answered ${response.status}`);
  } catch (error) {
    failed = true;
    console.log(`::warning::The sitemap has no dates this time, because the pages online could not be read: ${error.message}`);
  }
  const pages = compare(before, now, date);
  await writeFile(join(out, 'sitemap.xml'), sitemap(address, pages));
  // "null" lets the build after a failed one start again without wrong dates.
  await writeFile(join(out, 'pages.json'), `${JSON.stringify(failed ? null : pages)}\n`);
  await writeFile(join(out, `${INDEX_NOW_KEY}.txt`), INDEX_NOW_KEY);
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const [out, address] = process.argv.slice(2);
  await writeSitemap({ out, address, live: Boolean(process.env.SITEMAP_DATES) });
}
