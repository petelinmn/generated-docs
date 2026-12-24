---
title: "Concurrent features: basics"
lang: en
track: react
kind: module
doc: basics
slug: 12-concurrent-features
part: 3
tags: [react, suspense, transitions, concurrent-rendering, error-boundaries]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Concurrent features: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [effects](../06-effects/overview.en.md), promises · **Time:** ~2 h

## What this module is about

So far data loading ([module 06](../06-effects/basics.en.md)) was manual: a “loading” state, flags, errors. React can do this declaratively and not block the interface during heavy updates. By the end of the module the reader can:

- show a fallback while code and data load (`lazy`, `Suspense`, `use`);
- catch loading errors with an error boundary;
- mark updates as non-urgent (`useTransition`) so the old screen stays in place.

## The model: a checkout queue with a spare sign

A component that lacks data tells React: “wait”. The nearest **`Suspense`** boundary shows a fallback instead of the subtree and returns the content when data is ready. An **error boundary** catches a render error below it and shows an error fallback. A **transition** is an update React considers non-urgent: input and clicks stay responsive and if the new screen waits for data the previous one is shown instead of the fallback.

```mermaid
flowchart TD
  U["click: next"] --> T{"transition?"}
  T -- no --> F["Suspense fallback at once"]
  T -- yes --> K["keep the old screen, isPending = true"]
  F --> D["data ready: new screen"]
  K --> D
  D -.->|"promise rejected"| E["error boundary: alert"]
```

## Loading code on demand

```tsx
const Chart = lazy(() => import('./Chart'));

<Suspense fallback={<p>loading</p>}>
  <Chart />
</Suspense>
// first <p>loading</p>, then the chart
```

`lazy` takes a function that returns a dynamic import of a module with a default export. While the code is loading the nearest `Suspense` boundary shows its fallback.

## Where to put the boundary

Everything inside the boundary is replaced:

```tsx
<Suspense fallback={<p>loading</p>}>
  <h1>title</h1>
  <Wait />               {/* suspends */}
</Suspense>
// <p>loading</p>  — the title is hidden too
```

Place boundaries around the parts that may load, not around the whole page.

## Errors

An error boundary shows a fallback when rendering below it throws. It can only be written as a class (or taken from a library).

```tsx
class Boundary extends Component<{ children: ReactNode }, { error: string }> {
  state = { error: '' };
  static getDerivedStateFromError(e: Error) { return { error: e.message }; }
  render() {
    return this.state.error ? <p role="alert">{this.state.error}</p> : this.props.children;
  }
}

<Boundary><Suspense fallback={<p>loading</p>}><Fail /></Suspense></Boundary>
// a rejected promise read by use() renders <p role="alert">no data</p>
```

## A scenario: switching products with waiting and an error

The product page gets data through `use(promise)` inside `Suspense` and an error boundary catches the error. The “next” button switches the product: product 2 loads and product 3 fails. The same code runs without a transition and with `useTransition`. The example runs without `act`, as in a browser ([preparation](../02-props-and-composition/basics.en.md)); the 450 ms pauses are needed because React does not show content right after a fallback so that the fallback does not flicker.

```tsx
import './setup';                       // jsdom, see module 02
(globalThis as any).IS_REACT_ACT_ENVIRONMENT = false;   // run like in a browser, without act()
import { Component, Suspense, startTransition, use, useState, useTransition, type ReactNode } from 'react';
import { createRoot } from 'react-dom/client';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// Promises are cached by id: use() must receive the SAME promise on every render
const cache = new Map<number, Promise<string>>();
function getProduct(id: number): Promise<string> {
  if (!cache.has(id)) {
    cache.set(id, sleep(30).then(() => {
      if (id === 3) throw new Error('product 3 is gone');
      return `Product ${id}`;
    }));
  }
  return cache.get(id)!;
}

function ProductView({ id }: { id: number }) {
  return <h1>{use(getProduct(id))}</h1>;                  // suspends until the promise resolves
}

class ErrorBoundary extends Component<{ children: ReactNode }, { error: string }> {
  state = { error: '' };
  static getDerivedStateFromError(e: Error) { return { error: e.message }; }
  render() { return this.state.error ? <p role="alert">{this.state.error}</p> : this.props.children; }
}

function App({ withTransition }: { withTransition: boolean }) {
  const [id, setId] = useState(1);
  const [pending, startPending] = useTransition();
  function next() {
    if (withTransition) startPending(() => setId(id + 1));   // low priority: keep the old screen while loading
    else setId(id + 1);                                      // urgent: show the fallback at once
  }
  return (
    <div>
      <button onClick={next}>next</button>{pending && <span> (updating)</span>}
      <ErrorBoundary>
        <Suspense fallback={<p>loading...</p>}><ProductView id={id} /></Suspense>
      </ErrorBoundary>
    </div>
  );
}

// Visible text only: React hides the old content with display:none while a fallback is shown
const visible = (node: Node): string =>
  node.nodeType === 3 ? node.textContent ?? ''
    : (node as HTMLElement).style?.display === 'none' ? ''
    : [...node.childNodes].map(visible).join('');
const screenText = () => visible(document.body).replace('next', '').trim();
const click = () => (document.querySelector('button') as HTMLButtonElement).click();

async function demo(withTransition: boolean) {
  cache.clear();
  const container = document.body.appendChild(document.createElement('div'));
  const root = createRoot(container);
  root.render(<App withTransition={withTransition} />);
  console.log(`transition=${withTransition}`);
  await sleep(10);   console.log('  start:        ', screenText());
  await sleep(450);  console.log('  loaded:       ', screenText());
  click();
  await sleep(10);   console.log('  after click:  ', screenText());
  await sleep(450);  console.log('  later:        ', screenText());
  click();
  await sleep(450);  console.log('  after failure:', screenText());
  root.unmount();
  container.remove();
}

const noise = console.error; console.error = () => {};      // React logs the caught error; keep the output short
await demo(false);
await demo(true);
console.error = noise;
```

