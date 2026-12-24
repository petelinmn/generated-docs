---
title: "Server rendering: basics"
lang: en
track: react
kind: module
doc: basics
slug: 14-server-rendering
part: 3
tags: [react, server-side-rendering, hydration, server-components, streaming]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Server rendering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [effects](../06-effects/overview.en.md), [Suspense](../12-concurrent-features/overview.en.md) · **Time:** ~2 h

## What this module is about

All previous modules ran React in a browser: an empty page and then JavaScript builds the interface. For an online shop that means the user and a search engine see emptiness until the script loads. By the end of the module the reader can:

- get HTML from a component on the server (`renderToString`);
- “bring to life” ready markup in a browser with `hydrateRoot`;
- avoid mismatches between server and browser and the use of browser APIs during render.

## The model: a postcard and bringing it to life

**Server rendering** (SSR) means React runs components on the server and returns ready HTML: the page is visible at once like a postcard. But a postcard does not react to clicks. **Hydration** is bringing it to life: the browser loads JavaScript, React walks the existing markup, matches it with its tree, attaches handlers and runs effects **without creating the DOM anew**. The condition: the first render in the browser must give the same markup as the server. Otherwise React reports an error and rebuilds the tree, losing speed and causing flicker.

```mermaid
sequenceDiagram
  participant B as Browser
  participant S as Server
  B->>S: request page
  S->>S: renderToString(component)
  S-->>B: HTML (visible at once)
  B->>B: load JavaScript
  B->>B: hydrateRoot: attach handlers, run effects
  Note over B: the page is interactive
```

## Rendering to HTML

```tsx
function Counter() {
  const [n, setN] = useState(0);
  useEffect(() => { console.log('effect ran'); }, []);
  return <button onClick={() => setN(n + 1)}>count {n}</button>;
}

renderToString(<Counter />);
// <button>count <!-- -->0</button>      — no handler, the effect did not run
```

The server has no DOM and no events. `renderToStaticMarkup` gives the same without React's helper comments, for HTML that will never be hydrated. Text is escaped:

```tsx
renderToString(<p>{'<script>x</script>'}</p>);
// <p>&lt;script&gt;x&lt;/script&gt;</p>
```

## Hydration

```tsx
// browser; the container already holds the server HTML
hydrateRoot(document.getElementById('root')!, <Counter />);
// the same <button> node is kept, the effect runs now, clicks work
```

`hydrateRoot` replaces `createRoot(...).render` for server-rendered pages. The component tree and its data must match what the server used.

## Browser objects

```tsx
function Width() { return <p>{window.innerWidth}</p>; }
renderToString(<Width />);   // ReferenceError: window is not defined
```

Read browser APIs in effects or event handlers, which do not run on the server.

## A scenario: a product page on the server and in the browser

The server turns a component into an HTML string and the browser “brings it to life” with `hydrateRoot`. Then two typical failures are shown: a text mismatch between server and browser and access to `window` while rendering on the server. The browser in the example is `jsdom` ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
(globalThis as any).IS_REACT_ACT_ENVIRONMENT = false;
import { useEffect, useState } from 'react';
import { renderToString } from 'react-dom/server';
import { hydrateRoot } from 'react-dom/client';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

function ProductPage({ product, renderedAt }: { product: { name: string; price: number }; renderedAt?: number }) {
  const [qty, setQty] = useState(1);
  useEffect(() => { console.log('  [effect] runs only in the browser'); }, []);
  return (
    <main>
      <h1>{product.name}</h1>
      <p>${(product.price * qty).toFixed(2)}</p>
      <button onClick={() => setQty(qty + 1)}>qty {qty}</button>
      {renderedAt !== undefined && <small>rendered at {renderedAt}</small>}
    </main>
  );
}

const product = { name: 'Notebook', price: 4.5 };

// --- Server: HTML as a string. No DOM, no events, no effects.
const html = renderToString(<ProductPage product={product} />);
console.log('server HTML:', html);

// --- Browser: the HTML is already on the page; React attaches to it
document.body.innerHTML = `<div id="root">${html}</div>`;
const before = document.querySelector('button');
const root = hydrateRoot(document.getElementById('root')!, <ProductPage product={product} />);
await sleep(30);
console.log('same <button> node kept:', document.querySelector('button') === before);
(document.querySelector('button') as HTMLButtonElement).click();
await sleep(30);
console.log('after a click:', document.querySelector('p')!.textContent, '|', document.querySelector('button')!.textContent);
root.unmount();

// --- A mismatch: the server and the browser render different text
const serverHtml = renderToString(<ProductPage product={product} renderedAt={1000} />);
document.body.innerHTML = `<div id="root">${serverHtml}</div>`;
hydrateRoot(document.getElementById('root')!, <ProductPage product={product} renderedAt={2000} />, {
  onRecoverableError: (error) => console.log('hydration problem:', (error as Error).message.split('\n')[0]),
});
await sleep(50);
console.log('text after the mismatch:', document.querySelector('small')?.textContent);

