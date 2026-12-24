---
title: "State and events: basics"
lang: en
track: react
kind: module
doc: basics
slug: 03-state-and-events
part: 1
tags: [react, state, use-state, events, hooks]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# State and events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [props and composition](../02-props-and-composition/overview.en.md) · **Time:** ~2 h

## What this module is about

The components from [module 02](../02-props-and-composition/basics.en.md) showed data passed by a parent. An interface also needs its own memory: typed text, the number in a cart, an open menu. By the end of the module the reader can:

- store values between renders with `useState` and understand why an ordinary variable does not work;
- handle events: pass a function, stop propagation, cancel the browser default action;
- explain that state is a snapshot at the time of rendering and update it without mutation.

## The model: a notebook and photographs

A component is called anew on every render so ordinary variables in it are "forgotten". **State** is memory managed by React: it stores the value apart from function calls. Each render gets a **snapshot** of state like a photograph: within one render (and all its handlers) the value does not change. A setter call does not change the variable but queues a new render with a new snapshot. React merges several calls in a row into one render (**batching**). An **event** (a click, input) is a message from the browser: React calls the passed handler.

```mermaid
sequenceDiagram
  participant U as User
  participant H as Handler
  participant R as React
  U->>H: click
  H->>R: setCount(c => c + 1), three times
  R->>R: queue the updates
  R->>R: one render with the new snapshot
  R-->>U: the new screen
```

## Why a variable is not enough

```tsx
function Local() {
  let n = 0;
  return <button onClick={() => { n++; }}>{n}</button>;   // the screen stays 0
}
```

The variable is created anew on every render, and changing it does not make React render.

## useState

```tsx
function Counter() {
  const [n, setN] = useState(0);
  return <button onClick={() => setN(n + 1)}>{n}</button>;
}
```

`useState(0)` gives a pair: the value for this render and a setter. Calling the setter schedules a render in which the value is new. Each instance of a component has its own state. Hooks such as `useState` are called only at the top level of a component.

## Event handlers

Pass a function; do not call it.

```tsx
<button onClick={log.push('called during render')}>p</button>
// the function runs while rendering, and React reports:
// Expected `onClick` listener to be a function, instead got a value of `number` type.
```

An event travels from the target up to its ancestors (all React events propagate except `onScroll`). `stopPropagation` stops it, and `onClickCapture` runs on the way down.

```tsx
<div onClick={() => log.push('div')}>
  <button onClick={() => log.push('button')}>p</button>
  <button onClick={e => { e.stopPropagation(); log.push('stopped'); }}>s</button>
</div>
// click p, then s:  button,div,stopped

<div onClickCapture={() => log.push('capture div')}>
  <button onClick={() => log.push('button')}>p</button>
</div>
// click:  capture div,button
```

## A form

```tsx
function NameForm() {
  const [name, setName] = useState('');
  const [sent, setSent] = useState('');

  function submit(e: SubmitEvent<HTMLFormElement>) {   // SubmitEvent from 'react'
    e.preventDefault();                                // no page reload
    setSent(name);
  }

  return (
    <form onSubmit={submit}>
      <input value={name} onChange={e => setName(e.target.value)} />
      <button>ok</button>
      <p>{sent}</p>
    </form>
  );
}
```

`preventDefault` cancels the browser's own reaction. `value` together with `onChange` makes the input controlled by state.

## Beginner mistakes

- ❌ `onClick={save()}` → ✅ `onClick={save}`.
- ❌ A local variable for data on screen → ✅ state.
- ❌ Forgetting `preventDefault` on submit → ✅ the page reloads otherwise.
- ❌ Reading the new value right after setting it → ✅ compute it in a variable first.

## A scenario: a counter and a cart list

Two typical misconceptions about state: “`setCount(count + 1)` three times gives +3” and “an array can be changed in place”. The code runs with `jsdom` ([preparation](../02-props-and-composition/basics.en.md)); the `renders` array counts calls of the component function.