```text
transition=false
  start:         loading...
  loaded:        Product 1
  after click:   loading...
  later:         Product 2
  after failure: product 3 is gone
transition=true
  start:         loading...
  loaded:        Product 1
  after click:   (updating)Product 1
  later:         Product 2
  after failure: product 3 is gone
```

### Walkthrough

- `use(getProduct(id))` reads the promise right during render. While it is pending the component “suspends” and the nearest `Suspense` shows the `loading...` fallback. The promise must be the same on every render so it lies in a cache by `id`: a new promise on each call would start the load again.
- Without a transition a click on `next` replaces the product with the fallback at once: the content disappears and flickers. With `startTransition` (`useTransition`) the update runs at low priority: React keeps the previous screen “Product 1” and shows the `(updating)` flag until the new one is ready and then swaps it (“Product 2”) without a fallback.
- Product 3 failed: the promise is rejected, `use` throws it during render and the error boundary shows an `alert`. Without a boundary loading errors would bring down the whole tree.
- A `Suspense` boundary replaces everything inside it so it is placed around the part that may wait and not around the whole page. `Suspense` does not notice loading in an effect: a supported integration (`use`, `lazy`, libraries, frameworks) is needed.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| split code by pages | `lazy` + `Suspense` | one big bundle |
| wait for data in part of a page | `Suspense` + `use` or a library ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) | your own “loading” state in each component |
| switching tabs, filters without flicker | `useTransition` | an urgent update |
| a heavy list reacts to input | `useDeferredValue` | blocking input |
| loading errors | an error boundary | `try/catch` around JSX (does not work) |
| data and a page from the server | server components ([module 14](../14-server-rendering/basics.en.md)) | client loading in an effect |

Comparison with analogues: `Suspense` removes “loading/error” code from each component and moves it to boundaries; the price is discipline with a promise cache that libraries and frameworks usually take on. The old approach (`isLoading` in state) is simpler for one request but multiplies across an application. Transitions resemble debounce in postponing heavy work but do not drop values. More in the [advanced theory](advanced.en.md); JavaScript asynchrony is in [promises](../../../javascript/modules/12-promises-and-async-await/basics.en.md).

## Try it yourself

1. What does the scenario show if `getProduct` creates a new promise on every call?
2. Why can an error boundary not be replaced by `try/catch` in a component?
3. What changes if `Suspense` wraps the whole page together with the title?

<details>
<summary>Answers</summary>

1. Every render gets a new promise and the component suspends again and again: the page never loads (endless waiting). The promise must be cached.
2. The error is thrown while a child component renders and not in the code that called it: `try/catch` in the parent does not see it. A boundary is defined by a class (`getDerivedStateFromError`) or taken from a library.
3. While one fragment loads the whole page is replaced by the fallback including the title and navigation: boundaries go around separate parts.

</details>

## Beginner mistakes

- ❌ One boundary around the whole application → ✅ boundaries around sections.
- ❌ Fetching in an effect and expecting `Suspense` → ✅ it does not notice.
- ❌ No error boundary next to loading → ✅ add one: loading can fail.

## Summary

- `Suspense` shows a fallback while a subtree waits for data or code (`lazy`, `use`).
- `use(promise)` reads a promise during render; the promise must be stable (a cache) or loading loops.
- An error boundary (a class with `getDerivedStateFromError`) catches render and loading errors.
- `useTransition` marks an update non-urgent: the old screen stays until the new one is ready.
- Boundaries go around parts of a page; `Suspense` does not see loading in an effect.

**Next:** how to send data and show the waiting for sending — actions and forms — in [module 13](../13-actions/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: Suspense](https://react.dev/reference/react/Suspense)
- [React: useTransition](https://react.dev/reference/react/useTransition)
- [React: useDeferredValue](https://react.dev/reference/react/useDeferredValue)
- [React: use](https://react.dev/reference/react/use)
- [React: error boundaries](https://react.dev/reference/react/Component)
