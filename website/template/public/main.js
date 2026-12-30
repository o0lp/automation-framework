// Gives the parts that DocFX makes a data-testid, repairs their accessibility, and sets data-ready="true" on <html> when the page works. Tests use both.
// DocFX loads this file by its name. It draws the menus, the search results and the copy buttons only after the page has opened.
const slug = (text) => text.trim().toLowerCase().replace(/[^\p{L}\p{N}]+/gu, '-').replace(/^-|-$/g, '');

// A name that ends in "-" is completed with the text of the element.
const NAMES = [
  ['body > header', 'site-header'], ['body > footer', 'site-footer'], ['main', 'main-content'], ['article h1', 'page-title'],
  ['.navbar-brand', 'home-link'], ['header .nav-link', 'nav-'], ['[data-bs-target="#navpanel"]', 'menu-toggle'],
  ['#search-query', 'search'], ['#search-results', 'search-results'], ['.sr-item a', 'search-result'],
  ['.icons .dropdown-toggle', 'theme-toggle'], ['.icons .dropdown-item', 'theme-'],
  ['.actionbar [data-bs-target="#tocOffcanvas"]', 'contents-open'], ['.offcanvas-header .btn-close', 'contents-close'],
  ['#toc', 'contents'], ['#toc .filter input', 'contents-filter'], ['#toc li > a', 'contents-'],
  ['#affix', 'on-this-page'], ['#affix a', 'on-this-page-'], ['.code-action', 'copy-code'],
  ['#nextArticle .next a', 'next-page'], ['#nextArticle .prev a', 'previous-page'], ['.edit-link', 'edit-link'],
];

// What DocFX leaves out for people who use a keyboard or a screen reader. A picture beside the site's name needs no text of its own.
const REPAIRS = [
  ['#logo', { alt: '' }], ['#autocollapse', { 'aria-label': 'Main' }], ['#toc', { 'aria-label': 'Contents' }], ['#affix h5', { 'aria-level': '2' }],
  ['.icons .dropdown-toggle', { role: 'button', href: '#' }], ['pre code', { tabindex: '0' }],
];

// The dropdown for the programming language. Code in several languages stands directly below each other in docs/, so that GitHub shows
// all of it. Here, the reader sees one of them. "<!-- only:python -->" to "<!-- end -->" holds text for one language.
const LANGUAGES = { csharp: 'C#', python: 'Python', typescript: 'TypeScript', java: 'Java' };

// The list of headings beside the page, which DocFX draws later, must not have those of another language.
function hideLinksToHidden() {
  for (const link of document.querySelectorAll('#affix a[href*="#"]')) {
    const heading = document.getElementById(decodeURIComponent(link.hash.slice(1)));
    const hidden = heading?.hidden === true;
    const line = link.closest('li') ?? link;
    if (line.hidden !== hidden) line.hidden = hidden;
  }
}