```tsx
import './setup';                       // jsdom, see module 02
import { useState } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

const renders: string[] = [];

function Cart() {
  const [count, setCount] = useState(0);
  const [items, setItems] = useState<string[]>([]);
  renders.push(`render count=${count} items=${items.length}`);

  function addThreeWrong() {
    // every call sees the same snapshot: count is 0 in all three
    setCount(count + 1);
    setCount(count + 1);
    setCount(count + 1);
  }
  function addThree() {
    // the updater receives the latest pending value
    setCount((c) => c + 1);
    setCount((c) => c + 1);
    setCount((c) => c + 1);
  }
  function addItemMutating() {
    items.push('pen');                 // same array: React sees no change
    setItems(items);
  }
  function addItem() {
    setItems([...items, 'pen']);       // a new array: React renders
  }

  return (
    <div>
      <output>{count}</output>
      <button onClick={addThreeWrong}>wrong +3</button>
      <button onClick={addThree}>+3</button>
      <button onClick={addItemMutating}>mutate</button>
      <button onClick={addItem}>add item</button>
      <ul>{items.map((item, i) => <li key={i}>{item}</li>)}</ul>
    </div>
  );
}

render(<Cart />);
const state = () => `count=${screen.getByRole('status').textContent}, list items=${document.querySelectorAll('li').length}`;
const click = (name: string) => { renders.length = 0; fireEvent.click(screen.getByText(name)); console.log(`${name.padEnd(9)} -> ${state()} | renders: ${renders.length}`); };

click('wrong +3');
click('+3');
click('mutate');       // the array changed but the screen did not
click('add item');     // the screen shows the earlier mutation too
```

```text
wrong +3  -> count=1, list items=0 | renders: 1
+3        -> count=4, list items=0 | renders: 1
mutate    -> count=4, list items=0 | renders: 1
add item  -> count=4, list items=2 | renders: 1
```

### Walkthrough

- **State is a snapshot.** In the `addThreeWrong` handler the variable `count` is 0 in all three calls so `setCount(count + 1)` sets 1 three times: the counter grew by 1. The callback `setCount((c) => c + 1)` receives the latest value from the queue and three calls gave +3 (1 → 4).
- Three setter calls in one handler lead to **one** render (batching): `renders: 1`.
- `items.push('pen')` changes the array in place and `setItems(items)` passes the same reference: React compares values by reference and decides nothing changed. It called the component function once but the screen (the `li` list) stayed empty. Meanwhile the state is already corrupted: the next `setItems([...items, 'pen'])` copied the array with the "extra" element and the screen shows two.
- The rule: state is not mutated but replaced with a new value (a new array, a new object).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a value shown on screen that changes | `useState` | an ordinary variable, an object field |
| a value derived from other data (a sum, a filter) | compute during render | a separate state (gets out of sync) |
| a value that does not affect the screen (a timer, the previous one) | `useRef` ([module 07](../07-refs-and-dom/basics.en.md)) | `useState` (extra renders) |
| many related transitions | `useReducer` ([module 08](../08-context-and-reducers/basics.en.md)) | many `useState` |
| state needed by many components | lifting state, context, a library | copies in each |

Comparison with analogues: `useState` is simpler than `useReducer` while the update logic is short. State in a component is local and is reset when the component is removed; server state (API data) is better kept in dedicated libraries ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) and shared client state in [Zustand](../../libraries/zustand/overview.en.md) or [Redux](../../libraries/redux/overview.en.md). DOM event handlers work differently: React uses its own "synthetic" events and delegation ([JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.en.md)).

## Try it yourself

1. What does the counter show after `addThree` if it is called twice in a row (two clicks)?
2. Why does `onClick={addThree()}` break the component?
3. How to replace only `qty` in an object state `{ name, qty }` without losing `name`?

<details>
<summary>Answers</summary>

1. Six: each click queues three updater functions and they apply to the latest value (0 → 3 → 6).
2. The function is called during rendering and not on a click; it queues an update at once and starts a new render so a loop appears ("Too many re-renders"). The function itself must be passed: `onClick={addThree}`.
3. Copy the object: `setItem({ ...item, qty: item.qty + 1 })`; `item.qty` must not be changed in place.

</details>

## Summary

- An ordinary variable does not survive a render; values that affect the screen are stored in `useState`.
- State is a snapshot: within one render the value does not change and a setter queues the next render.
- For an update based on the previous value use a function `setX((x) => …)`.
- State is replaced with a new value (copies of arrays and objects) and not changed in place.
- A function and not its call is passed to a handler; `preventDefault` cancels the browser action and `stopPropagation` stops bubbling.

**Next:** how to render lists so that React does not confuse elements — in [module 04](../04-lists-and-keys/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: useState](https://react.dev/reference/react/useState)
- [React: responding to events](https://react.dev/learn/responding-to-events)
- [React: state as a snapshot](https://react.dev/learn/state-as-a-snapshot)
- [React: preserving and resetting state](https://react.dev/learn/preserving-and-resetting-state)
