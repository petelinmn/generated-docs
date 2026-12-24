---
title: "Custom hooks: basics"
lang: en
track: react
kind: module
doc: basics
slug: 09-custom-hooks
part: 2
tags: [react, custom-hooks, hooks, use-sync-external-store, reuse]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Custom hooks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [effects](../06-effects/overview.en.md) · **Time:** ~1.5 h

## What this module is about

By [module 08](../08-context-and-reducers/basics.en.md) components have accumulated repeated pieces: reading from `localStorage`, waiting for a pause, subscribing to an event. Copying them into every component means copying bugs. By the end of the module the reader can:

- extract logic with state and effects into a custom hook;
- follow the rules of hooks and understand what causes them;
- tell shared code from shared state.

## The model: a tool, not a warehouse

A hook is a portable tool: it is taken in any component and for each owner it works with their own materials. A **custom hook** is a function named `useSomething` that calls other hooks (`useState`, `useEffect`) inside and returns a result. React stores hook state in a list by call order in a component so the order and number of calls must not change between renders: hence the rules (top level, not in conditions and loops). A hook shares **logic** but not state: two components with one hook get independent copies.

```mermaid
flowchart TD
  A["SearchBox"] --> H1["useLocalStorage → useState, useEffect"]
  A --> H2["useDebouncedValue → useState, useEffect"]
  B["another component"] --> H1
  H1 -.->|"own state per call"| S1["state of SearchBox"]
```

## A first custom hook

```tsx
export function useToggle(initial = false) {
  const [on, setOn] = useState(initial);
  const toggle = useCallback(() => setOn(v => !v), []);
  return [on, toggle] as const;
}
```

`as const` keeps the tuple type, so the caller can destructure with correct types.

## Each call is separate

```tsx
function Two({ id }: { id: string }) {
  const [on, toggle] = useToggle();
  return <button id={id} onClick={toggle}>{String(on)}</button>;
}
// <Two id="a" /><Two id="b" />, click a:  true false
```

## The rules

- Call hooks at the top level: not in conditions, loops, nested functions or `try` blocks, and not after an early return.
- Call them only from components or other hooks.
- Name a hook `use` plus a capital letter, so that people and the linter recognise it.

## A scenario: a search that remembers the last query

Two repeated tasks — storing a value in `localStorage` and waiting for a pause in input — are extracted into hooks and assembled in a search component ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { useEffect, useState } from 'react';
import { act, fireEvent, render, screen } from '@testing-library/react';

// A hook = a function that calls other hooks. It returns what the component needs.
function useLocalStorage(key: string, initial: string) {
  const [value, setValue] = useState(() => window.localStorage.getItem(key) ?? initial);   // lazy init: read once
  useEffect(() => {
    window.localStorage.setItem(key, value);                                                 // sync after each change
  }, [key, value]);
  return [value, setValue] as const;
}

function useDebouncedValue<T>(value: T, delayMs: number): T {
  const [debounced, setDebounced] = useState(value);
  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delayMs);
    return () => clearTimeout(id);                                                           // a new value restarts the wait
  }, [value, delayMs]);
  return debounced;
}

function SearchBox({ name }: { name: string }) {
  const [query, setQuery] = useLocalStorage('last-query', '');
  const settled = useDebouncedValue(query, 30);
  return (
    <div>
      <input aria-label={name} value={query} onChange={(e) => setQuery(e.target.value)} />
      <p data-testid={`${name}-settled`}>{settled}</p>
    </div>
  );
}

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));
const settled = (name: string) => screen.getByTestId(`${name}-settled`).textContent;

const first = render(<SearchBox name="box" />);
for (const text of ['n', 'no', 'note']) fireEvent.change(screen.getByLabelText('box'), { target: { value: text } });
console.log('right after typing, settled =', JSON.stringify(settled('box')));
await act(async () => { await sleep(60); });
console.log('after the pause, settled =', JSON.stringify(settled('box')));
console.log('localStorage:', window.localStorage.getItem('last-query'));
first.unmount();

render(<SearchBox name="again" />);                         // a new mount reads the saved value
console.log('after a new mount the field holds:', (screen.getByLabelText('again') as HTMLInputElement).value);
```

```text
right after typing, settled = ""
after the pause, settled = "note"
localStorage: note
after a new mount the field holds: note
```

### Walkthrough

- A hook is an ordinary function that calls other hooks. It returns what the component needs: a pair `[value, setValue]` (with `as const` to keep the tuple type) or a value. Each hook call in a component creates its own state: it does not become shared between two components.
- `useLocalStorage` reads storage **once** (lazy initialisation `useState(() => …)`) and the effect writes the value after each change. So the new mount “`again`” got `note` at once.
- `useDebouncedValue` waits for a pause: right after typing “settled” is empty and after 60 ms the field holds `note`. The effect cleanup cancels the previous timer so three quick keystrokes give one update.
- Hooks are called at the top level of a component or another hook in the same order on every render: otherwise React confuses the states. A name with the `use` prefix lets the linter check these rules.
- Hooks share **logic**, not **state**.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| logic with state or an effect repeats in several components | a custom hook | copying code |
| a pure helper function without hooks | an ordinary function (`formatPrice`) | a hook with the `use` prefix |
| shared state is needed by several components | lifting state, context, a store ([Zustand](../../libraries/zustand/overview.en.md)) | a hook (each has its own state) |
| a subscription to an external source (window size, online status) | a hook on `useSyncExternalStore` | `useEffect` + `useState` by hand |
| data loading | a library hook ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) | a custom `useFetch` without caching and cancellation |

Comparison with analogues: Hooks replaced mixins and higher-order components (HOC): logic is reused without wrappers in the tree. In Angular the analogues are services and dependency injection ([Angular](../../../angular/overview.en.md)); in Vue composable functions. Custom hooks are worth creating when logic has repeated and not in advance. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if `useLocalStorage` is called inside an `if`?
2. How does the output change if `return () => clearTimeout(id)` is removed from `useDebouncedValue`?
3. Will two `<SearchBox>` components on one page see the same `query`?

<details>
<summary>Answers</summary>

1. The order of hooks changes between renders and React confuses the states or throws an error; the rules of hooks require calling at the top level. The condition must go inside the hook.
2. The timer of each input fires: the component gets three updates (`n`, `no`, `note`) instead of one. The end result is the same but there are extra renders; with different delays a stale value could arrive last.
3. No: each component has its own `query` state. But they write to one `localStorage` key so at the next mount they see what the last one saved.

</details>

## Beginner mistakes

- ❌ Expecting two components to share a hook's state → ✅ lift it up or use a store.
- ❌ A helper without hooks named `useFormat` → ✅ `format`.
- ❌ A hook called inside an event handler → ✅ call it in the component and use its result in the handler.

## Summary

- A custom hook is a function with the `use` prefix that calls other hooks; it extracts logic with state and effects.
- Hooks are called at the top level of a component or hook in the same order on every render.
- Each hook call creates its own state: logic is shared and not data.
- Lazy initialisation `useState(() => …)` runs once; an effect with cleanup manages external resources.
- A pure function without hooks stays an ordinary function.

**Next:** how to test components and hooks automatically — in [module 10](../10-testing/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: reusing logic with custom hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [React: rules of Hooks](https://react.dev/reference/rules/rules-of-hooks)
- [React: useSyncExternalStore](https://react.dev/reference/react/useSyncExternalStore)
