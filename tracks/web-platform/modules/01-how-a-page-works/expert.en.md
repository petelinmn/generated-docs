---
title: "How a page works: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# How a page works: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Parsing has two stages: the tokenizer turns characters into tokens, the tree builder inserts nodes according to the current "insertion mode" (in `head`, in `body`, in a table). That is why a foreign element inside `<table>` is moved before the table and `<tr>` gets a `tbody`.

While the main parser waits for a script, a separate preload scanner reads ahead and requests the files it finds. It cannot see resources that a script adds — those load later.

## The event loop

Parsing, scripts, event handling and painting share one main thread.

```js
queueMicrotask(() => console.log('microtask'));
setTimeout(() => console.log('timeout'));
console.log('sync');
```

```text
sync
microtask
timeout
```

First the current code finishes, then all microtasks, and only then the next task. Painting happens between tasks: while a function runs, the screen does not update. More in [JavaScript](../../../javascript/overview.en.md) asynchrony.

## Forced layout

```js
const box = document.createElement('div');
document.body.append(box);
box.style.width = '100px';
console.log(box.offsetWidth);
box.style.width = '200px';
console.log(box.offsetWidth);
```

```text
100
200
```

Reading `offsetWidth` right after a write gives the new value: the browser must recompute layout immediately, without waiting for a frame. Alternating writes and reads in a loop (layout thrashing) turns one recalculation into thousands.

## Reference

| API | What it gives |
|---|---|
| `document.readyState` | `loading`, `interactive`, `complete` |
| `document.compatMode` | `CSS1Compat` or `BackCompat` |
| `document.characterSet` | the chosen encoding |
| `document.currentScript` | the running classic script; `null` in a module |
| `querySelector(All)` | an element or a static list |
| `getElementsBy*` | a live collection |
| `textContent` / `innerHTML` | text / markup |
| `requestAnimationFrame` | code before the next paint |

## Gotchas

- A page opened from `file://` has a special origin:

```text
file: origin=file://
```

Because of this modules and `fetch` of local files do not work as on a server.

- `<div/>` does not close the element: the following text ends up inside. HTML has no self-closing `div`.
- `<a>` inside `<a>` closes the outer link.
- An `id` makes an element available as a global variable (`box`); do not rely on it.

## Trade-offs and alternatives

Building a page on the server gives a faster first view and is easier for search engines; building in the browser makes transitions inside an app cheaper. Frameworks combine both with hydration, paying in script size.

## Code review

Bad:

```html
<head>
  <script src="app.js"></script>
</head>
<body>
  <div id="out"></div>
  <script>out.innerHTML = 'Hello, ' + new URLSearchParams(location.search).get('name')</script>
</body>
```

Comments: no doctype or charset; a blocking script in `head`; a value from the address goes into `innerHTML` — that is XSS; an element is reached through a global name.

Better:

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Greeting</title>
  <script src="app.js" defer></script>
</head>
<body><div id="out"></div></body>
</html>
```

```js
const name = new URLSearchParams(location.search).get('name') ?? 'guest';
document.querySelector('#out').textContent = `Hello, ${name}`;
```

## Code review checklist

- Are doctype, `lang`, `charset`, `viewport` present?
- Do scripts block parsing without reason?
- Is no user data put into `innerHTML`?
- Do `async` scripts not depend on each other?
- Is there no layout read in a loop with writes?

## Interview questions

**1. What happens after typing an address?**

<details><summary>Answer</summary>

DNS, connection, HTTP request, HTML parsing, resource loading, building DOM and styles, layout, paint.

</details>

**2. How does the DOM differ from HTML?**

<details><summary>Answer</summary>

HTML is text, the DOM is objects in memory that may have changed.

</details>

**3. `defer` versus `async`?**

<details><summary>Answer</summary>

`defer` runs after parsing and in order; `async` when ready, without order.

</details>

**4. Why does a script wait for styles?**

<details><summary>Answer</summary>

It may read a computed style.

</details>

**5. What does the doctype do?**

<details><summary>Answer</summary>

Switches on standards mode.

</details>

**6. `DOMContentLoaded` and `load`?**

<details><summary>Answer</summary>

The tree is ready versus all resources are loaded.

</details>

**7. Does a script from `innerHTML` run?**

<details><summary>Answer</summary>

No, but that does not protect from XSS.

</details>

**8. What is the preload scanner?**

<details><summary>Answer</summary>

Reading HTML ahead to start downloads earlier.

</details>

**9. What prints first: a zero timer or a microtask?**

<details><summary>Answer</summary>

The microtask.

</details>

**10. Why can reading `offsetWidth` be expensive?**

<details><summary>Answer</summary>

It forces a layout recalculation.

</details>

**11. A live and a static collection?**

<details><summary>Answer</summary>

`getElementsBy*` versus `querySelectorAll`.

</details>

## Cheat sheet

- doctype + `lang` + `charset` + `viewport`.
- Scripts: `defer` or a module.
- Text: `textContent`.

## Related materials

- [Performance diagnostics](../15-performance-diagnostics/overview.en.md)

## Sources

- [HTML: tree construction](https://html.spec.whatwg.org/multipage/parsing.html#tree-construction)
- [HTML: event loops](https://html.spec.whatwg.org/multipage/webappapis.html#event-loops)