function chooseLanguage() {
  const article = document.querySelector('article');
  if (!article) return;
  const languageOf = (element) => element?.matches('pre')
    ? Object.keys(LANGUAGES).find((id) => element.querySelector('code')?.classList.contains(`lang-${id}`)) : undefined;
  const parts = [];
  for (const pre of article.querySelectorAll('pre')) {
    const own = languageOf(pre);
    const others = [languageOf(pre.previousElementSibling), languageOf(pre.nextElementSibling)];
    if (own && others.some((other) => other && other !== own)) parts.push([own, pre]);
  }
  const comments = document.createTreeWalker(article, NodeFilter.SHOW_COMMENT);
  while (comments.nextNode()) {
    const only = comments.currentNode.data.match(/^ only:(\w+) $/)?.[1];
    for (let node = comments.currentNode.nextSibling; only && node && node.data !== ' end '; node = node.nextSibling) {
      if (node.nodeType === Node.ELEMENT_NODE) parts.push([only, node]);
    }
  }
  const offered = Object.keys(LANGUAGES).filter((id) => parts.some(([language]) => language === id));
  if (offered.length < 2) return;

  let saved = new URLSearchParams(location.search).get('lang');
  try { saved ??= localStorage.getItem('code-language'); } catch { /* Then the first language shows. */ }
  const label = document.createElement('label');
  label.className = 'code-language';
  const select = document.createElement('select');
  select.className = 'form-select';
  select.dataset.testid = 'language-select';
  select.append(...offered.map((id) => new Option(LANGUAGES[id], id)));
  select.value = offered.includes(saved) ? saved : offered[0];
  const show = () => {
    for (const [language, element] of parts) element.hidden = language !== select.value;
    hideLinksToHidden();
  };
  select.addEventListener('change', () => {
    show();
    try { localStorage.setItem('code-language', select.value); } catch { /* Then it holds for this page only. */ }
  });
  label.append('Code in', select);
  // The home page has a place for it. Every other page has it below its title.
  const place = article.querySelector('[data-languages]');
  if (place) place.append(label); else article.querySelector('h1')?.after(label);
  show();
}
chooseLanguage();

const has = (selector) => document.querySelector(selector) !== null;

function complete() {
  for (const [selector, attributes] of REPAIRS) {
    for (const element of document.querySelectorAll(selector)) {
      for (const [attribute, value] of Object.entries(attributes)) {
        if (element.getAttribute(attribute) !== value) element.setAttribute(attribute, value);
      }
    }
  }
  for (const [selector, id] of NAMES) {
    for (const element of document.querySelectorAll(selector)) {
      const value = id.endsWith('-') ? id + slug(element.textContent) : id;
      if (element.dataset.testid !== value) element.dataset.testid = value;
    }
  }
  hideLinksToHidden();
  // A page without a table of contents has no #toc.
  const drawn = has('header .nav-link') && has('.icons') && has('#search-query:not([disabled])') && (!has('#toc') || has('#toc li > a'));
  if (drawn && document.documentElement.dataset.ready !== 'true') {
    document.fonts.ready.then(() => { document.documentElement.dataset.ready = 'true'; });
  }
}

new MutationObserver(complete).observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ['disabled'] });
complete();

// The home page has a demo video.
if (has('[data-demo]')) import('./demo.js');

// A short tour, offered once to people on their first visit to the home page. An automated browser is never asked.
// tour.js and tour.css are the same files on all o0lp sites: https://github.com/o0lp/o0lp-site/blob/main/docs/tour.md
if (has('[data-tour]')) {
  const at = (id) => `[data-testid="${id}"]`;
  import('./tour.js').then(async ({ siteTour }) => {
    // The shared script of the o0lp sites may ask something about privacy first. It is there once the page has loaded, or not at all.
    const answered = new Promise((done) => {
      const ask = () => done(window.o0lpAnswered);
      if (document.readyState === 'complete') ask(); else addEventListener('load', ask, { once: true });
    });
    await siteTour({
      title: 'New to Softly.Automation?', line: 'See what is on this page in {steps} short steps.', again: 'You can start this tour again with “Take the tour” at the top.', answered,
      look: { paper: 'var(--bs-body-bg)', ink: 'var(--bs-body-color)', line: 'var(--tour-edge)', accent: 'var(--hot)', on: '#000', font: 'var(--bs-font-sans-serif)', radius: '5px' },
      steps: [
        { at: at('demo-section'), title: 'Watch a failed test', text: 'One browser test finds four bugs and writes the report, in 43 seconds.' },
        { at: '#install', title: 'Install it', text: 'Copy the commands for a new project, or add it to the one you have.' },
        { at: at('guide-link'), title: 'Read the guide', text: 'It goes from the first test to a pipeline, one step at a time.' },
        { at: '#search-query', title: 'Look something up', text: 'Type a word to search all guides.' },
      ],
    });
  }).catch((error) => console.error('The tour didn’t load:', error));
}

export default {};
