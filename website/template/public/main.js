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

export default {};