// --- Browser objects on the server
function Width() { return <p>{window.innerWidth}</p>; }
delete (globalThis as any).window;                           // the server has no window
try { renderToString(<Width />); } catch (e) { console.log('server render failed:', (e as Error).message); }
process.exit(0);
```

```text
server HTML: <main><h1>Notebook</h1><p>$<!-- -->4.50</p><button>qty <!-- -->1</button></main>
  [effect] runs only in the browser
same <button> node kept: true
after a click: $9.00 | qty 2
hydration problem: Hydration failed because the server rendered text didn't match the client. As a result this tree will be regenerated on the client. This can happen if a SSR-ed Client Component used:
  [effect] runs only in the browser
text after the mismatch: rendered at 2000
server render failed: window is not defined
```

### Walkthrough

- `renderToString` returned ready markup: it has the title, price and button but no handlers and the effect did not run. The `<!-- -->` comments separate adjacent text nodes: `hydrateRoot` matches the markup by them. The user sees the page at once before JavaScript loads.
- `hydrateRoot` does not create the DOM anew but attaches to the ready one: `<button>` stayed the same node (`true`), the effect ran only now and a click works (`$9.00`, `qty 2`). The component tree and data in the browser must match the server ones.
- The mismatch: the server rendered `rendered at 1000` while the browser expected `2000`. React reported a hydration error and **rebuilt** the tree on the client (the screen finally shows `2000`). So time, random numbers and environment-dependent data must not be computed during render: they are passed from the server as data or read in an effect.
- There is no `window` on the server: rendering fails with `window is not defined`. Browser APIs (`window`, `localStorage`, `document`) are read in effects and handlers that do not run on the server.
- Server components and server functions (React Server Components) go further: part of the tree runs only on the server and does not reach the browser; they are used through a framework (Next.js and others).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a public site with search traffic and a quick first paint | SSR through a framework (Next.js, React Router) | client-only React |
| a private dashboard behind a login, SEO does not matter | client React (Vite) | SSR (extra complexity) |
| a site of rarely changing pages | static generation (SSG) | SSR on every request |
| data only on the server (a database, keys) | server components | a client `fetch` with a secret |
| a value depends on the browser (`window`, a time zone) | an effect after hydration | computing during render |

Comparison with analogues: Client React is simpler and cheaper to host but shows an empty page until JavaScript loads. SSR speeds up the first paint and helps search engines but needs a server and consistency of the first render. Static generation (SSG) gives the same advantages without a server per request if data changes rarely. Server components reduce the amount of JavaScript in the browser. SSR usually need not be set up by hand: frameworks do it; related concepts are in [networks and HTTP](../../../networks/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What changes in the output if `createRoot(...).render(...)` is called in the browser instead of `hydrateRoot`?
2. Why does `Date.now()` in a component body cause a hydration error?
3. Where is it safe to read `localStorage` in a component with SSR?

<details>
<summary>Answers</summary>

1. React builds the DOM anew instead of attaching to the existing one: the `<button>` node is new and the server markup is replaced (flicker and loss of SSR benefits).
2. The server and the browser call the function at different times and get different numbers: the markup does not match. The time must be passed from the server as a prop or read in an effect.
3. In an effect or an event handler: they run only in the browser after hydration.

</details>

## Beginner mistakes

- ❌ `window`, `localStorage`, `document` during render → ✅ in an effect.
- ❌ Random numbers or current time in render → ✅ pass them from the server as data.
- ❌ `createRoot` over server HTML → ✅ `hydrateRoot`.

## Summary

- `renderToString` returns HTML without handlers and effects; the user sees the page before JavaScript loads.
- `hydrateRoot` attaches React to ready markup without recreating the DOM; then events and effects work.
- The first render in the browser must match the server one: time, random numbers and browser values are computed in an effect or passed as data.
- `window`, `document` and `localStorage` do not exist on the server: they are read in effects and handlers.
- In practice SSR and server components are used through a framework.

**Next:** the next level is the [advanced theory](advanced.en.md): streaming rendering, a `Suspense` boundary on the server and server components.

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: hydrateRoot](https://react.dev/reference/react-dom/client/hydrateRoot)
- [React: renderToString](https://react.dev/reference/react-dom/server/renderToString)
- [React: renderToPipeableStream](https://react.dev/reference/react-dom/server/renderToPipeableStream)
- [React: renderToReadableStream](https://react.dev/reference/react-dom/server/renderToReadableStream)
- [React: prerender](https://react.dev/reference/react-dom/static/prerender)
- [React: Server Components](https://react.dev/reference/rsc/server-components)
- [React: Server Functions](https://react.dev/reference/rsc/server-functions)
- [React: 'use client'](https://react.dev/reference/rsc/use-client)
- [React: 'use server'](https://react.dev/reference/rsc/use-server)
