---
title: "Browser: the DOM and events: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 17-browser-dom-and-events
part: 3
tags: [dom, query-selector, class-list, dataset, events, bubbling, capturing, event-delegation, fetch, local-storage]
versions: "WHATWG DOM and HTML Living Standard; checked in Chrome 157 (headless)"
status: draft
updated: 2026-12-24
---

# Browser: the DOM and events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Modules](../09-modules/overview.en.md), [12 · Promises and async/await](../12-promises-and-async-await/overview.en.md) · **Time:** ~3 h

## What this module is about

The browser is the main environment for running JavaScript for interfaces. A page in it is represented by a tree of DOM objects and user actions come as events. The module explains how to find and change elements, handle a click and a form submission, load data through `fetch` and save it in `localStorage`. The script is connected as an ES module ([module 09](../09-modules/basics.en.md)) and uses top-level `await` and `fetch` ([module 12](../12-promises-and-async-await/basics.en.md)); event handlers are functions called through the task queue ([module 13](../13-event-loop-and-concurrency/basics.en.md)).

By the end of the module the reader can:

- find elements through `querySelector` and create them through `createElement`;
- handle events, understand bubbling and use delegation;
- tell the safe `textContent` from the dangerous `innerHTML` for foreign data;
- load data through `fetch` and store them in `localStorage`.

All examples were run in Chrome 157 (headless): the page was served by a local Node.js server, and the script collected the results and sent them back to the server. The code is in `<script type="module">` ([module 09](../09-modules/overview.en.md)); in a browser console it behaves the same way. Objects and arrays in the output are shown in JSON format (as the script collected them); a browser console formats them differently.

## Why it matters

Any interactive site is reading and changing the DOM, reacting to events and exchanging data with a server.

## The DOM: a tree of nodes

The browser parses HTML into a tree of **nodes**: elements, text, comments. The root is `document`. An element has a parent, children, siblings:

```html
<ul id="list" class="items"><li class="item" data-id="1">One</li><li class="item active" data-id="2">Two</li></ul>
```

- `element.parentElement`, `children`, `nextElementSibling` — navigating elements.
- `element.tagName` (`'LI'`), `id`, `className`, `classList`, `dataset` — properties.
- `data-*` attributes are available through `dataset` in camelCase: `data-new-key` ↔ `dataset.newKey`.

## Searching for elements

```js
const items = document.querySelectorAll('.item'); const live = document.getElementsByClassName('item');
console.log('qsa', items.length, items.constructor.name, 'live', live.length, live.constructor.name);
document.getElementById('list').append(Object.assign(document.createElement('li'), { className: 'item', textContent: 'Three' }));
console.log('after append: qsa', items.length, 'live', live.length);
const li = document.querySelector('li.active');
console.log(li.dataset.id, li.dataset, li.classList.contains('active'), li.closest('ul').id, li.matches('.item'), li.parentElement.tagName, li.nextElementSibling?.textContent);
```

```text
qsa 2 NodeList live 2 HTMLCollection
after append: qsa 2 live 3
2 {"id":"2"} true list true UL Three
```

- `querySelector(css)` is the first matching element or `null`, `querySelectorAll(css)` is a **static** `NodeList`: after adding an element it still holds `2`.
- `getElementsByClassName` and `getElementsByTagName` return a **live** `HTMLCollection`: it updated (`3`).
- `closest(css)` goes up through the ancestors to the first matching one, `matches(css)` checks the element itself.
- `getElementById('id')` is faster but searches only by id.

## Changing the DOM

```js
li.classList.toggle('active'); li.classList.add('x', 'y'); li.dataset.newKey = 'v';
console.log(li.className, li.getAttribute('data-new-key'), li.outerHTML);
const first = document.querySelector('.item'); document.getElementById('list').append(first);
console.log('moved', [...document.querySelectorAll('.item')].map(x => x.textContent).join(','));
first.remove(); console.log('removed connected?', first.isConnected, document.querySelectorAll('.item').length);
```

```text
item x y v <li class="item x y" data-id="2" data-new-key="v">Two</li>
moved Two,Three,One
removed connected? false 2
```

