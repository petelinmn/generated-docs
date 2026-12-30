---
title: "How a page works: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# How a page works: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** none · **Time:** ~2 h

## What this module is about

A buyer opens the address of the "Tea Shop" and a moment later sees a name, a price and a button. Between these two events the browser receives text, parses it, fetches more files and draws pixels. While this path is unknown, page behaviour looks random: a script "does not see" a button, Russian text turns into gibberish, the developer tools contain elements that are not in the file.

By the end you can explain what page loading consists of, tell source HTML from the DOM, include a script correctly and check all of it in DevTools.

## Preparation

You need Edge or Chrome and any editor. Create a `tea-shop` folder with three files.

`index.html`:

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Tea Shop</title>
  <link rel="stylesheet" href="styles.css">
</head>
<body>
  <h1>Tea Shop</h1>
  <p class="price">Green tea: <strong>7.50</strong> EUR</p>
  <script src="app.js" defer></script>
</body>
</html>
```

`styles.css`:

```css
.price strong {
  color: darkgreen;
}
```

`app.js`:

```js
console.log('app.js: heading is', document.querySelector('h1').textContent);
```

Open `index.html` with a double click. The page shows a heading and a price in dark green. The F12 key opens the developer tools (DevTools); the Console tab shows the line `app.js: heading is Tea Shop`.

## What the file consists of

```html
<p class="price">Green tea</p>
```

`<p class="price">` is the start tag, `</p>` the end tag. Together with what is between them it is an element. `class="price"` is an attribute: a name and a value that refine the element. By `class` styles and scripts find elements, by `href` a link knows its address, by `src` an image knows its file. Some elements (`meta`, `link`, `img`, `input`) have no content, and no end tag is written.

`head` holds what concerns the document as a whole: encoding, the tab title, style links. `body` holds what is visible on the page. The `meta name="viewport"` tag tells a phone not to shrink the page as if it were a wide desktop screen.

Three languages share the work: HTML says what is on the page, CSS how it looks, JavaScript how it behaves. A page stays readable even if styles and scripts did not load — that is why meaning and content go into HTML.

## The model: a drawing and the built house

An HTML file is like a drawing, the DOM like a house built from it. The builder reads the drawing top to bottom, noticing and fixing inaccuracies on the way. The residents (scripts) later move walls, and the drawing does not change.

```mermaid
flowchart LR
  URL["address"] --> NET["response: HTML text"]
  NET --> P["parser"]
  P --> DOM["DOM tree"]
  P -.finds.-> CSS["CSS files"]
  P -.finds.-> JS["scripts"]
  CSS --> CSSOM["style rules"]
  DOM --> R["style, layout, paint"]
  CSSOM --> R
  R --> S["pixels on screen"]
  JS -->|changes| DOM
```

The diagram reads left to right, but the stages overlap: parsing starts when the first bytes arrive, not the whole file.

## Request and response

When an address begins with `http://` or `https://`, the browser sends an HTTP request and receives a response: a status code (200 is success, 404 not found), headers and a body. The `Content-Type` header says what to take the body for: `text/html` is parsed as a page, `text/css` as styles.

When a file is opened from disk there is no network, the address begins with `file://` and some things behave differently. To work as with a real site, start a local server in the folder:

```bash
python -m http.server 8000      # Windows: py -m http.server 8000
```

The page address is `http://localhost:8000/`. The Network tab in DevTools shows a row per file: HTML, styles, script.

## From text to tree

The parser reads characters, groups them into tokens — start tag, text, end tag — and assembles a tree of nodes from them. An element node corresponds to a tag, a text node to a piece of text. The tree can be printed from the console:

```js
function print(node, depth = 0) {
  if (node.nodeType === Node.TEXT_NODE && !node.textContent.trim()) return;
  const label = node.nodeType === Node.TEXT_NODE ? `"${node.textContent.trim()}"` : node.nodeName;
  console.log('  '.repeat(depth) + label);
  node.childNodes.forEach(child => print(child, depth + 1));
}
print(document.body);
```

```text
BODY
  H1
    "Tea Shop"
  P
    "Green tea:"
    STRONG
      "7.50"
    "EUR"
  SCRIPT
```

Three observations. The paragraph is not one line of text but three nodes: text, a `strong` element and text again. Spaces and line breaks between tags are nodes too, the function skips them. Comments and indentation of the source are not visible on screen, while the nesting follows the tags.

## The DOM is alive

A script works with the tree, not the file:

```js
const strong = document.querySelector('strong');
console.log(getComputedStyle(strong).color);
strong.textContent = '6.90';
console.log(document.querySelector('.price').textContent);
```

```text
rgb(0, 100, 0)
Green tea: 6.90 EUR
```

The price on screen changed at once. The file `index.html` stayed as it was: after a reload it is 7.50 again. `getComputedStyle` returns final style values — `darkgreen` became `rgb(0, 100, 0)`.

Hence the difference between two browser commands. "View page source" shows the text that came from the server. The Elements tab in DevTools shows the current DOM. If a framework built the page, the source may be nearly empty while Elements holds hundreds of elements.

## The parser forgives errors

HTML does not stop on an error. A file with no `</p>`, crossed tags and a table without `tbody`:

```html
<title>Broken</title>
<p>First
<p>Second <b>bold <i>both</b> italic</i>
<table><tr><td>cell</table>
```

```js
console.log(document.documentElement.outerHTML);
```

```text
<html><head><title>Broken</title>
</head><body><p>First
</p><p>Second <b>bold <i>both</i></b><i> italic</i>
<table><tbody><tr><td>cell</td></tr></tbody></table>
</p></body></html>
```

The browser added `html`, `head`, `body` and `tbody`, closed the first paragraph before the second and split `<i>` into two elements. The repair rules are written in the standard, so different browsers build the same tree. But that tree may differ from what was intended, and styles or a script "do not work".

This file has no `<!doctype html>`, so the table stayed inside the paragraph: quirks mode applied, see the advanced part.

## Scripts and order

On meeting `<script src>` the parser by default stops, loads the file and runs it. A script in `head` therefore does not see elements below. Attributes change the order:

| Inclusion | When it runs | Parsing stops |
|---|---|---|
| `<script src>` | as soon as it loads | yes |
| `<script src defer>` | after parsing, in document order | no |
| `<script type="module">` | like `defer` | no |
| `<script src async>` | as soon as it loads, order not guaranteed | only while running |

For code that works with the page take `defer` or a module. `async` suits independent scripts such as a visit counter.

## Two readiness events

- `DOMContentLoaded` — HTML is parsed, deferred scripts and modules have run.
- `load` — images, styles and other resources are loaded too.

Usually you need the first, and a `defer` script needs neither: the tree is ready when it starts.

## When to use what

| Task | Tool |
|---|---|
| see what the server sent | view source, the Network tab |
| see what the browser has now | the Elements tab |
| check an expression | the Console tab |
| a static site with no build | HTML, CSS, JS files |
| a complex interactive interface | a framework over the DOM: [React](../../../react/overview.en.md), [Angular](../../../angular/overview.en.md) |

## Try it yourself

<details>
<summary>Remove <code>defer</code> and move the script tag to <code>head</code>. What does the console print?</summary>

An error: `document.querySelector('h1')` returns `null`, because `body` is not parsed yet when it runs.

</details>

<details>
<summary>Delete the <code>meta charset</code> line, change the name to Russian and open the page through the server.</summary>

The text may turn into unrelated characters: without a declaration the browser guesses the encoding. Details are in the advanced part.

</details>

<details>
<summary>Write <code>&lt;p&gt;text&lt;div&gt;block&lt;/div&gt;&lt;/p&gt;</code> in HTML and open Elements.</summary>

The paragraph closes before `div`: `p` cannot contain block elements. An empty second paragraph also appears from the extra `</p>`.

</details>

## Beginner mistakes

- ❌ Looking up an element from a script in `head` without `defer` → ✅ `defer` or a module.
- ❌ Omitting `<!doctype html>` and `<meta charset="utf-8">`.
- ❌ Checking markup by view source when a script builds the page.
- ❌ Assuming that a displayed page means correct markup.

## Summary

- The browser builds a DOM tree from HTML text and draws from it.
- Markup errors are repaired silently and predictably.
- Scripts change the DOM, not the file.
- `defer` and modules run after parsing.
- Elements and Network show facts, not intentions.

**Next:** the tree is built, but the browser does not care whether something is a heading or just large text — people and programs do. That is [module 02](../02-html-semantics/overview.en.md). Script execution order step by step is in [advanced theory](advanced.en.md).

## Related materials

- [JavaScript types and values](../../../javascript/modules/02-types-and-values/overview.en.md)

## Sources

- [HTML Living Standard: parsing](https://html.spec.whatwg.org/multipage/parsing.html)
- [MDN: Introduction to the DOM](https://developer.mozilla.org/en-US/docs/Web/API/Document_Object_Model/Introduction)
- [MDN: script element](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/script)
