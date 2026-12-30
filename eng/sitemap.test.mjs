import assert from 'node:assert/strict';
import { mkdir, mkdtemp, readFile, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { fingerprint, INDEX_NOW_KEY, writeSitemap } from './sitemap.mjs';

const page = (text, rest = '') => `<title>A</title>${rest}<main><article data-uid="">${text}</article></main>`;
const docfx = (...paths) => `<urlset>${paths.map((path) => `<url><loc>https://a.test${path}</loc><lastmod>2026-12-30T05:41:23+00:00</lastmod></url>`).join('')}</urlset>`;

test('only what a page says counts as a change', () => {
  assert.equal(fingerprint(page('Hello', '<script src="/new.js"></script>')), fingerprint(page('Hello')));
  assert.equal(fingerprint(page('<p data-testid="a">Hello</p>')), fingerprint(page('<p>Hello</p>')));
  // Code that moves down in its file changes the link to it on every page of that file.
  assert.equal(fingerprint(page('<a href="https://github.com/a/b/blob/main/C.cs/#L12">')), fingerprint(page('<a href="https://github.com/a/b/blob/main/C.cs/#L90">')));
  assert.notEqual(fingerprint(page('Goodbye')), fingerprint(page('Hello')));
});

test('a page keeps its date until it changes, and the time of the build is never one', async () => {
  const out = await mkdtemp(join(tmpdir(), 'sitemap-'));
  const build = async (online, live = true) => {
    await writeFile(join(out, 'sitemap.xml'), docfx('/index.html', '/docs/a.html'));
    await writeSitemap({ address: 'https://a.test', out, live, date: '2027-01-02T03:04:05.000Z', get: async () => online });
    return [await readFile(join(out, 'sitemap.xml'), 'utf8'), await readFile(join(out, 'pages.json'), 'utf8')];
  };
  try {
    await writeFile(join(out, 'index.html'), page('Home'));
    await mkdir(join(out, 'docs'));
    await writeFile(join(out, 'docs/a.html'), page('A'));

    // The first time, nobody knows when a page changed.
    let [map, pages] = await build(new Response('', { status: 404 }));
    assert.match(map, /<loc>https:\/\/a\.test\/<\/loc>/);
    assert.doesNotMatch(map, /index\.html|lastmod/);
    assert.equal(await readFile(join(out, `${INDEX_NOW_KEY}.txt`), 'utf8'), INDEX_NOW_KEY);

    await writeFile(join(out, 'docs/a.html'), page('B'));
    [map, pages] = await build(new Response(pages));
    assert.match(map, /\/docs\/a\.html<\/loc><lastmod>2027-01-02T03:04:05\.000Z/);
    assert.equal(map.match(/lastmod>/g).length, 2);

    // An unreadable site stops nothing, and leaves no wrong dates behind.
    const log = console.log;
    console.log = () => {};
    [map, pages] = await build(new Response('', { status: 500 })).finally(() => { console.log = log; });
    assert.doesNotMatch(map, /lastmod/);
    assert.equal(pages, 'null\n');
    [map] = await build(new Response(pages));
    assert.doesNotMatch(map, /lastmod/);

    // A build that isn't published has no dates.
    [map, pages] = await build(new Response('{}'), false);
    assert.doesNotMatch(map, /lastmod/);
    assert.equal(pages, 'null\n');
  } finally { await rm(out, { recursive: true }); }
});

test('a site below another path keeps that path once', async () => {
  const out = await mkdtemp(join(tmpdir(), 'sitemap-'));
  try {
    await writeFile(join(out, 'index.html'), page('Home'));
    await writeFile(join(out, 'sitemap.xml'), docfx('/framework/index.html'));
    await writeSitemap({ address: 'https://a.test/framework', out, live: false });
    assert.match(await readFile(join(out, 'sitemap.xml'), 'utf8'), /<loc>https:\/\/a\.test\/framework\/<\/loc>/);
  } finally { await rm(out, { recursive: true }); }
});