- `classList.add/remove/toggle/contains` manage classes without manual string handling.
- `append(node)` inserts at the end; inserting an already existing node **moves** it (`One` went to the end).
- `remove()` takes the node out of the document: `isConnected` is `false`, but the object remains and can be inserted again.
- `createElement` creates an element, `createDocumentFragment` a light container for batch insertion (after `append` the fragment is emptied).

## textContent and innerHTML

```js
const d = document.createElement('div'); d.innerHTML = '<b>bold</b> & <i>it</i>';
console.log(d.textContent, d.innerHTML, d.children.length);
d.textContent = '<b>not bold</b>'; console.log(d.innerHTML, d.children.length);
```

```text
bold & it <b>bold</b> &amp; <i>it</i> 2
&lt;b&gt;not bold&lt;/b&gt; 0
```

- `innerHTML` **parses** the string as markup: two elements appeared (`<b>`, `<i>`).
- `textContent` inserts **text**: `<b>` turned into `&lt;b&gt;` and did not become an element.
- If a string has user data, insert it with `textContent`: `innerHTML` executes markup and opens the way to XSS.
- `insertAdjacentHTML('beforeend', html)` inserts markup without overwriting the existing children.

## Events

A listener is attached with `addEventListener(type, function, options)`:

```js
const order = [];
const outer = document.getElementById('outer'), inner = document.getElementById('inner'), btn = document.getElementById('btn');
outer.addEventListener('click', () => order.push('outer-bubble'));
outer.addEventListener('click', () => order.push('outer-capture'), true);
inner.addEventListener('click', () => order.push('inner-bubble'));
btn.addEventListener('click', e => order.push('btn-target:' + (e.target === e.currentTarget)));
btn.click(); console.log('order', order);
```

```text
order ["outer-capture","btn-target:true","inner-bubble","outer-bubble"]
```

The markup: `#outer > #inner > #btn`. An event passes three phases:

1. **Capture** — top down; listeners with the third argument `true` (`outer-capture`).
2. **Target** — the element itself (`btn`).
3. **Bubble** — bottom up (`inner-bubble`, then `outer-bubble`).

- `e.target` is the element where the event happened; `e.currentTarget` (and `this` in an ordinary function) is the element the current listener is attached to.
- Listeners are called **synchronously**: the order `before`, `handler`, `after` with `btn.click()` (in the experiment).

## Controlling an event

```js
let onceCount = 0; btn.addEventListener('click', () => onceCount++, { once: true }); btn.click(); btn.click(); console.log('once', onceCount);
const a = document.createElement('a'); a.href = '#x'; let prevented;
a.addEventListener('click', e => { e.preventDefault(); prevented = e.defaultPrevented; }); document.body.append(a); a.click();
console.log('preventDefault', prevented, JSON.stringify(location.hash));
```

```text
once 1
preventDefault true ""
```

- `{ once: true }` — the listener fires once and is removed.
- `e.preventDefault()` cancels the default action: following the link did not happen (`location.hash` is empty).
- `e.stopPropagation()` stops the further path: the `outer` listener did not receive the event (in the experiment `stopped true`, `outer-after` was `false`).
- A listener can be removed only with the same function: `removeEventListener('click', () => …)` with a new arrow does not work (in the experiment the counter kept growing). A convenient alternative is `{ signal }` from an `AbortController`: after `abort()` the listener is removed.

## Event delegation

Instead of a listener on each `<li>`, you attach one to the parent and determine the target with `closest`:

```js
const ul = document.getElementById('list'); const hits = [];
ul.addEventListener('click', e => { const el = e.target.closest('li.item'); if (el && ul.contains(el)) hits.push(el.textContent); });
for (const x of ul.querySelectorAll('li')) x.click(); console.log('delegation', hits);
```

```text
delegation ["Two","Three"]
```

Elements added later (like `Three`) are handled without new subscriptions; fewer listeners, less memory.

## fetch

```js
const r404 = await fetch('/nope'); console.log('404', r404.ok, r404.status, await r404.text());
const rj = await fetch('/json'); console.log('json', rj.ok, rj.headers.get('content-type'), await rj.json());
const rp = await fetch('/echo', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ a: 1 }) });
console.log('post', await rp.json());
```

