---
title: "How a page works: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# How a page works: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Execution order in practice

A page includes four scripts in `head` (`async`, `defer`, a module and a plain one), and at the end of `body` an inline script and an image. A local server delays `async.js` by 300 ms and the image by 600 ms. Each script prints its name and `document.readyState`:

```text
classic (head), body exists: false | readyState=loading
inline at the end of body | readyState=loading
defer | readyState=interactive
module | readyState=interactive
DOMContentLoaded | readyState=interactive
async | readyState=interactive
load | readyState=complete
```

With no delay for `async.js` the same document starts differently:

```text
async | readyState=loading
classic (head), body exists: false | readyState=loading
```

An `async` script runs when it has loaded: before a plain one, after `DOMContentLoaded` — as it happens. So it must depend neither on other scripts nor on the tree being ready.

A plain script also waits for stylesheets declared above it: it may ask for a computed style and the browser must know it. A slow stylesheet delays such a script and the parsing after it.

## Scripts created by a script

```js
const s = document.createElement('script');
s.textContent = "console.log('inserted by textContent: runs')";
document.body.append(s);

a.innerHTML = '<script>console.log("inserted by innerHTML")<\/script><b>ok</b>';
console.log('innerHTML: ' + a.innerHTML);
```

```text
inserted by textContent: runs
innerHTML: <script>console.log("inserted by innerHTML")</script><b>ok</b>
```

An element created with `createElement` runs. A tag from `innerHTML` appears in the tree but does not start. That is no protection against [XSS](../../../application-security/overview.en.md): handlers such as `onerror` on inserted elements do work.

## Encoding

The same string «Зелёный чай», saved in UTF-8 and served with `Content-Type: text/html` without a charset:

```text
u.html UTF-8 | Зелёный чай
n.html windows-1251 | Р—РµР»С‘РЅС‹Р№ С‡Р°Р№
```

The first file has `<meta charset="utf-8">`, the second does not: the browser chose an encoding from its locale settings. On another computer the guess may differ. The declaration must be within the first 1024 bytes of the file; an encoding in the HTTP header takes precedence over `meta`.

## Quirks mode

Without a doctype the browser imitates old browsers (quirks mode):

```html
<div id="box" style="width: 100; padding: 10px">box</div>
```

```js
console.log(document.compatMode + " width=" + JSON.stringify(box.style.width));
```

```text
BackCompat width="100px"     // without doctype
CSS1Compat width=""          // with <!doctype html>
```

In quirks mode a unitless number is accepted as pixels; in standards mode such a declaration is dropped. Other sizing rules differ too, so always write the doctype.

## Live and static collections

```js
const list = document.getElementsByTagName('p'), snap = document.querySelectorAll('p');
document.body.append(document.createElement('p'));
console.log(`live=${list.length} static=${snap.length}`);
```

```text
live=1 static=0
```

`getElementsByTagName` returns a live collection reflecting the current DOM; `querySelectorAll` a snapshot at call time. A loop over a live collection that adds the same elements may never end.

`childNodes` includes text nodes and comments, `children` only elements.

## Best practices

- Include scripts as modules or with `defer` in `head`: loading starts earlier, execution comes after parsing.
- Always write doctype, `lang`, `charset`, `viewport`.
- Insert text with `textContent`, not `innerHTML`.
- Check markup with a validator: it shows what the parser silently repaired.

## Common mistakes

- ❌ Expecting order from `async` scripts.
- ❌ Assembling HTML from strings with user data.
- ❌ Interleaving size reads and DOM writes in a loop — see the expert part.

## Comparison with other tracks

[React](../../../react/modules/01-components-and-jsx/overview.en.md) builds a description of the tree in memory and applies only differences to the DOM. Server rendering sends ready HTML, and then everything said about parsing applies to it too.

## Related materials

- [JavaScript modules](../../../javascript/overview.en.md)

## Sources

- [MDN: Document.readyState](https://developer.mozilla.org/en-US/docs/Web/API/Document/readyState)
- [HTML: determining the character encoding](https://html.spec.whatwg.org/multipage/parsing.html#determining-the-character-encoding)
- [MDN: Quirks mode](https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Quirks_mode_and_standards_mode)
