---
title: "Effects: basics"
lang: en
track: react
kind: module
doc: basics
slug: 06-effects
part: 2
tags: [react, effects, use-effect, hooks, cleanup]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Effects: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state and events](../03-state-and-events/overview.en.md) · **Time:** ~2 h

## What this module is about

The components from [module 03](../03-state-and-events/basics.en.md) and [module 05](../05-forms/basics.en.md) reacted to user events. But a page also needs things not caused by a click: load data on opening, subscribe to a socket, start a timer. These are side effects. By the end of the module the reader can:

- write an effect with `setup`, `cleanup` and a dependency array;
- explain when an effect runs and protect against a race of answers;
- read the double run in `StrictMode` and understand that an effect is not always needed.

## The model: synchronising with the outside world

A component describes the screen and an effect describes **synchronising** this screen with something outside React: a server, a timer, a DOM API, a socket. An effect has three parts: `setup` (start synchronisation), `cleanup` (stop it) and dependencies (when to start over). React runs an effect after the screen is shown (after commit) and only in the browser. When dependencies change it calls cleanup with the **previous** values and then setup with the new ones. An effect is for connecting to the outside world; it is not needed for calculations and for reacting to a click.

```mermaid
sequenceDiagram
  participant R as React
  participant E as Effect
  R->>E: setup(id=1)
  Note over R,E: id changes to 2
  R->>E: cleanup (old closure, id=1)
  R->>E: setup(id=2)
  Note over R,E: component removed
  R->>E: cleanup (id=2)
```

## Three parts of an effect

```tsx
useEffect(() => {
  const connection = createConnection(room);
  connection.connect();
  return () => connection.disconnect();      // cleanup
}, [room]);                                   // run again when room changes
```

| Part | Meaning |
|---|---|
| setup | what to start |
| cleanup | how to stop it |
| dependencies | when to start over |

The effect runs after the commit, on the client only: it does not run during server rendering.

## Dependencies

| Written | Runs |
|---|---|
| no array | after every commit |
| `[]` | after the first one |
| `[a, b]` | when `a` or `b` differs (`Object.is`) |

Every value from the component that the effect reads belongs in the array.

## Cleanup

Before the effect runs again React calls the previous cleanup with the old values; it also calls it when the component is removed.

## Development double run

```text
<StrictMode> in development, an effect with [] that connects and disconnects:
connect | disconnect | connect
```

It checks that cleanup really undoes the setup. Do not suppress it: fix the cleanup.

## A scenario: loading a product card and a race of answers

A product page loads data when the `id` changes. The user quickly switched from product 1 (answers in 40 ms) to product 2 (5 ms): the answer for the first arrives after the second. The code runs in `StrictMode` without protection and with protection by an `ignore` flag ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { StrictMode, useEffect, useState } from 'react';
import { act, render, screen } from '@testing-library/react';

const log: string[] = [];
const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// A fake API: product 1 answers slowly, product 2 quickly
async function fetchProduct(id: number): Promise<string> {
  await sleep(id === 1 ? 40 : 5);
  return `product ${id}`;
}

function Product({ id, guarded }: { id: number; guarded: boolean }) {
  const [title, setTitle] = useState('loading...');

  useEffect(() => {
    let ignore = false;                       // set by the cleanup of THIS effect run
    log.push(`start ${id}`);
    fetchProduct(id).then((result) => {
      if (!guarded || !ignore) setTitle(result);
    });
    return () => {
      ignore = true;
      log.push(`cleanup ${id}`);
    };
  }, [id]);                                   // run again when id changes

  return <h1>{title}</h1>;
}

async function run(guarded: boolean) {
  log.length = 0;
  const ui = render(<StrictMode><Product id={1} guarded={guarded} /></StrictMode>);
  ui.rerender(<StrictMode><Product id={2} guarded={guarded} /></StrictMode>);   // the user switched quickly
  await act(async () => { await sleep(80); });
  console.log(`guarded=${guarded}: screen shows "${screen.getByRole('heading').textContent}"`);
  console.log('  effect log:', log.join(', '));
  ui.unmount();
}