```text
404 false 404 not found
json true application/json {"ok":true,"n":1}
post {"method":"POST","ct":"application/json","body":"{\"a\":1}"}
```

- `fetch` returns a promise of a `Response`; **a 404 response does not reject the promise**: check `response.ok` and `status`.
- The body is read with `text()`, `json()`, `blob()`; it cannot be read **twice** (in the experiment a second `text()` threw a `TypeError`).
- A rejection happens only on a network error (`TypeError: Failed to fetch`).
- The method, headers and body go in the second argument; JSON must be serialized by hand.

## Storages

```js
localStorage.clear(); localStorage.setItem('n', 5); localStorage.setItem('o', JSON.stringify({ a: 1 }));
console.log('storage', typeof localStorage.getItem('n'), JSON.parse(localStorage.getItem('o')), localStorage.getItem('missing'), localStorage.length);
```

```text
storage string {"a":1} null 2
```

- `localStorage` stores **only strings** (the number `5` came back as a string), a nonexistent key gives `null`; objects go through `JSON.stringify`/`parse`.
- `localStorage` lives between sessions, `sessionStorage` until the tab is closed; both are tied to an origin (protocol + host + port).
- The data is available to any script of the page: **do not store secrets**.
- Cookies (`document.cookie`) are sent to the server with requests; cookies with the `HttpOnly` flag are not visible to JavaScript (in the experiment after the server set `sid`, it was not in `document.cookie`).

## An analogy: a building plan and buttons on walls

The DOM is a building plan: floors, rooms, furniture, every item has a place in the hierarchy. JavaScript is an electrician who finds the needed room on the plan (`querySelector`), rearranges furniture and hangs button handlers. A button press rises from bottom to top: first the button itself reacts, then the room, then the floor (bubbling), so one duty officer on the floor hears presses in all rooms (delegation).

```mermaid
flowchart TB
    B["button.add (target)"] -->|"bubbles"| L["ul#products: delegated listener"]
    L -->|"bubbles"| BODY["body"]
    BODY --> D["document"]
```

## A scenario: a product catalog with a cart

A Node.js server serves a page and a product list at `/api/products`. The script on the page builds the list, counts clicks on "Add" buttons with one delegated handler, checks bubbling, form submission without a reload, the difference between `textContent` and `innerHTML`, and `localStorage`. The page was run in Chrome (headless): the script writes results to `<pre id="out">` and the browser prints the resulting DOM (`chrome --headless=new --virtual-time-budget=5000 --dump-dom http://localhost:8765/`). The files `page.html` and `serve.mjs`:

```html
<!-- page.html -->
<!doctype html>
<html>
<body>
  <h1 id="title">Shop</h1>
  <ul id="products"></ul>
  <form id="search"><input name="q" value="mug"><button>Find</button></form>
  <p id="cart-count">0</p>
  <pre id="out"></pre>
  <script type="module">
    const out = [];
    const log = (...a) => out.push(a.map((x) => (typeof x === 'string' ? x : JSON.stringify(x))).join(' '));

    // 1. load data with fetch and build the list safely
    const products = await (await fetch('/api/products')).json();
    const list = document.querySelector('#products');
    for (const p of products) {
      const li = document.createElement('li');
      li.dataset.sku = p.sku;
      li.textContent = `${p.name} - ${p.price / 100} EUR `;     // text, not HTML
      const btn = document.createElement('button');
      btn.textContent = 'Add';
      btn.className = 'add';
      li.append(btn);
      list.append(li);
    }
    log('items:', list.children.length, '| first:', list.firstElementChild.dataset.sku);

    // 2. one delegated listener instead of one per button
    const cart = [];
    list.addEventListener('click', (event) => {
      const btn = event.target.closest('button.add');
      if (!btn) return;
      cart.push(btn.closest('li').dataset.sku);
      document.querySelector('#cart-count').textContent = String(cart.length);
    });
    list.querySelectorAll('button.add')[1].click();
    list.querySelectorAll('button.add')[0].click();
    list.querySelectorAll('button.add')[1].click();
    log('cart:', cart, '| counter shows', document.querySelector('#cart-count').textContent);

    // 3. new elements need no new listeners
    const extra = document.createElement('li'); extra.dataset.sku = 'NEW';
    extra.innerHTML = '<button class="add">Add</button>'; list.append(extra);
    extra.querySelector('button').click();
    log('after dynamic item:', cart.length);

    // 4. bubbling and stopPropagation
    const order = [];
    document.body.addEventListener('click', () => order.push('body'));
    list.addEventListener('click', () => order.push('ul'));
    const first = list.querySelector('button');
    first.addEventListener('click', () => order.push('button'));
    first.click();
    log('bubbling order:', order);
    first.addEventListener('click', (e) => e.stopPropagation(), { once: true });
    order.length = 0; first.click(); log('after stopPropagation:', order);

    // 5. form: preventDefault stops navigation
    const form = document.querySelector('#search');
    form.addEventListener('submit', (e) => { e.preventDefault(); log('search for', new FormData(form).get('q'), '(page not reloaded)'); });
    form.requestSubmit();

    // 6. textContent vs innerHTML with untrusted input
    const evil = '<img src=x onerror="document.title=\'hacked\'">';
    const a = document.createElement('div'); a.textContent = evil;
    const b = document.createElement('div'); b.innerHTML = evil;
    log('textContent children:', a.children.length, '| innerHTML children:', b.children.length, '| element created from text:', b.firstElementChild?.tagName);
    await new Promise((r) => setTimeout(r, 300));        // give the broken image time to fail
    log('document.title after innerHTML with untrusted input:', document.title || '(empty)');

    // 7. storage
    localStorage.setItem('cart', JSON.stringify(cart));
    log('stored:', localStorage.getItem('cart'), '| parsed length:', JSON.parse(localStorage.getItem('cart')).length, '| missing key:', localStorage.getItem('nope'));
    log('typeof window:', typeof window);
    document.querySelector('#out').textContent = out.join('\n');
  </script>
</body>
</html>

// serve.mjs (node serve.mjs)
import { createServer } from 'node:http';
import { readFileSync } from 'node:fs';
createServer((req, res) => {
  if (req.url === '/api/products') {
    res.setHeader('content-type', 'application/json');
    return res.end(JSON.stringify([{ sku: 'M-1', name: 'Mug', price: 1200 }, { sku: 'T-2', name: 'Tea', price: 450 }]));
  }
  if (req.url === '/' ) { res.setHeader('content-type', 'text/html'); return res.end(readFileSync(new URL('./page.html', import.meta.url))); }
  res.statusCode = 404; res.end();
}).listen(8765);
```

```text
items: 2 | first: M-1
cart: ["T-2","M-1","T-2"] | counter shows 3
after dynamic item: 4
bubbling order: ["button","ul","body"]
after stopPropagation: ["button"]
search for mug (page not reloaded)
textContent children: 0 | innerHTML children: 1 | element created from text: IMG
document.title after innerHTML with untrusted input: hacked
stored: ["T-2","M-1","T-2","NEW","M-1"] | parsed length: 5 | missing key: null
typeof window: object
```

### Walkthrough

- The list is built from `fetch` data: `createElement` creates nodes, `li.textContent = ...` writes text, `append` inserts. `dataset.sku` ties an element to data through the attribute `data-sku`. So the page gets exactly two list items (`items: 2`, first `M-1`).
- One handler on `ul` serves all buttons: `event.target.closest('button.add')` finds the clicked button and `closest('li')` its row. Three programmatic clicks added `["T-2","M-1","T-2"]` and the counter showed `3`. The `NEW` button created later started to work without a new handler (`after dynamic item: 4`): this is the main advantage of delegation over a handler on every button.
- An event bubbles from the target to the root: the order is `["button","ul","body"]`. `e.stopPropagation()` stops the rise and after it only the button itself fired. Stopping bubbling is rarely worth it: it breaks delegation and analytics that listen higher up.
- A form reloads the page by default; `e.preventDefault()` cancels this action and `new FormData(form).get('q')` reads the field `q` (`mug`). `requestSubmit()` triggers the `submit` event just like a button press, including field validation.
- The most important thing for security: the string `<img src=x onerror="...">` became harmless text through `textContent` (`children: 0`) but through `innerHTML` it turned into a live `IMG` element (`children: 1`), and after 300 ms its `onerror` handler ran code: `document.title` became `hacked`. This is cross-site scripting (XSS). User and server data is inserted through `textContent` or `createElement`; `innerHTML` is allowed only for trusted markup or after sanitization.
- `localStorage` stores only strings: an object is serialized with `JSON.stringify` and read with `JSON.parse`; a missing key gives `null`. Data stays between reloads but is available to any script of the page, so secrets (access tokens) are not stored in it ([module 20](../20-security/basics.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| find an element | `querySelector`, `querySelectorAll` | CSS selectors |
| create an element | `createElement`, `append` | safe |
| insert foreign text | `textContent` | not parsed as HTML |
| insert trusted markup | `innerHTML` (after sanitization) | otherwise XSS |
| many identical elements | delegation on the parent | works for new ones |
| stop a form reloading the page | `preventDefault` | own handling |
| data from a server | `fetch` and `await response.json()` | promises |
| data between visits | `localStorage` (strings) | not for secrets |
| a complex interface | a component framework | ([React](../../../react/overview.en.md), [Angular](../../../angular/overview.en.md)) |

Comparison: working with the DOM directly, as here, is simple and suits small pages; in large interfaces state and markup diverge and frameworks (React, Angular) solve this by building the DOM from a description of state. The same events exist in client-side C# applications ([Blazor](../../../blazor/overview.en.md)), but there is no direct access to `window` there. Node.js has no DOM: these APIs exist only in the browser (or in emulations like jsdom).

## Try it yourself

1. What happens if `closest('button.add')` is removed from the delegated handler and plain `event.target` is used?
2. Replace `textContent` with `innerHTML` when outputting the product name from `/api/products`. What is the danger here?
3. What will `JSON.parse(localStorage.getItem('nope'))` return and why is it not an error?

<details>
<summary>Answers</summary>

1. A click on text inside a button (or on the `li` row itself) gives a different `target` and the handler can fire not on a button or not fire at all; `closest` finds the nearest button ancestor regardless of where the click landed.
2. If the name comes from the server with markup (for example from another person's user input) it becomes live HTML and runs a script — XSS. The name has to be inserted as text.
3. `getItem` returns `null` and `JSON.parse(null)` converts `null` to the string `"null"` and parses it as the JSON value `null`, so the result is `null` without an error; for `undefined` parsing would fail.

</details>

## Beginner mistakes

- ❌ Thinking `fetch` rejects on `404` → ✅ check `response.ok`.
- ❌ `innerHTML` with user text → ✅ `textContent`.
- ❌ Reading a response body twice → ✅ save the result or `response.clone()`.
- ❌ A listener on each list element → ✅ delegation.
- ❌ Expecting `removeEventListener` to remove an anonymous function → ✅ keep the reference or use `{ signal }`.
- ❌ Storing objects in `localStorage` without JSON → ✅ `JSON.stringify`/`parse`.

## Summary

- The DOM is a tree of page objects; elements are found with `querySelector` and created with `createElement`.
- Events bubble from the target to the root; delegation puts one handler on the parent and works for future elements.
- Foreign data is inserted through `textContent`; `innerHTML` with an unsanitized string gives XSS.
- `preventDefault` cancels the default action, `stopPropagation` bubbling.
- `fetch` returns a promise; `localStorage` stores strings and is not suitable for secrets.

**Next:** in the scenario objects were created by direct calls while the language lets you intercept property reads and writes and describe your own object behaviour. This is metaprogramming (`Proxy`, `Reflect`, symbols), the topic of [module 18](../18-metaprogramming/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — load order, forms, Shadow DOM, CORS, workers
- Earlier: [13 · The event loop and concurrency](../13-event-loop-and-concurrency/basics.en.md#macrotasks-and-microtasks)

## Sources

- [MDN: Document Object Model](https://developer.mozilla.org/en-US/docs/Web/API/Document_Object_Model)
- [MDN: Introduction to events](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Scripting/Events)
- [MDN: Event bubbling](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Scripting/Event_bubbling)
- [MDN: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [MDN: Web Storage API](https://developer.mozilla.org/en-US/docs/Web/API/Web_Storage_API)
- [WHATWG DOM: Events](https://dom.spec.whatwg.org/#events)