await run(false);
await run(true);
```

```text
guarded=false: screen shows "product 1"
  effect log: start 1, cleanup 1, start 1, cleanup 1, start 2
guarded=true: screen shows "product 2"
  effect log: start 1, cleanup 1, start 1, cleanup 1, start 2
```

### Walkthrough

- Without protection the screen stayed at “product 1”: the stale answer arrived last and overwrote the fresh one. That is a race. The effect started for `id=2` but nobody cancelled the request for `id=1`.
- Cleanup is a function React calls before the next run of the effect: it sets `ignore = true` in the closure of **that** run. When the slow answer for `id=1` arrives it sees its own `ignore` and is ignored; the screen keeps “product 2”.
- The log shows the development double run: `start 1, cleanup 1, start 1`. `StrictMode` deliberately runs and cleans up an effect on mount to show that cleanup fully undoes setup. Then the `id` change gives `cleanup 1, start 2`. There is no double run in production.
- The dependency array `[id]` restarts the effect when `id` changes; a value the effect reads must be in it.
- Data loading is usually left to a library ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) or a framework: they solve races, caching and retries.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a subscription to a socket, a timer, a `window` handler | `useEffect` with cleanup | code in the component body |
| data loading in a small app | `useEffect` with an `ignore` flag or `AbortController` | an effect without race protection |
| data loading in a large app | a library ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) or a framework | manual effects |
| computing a value from props and state | a calculation during render | an effect + `setState` (an extra render) |
| reaction to a click (submit, analytics) | an event handler | an effect depending on state |
| measuring the DOM before showing | `useLayoutEffect` ([module 07](../07-refs-and-dom/basics.en.md)) | `useEffect` (flicker) |

Comparison with analogues: An effect resembles `componentDidMount`/`componentDidUpdate`/`componentWillUnmount` of classes but describes not a lifecycle moment but synchronisation: “while `id` is this, the connection is this”. In Angular the analogues are `ngOnInit`/`ngOnDestroy` and `effect` ([Angular](../../../angular/overview.en.md)); subscriptions and cancellation resemble [RxJS](../../../rxjs/modules/01-observables-and-subscriptions/basics.en.md) with `unsubscribe`. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the first run of the scenario show if `id` is removed from the dependency array (`[]`)?
2. What happens with an effect without a dependency array that calls `setTitle`?
3. Why should the double run in `StrictMode` not be “fixed” with a flag?

<details>
<summary>Answers</summary>

1. The effect runs once on mount and does not react to the `id` change: the screen stays at “product 1” (a linter points out that `id` is missing).
2. The effect runs after every render, `setTitle` with a new value triggers a new render and the cycle repeats forever.
3. The double run checks that cleanup undoes setup; an “already ran” flag hides a bug that shows up on a quick `id` change or in future React versions.

</details>

## Beginner mistakes

- ❌ A subscription without cleanup → ✅ return a function that unsubscribes.
- ❌ Leaving a used value out of the array → ✅ include it, or remove the need for it.
- ❌ `useEffect(async () => ...)` → ✅ declare an async function inside and call it.
- ❌ Fighting the double run with a flag → ✅ make setup and cleanup symmetrical.

## Summary

- An effect synchronises a component with the outside world: `setup`, `cleanup` and dependencies.
- It runs after commit and only in the browser; when dependencies change the cleanup of the previous run is called first.
- A race of answers is prevented by an `ignore` flag in cleanup (or an `AbortController`).
- All values from the component that the effect reads must be in the dependency array.
- Effects are not needed for calculations and click reactions; the double run in `StrictMode` is a check of cleanup.

**Next:** how to reach a DOM element (focus, measurements) and store a value outside rendering — in [module 07](../07-refs-and-dom/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: useEffect](https://react.dev/reference/react/useEffect)
- [React: you might not need an effect](https://react.dev/learn/you-might-not-need-an-effect)
- [React: useLayoutEffect](https://react.dev/reference/react/useLayoutEffect)
