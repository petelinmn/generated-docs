---
title: "Rendering performance: basics"
lang: en
track: react
kind: module
doc: basics
slug: 11-performance
part: 3
tags: [react, performance, memoization, react-compiler, profiling]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Rendering performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [props and composition](../02-props-and-composition/overview.en.md), [state](../03-state-and-events/overview.en.md) · **Time:** ~2 h

## What this module is about

The interface from the previous modules works while it is small. As data grows it seems that “React is slow” although more often it does extra work that can be avoided. By the end of the module the reader can:

- explain why a component renders and count renders;
- move state down and pass ready elements through `children` so expensive components are not called in vain;
- apply `memo`, `useMemo` and `useCallback` where measurements showed benefit.

## The model: recalculating blueprints

Rendering is calling a component function and not updating the DOM. React calls a component if its state changed, its parent rendered or a context it reads changed; the DOM then changes only where the result differs but **the functions themselves** have already run. If a component is expensive (a big table, heavy calculation) extra calls are noticeable. There are three ways to reduce work: make sure the component is not called (state closer to where it is used, `children`), skip it when props are equal (`memo`) and not recompute results (`useMemo`).

```mermaid
flowchart TD
  T["state changes in Parent"] --> P["Parent renders"]
  P --> C1["Child A renders"]
  P --> C2["Child B renders"]
  C2 -.-> M["memo: skip if props are equal"]
```

## Why a component renders

- its state changed;
- its parent rendered;
- a context it reads changed.

Rendering means calling the function. The DOM changes only where the result differs, but the function and its children still run.

## Move state down

```tsx
// state at the top: typing re-renders Expensive
function Up() {
  const [t, setT] = useState('');
  return <><button onClick={() => setT(t + 'x')}>{t}</button><Expensive /></>;
}

// state moved into the field: Expensive is not rendered again
function Field() {
  const [t, setT] = useState('');
  return <button onClick={() => setT(t + 'x')}>{t}</button>;
}
function Down() { return <><Field /><Expensive /></>; }
```

After one click in `Up`, `Expensive` runs once more; in `Down` it does not run at all.

## Pass elements instead of creating them

A wrapper with state that receives `children` does not re-render them: see [composition](../02-props-and-composition/advanced.en.md).

## A scenario: counting extra renders

An “expensive” component counts its calls. Five layouts of state show when it is called an extra time ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { memo, useMemo, useState, type ReactNode } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

const renders: Record<string, number> = {};
const count = (name: string) => { renders[name] = (renders[name] ?? 0) + 1; };

function Expensive() {                      // imagine a big table here
  count('Expensive');
  return <p>big table</p>;
}
const MemoExpensive = memo(function MemoExpensive({ rows }: { rows: number[] }) {
  count('MemoExpensive');
  return <p>{rows.length} rows</p>;
});

// 1. The state is at the top: typing re-renders everything below it
function Up() {
  const [text, setText] = useState('');
  return <div><button onClick={() => setText(text + 'x')}>up</button>{text}<Expensive /></div>;
}

// 2. The state is moved down into its own component
function Field() {
  const [text, setText] = useState('');
  return <div><button onClick={() => setText(text + 'x')}>down</button>{text}</div>;
}
function Down() { return <><Field /><Expensive /></>; }

// 3. children: a wrapper with state does not re-render the elements passed in from outside
function Counter({ children }: { children: ReactNode }) {
  const [n, setN] = useState(0);
  return <div><button onClick={() => setN(n + 1)}>wrapper {n}</button>{children}</div>;
}

// 4. memo skips a component when props are equal; a new array literal breaks it, useMemo fixes it
function Parent({ stable }: { stable: boolean }) {
  const [n, setN] = useState(0);
  const memoRows = useMemo(() => [1, 2, 3], []);
  return <div><button onClick={() => setN(n + 1)}>{stable ? 'stable' : 'literal'}</button><MemoExpensive rows={stable ? memoRows : [1, 2, 3]} /></div>;
}

function clicks(label: string, ui: ReactNode, button: string, times = 3) {
  Object.keys(renders).forEach((k) => delete renders[k]);
  const { unmount } = render(ui);
  const before = renders.Expensive ?? renders.MemoExpensive ?? 0;
  for (let i = 0; i < times; i++) fireEvent.click(screen.getByText(new RegExp(button)));
  const after = renders.Expensive ?? renders.MemoExpensive ?? 0;
  console.log(`${label.padEnd(24)} expensive component rendered ${after - before} extra time(s) after ${times} clicks`);
  unmount();
}

clicks('1. state at the top', <Up />, 'up');
clicks('2. state moved down', <Down />, 'down');
clicks('3. children passed in', <Counter><Expensive /></Counter>, 'wrapper');
clicks('4. memo + new literal', <Parent stable={false} />, 'literal');
clicks('4. memo + useMemo', <Parent stable />, 'stable');
```

```text
1. state at the top      expensive component rendered 3 extra time(s) after 3 clicks
2. state moved down      expensive component rendered 0 extra time(s) after 3 clicks
3. children passed in    expensive component rendered 0 extra time(s) after 3 clicks
4. memo + new literal    expensive component rendered 3 extra time(s) after 3 clicks
4. memo + useMemo        expensive component rendered 0 extra time(s) after 3 clicks
```

### Walkthrough

- Variant 1: the `text` state is in `Up` so on every click `Up` renders again and `Expensive` with it: three clicks — three extra calls. When a parent renders so do all its children even if their data did not change.
- Variant 2: the state is moved into `Field`. Clicks re-render only `Field` and `Expensive` is untouched: zero extra calls. This is the cheapest and most reliable technique and needs no caching.
- Variant 3: `Counter` with state receives `<Expensive />` as `children`. The element is created outside in the parent and does not change when `Counter` re-renders: React skips it.
- Variant 4: `memo` skips a component if props are equal by reference. With a new literal `[1, 2, 3]` on every render the reference is new and `memo` does not help (three calls); `useMemo` keeps one reference and there are no extra calls.
- First measure (React DevTools Profiler) and move state down; `memo`, `useMemo` and `useCallback` come after measuring. In projects with React Compiler the compiler adds many such calls itself.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an expensive component re-renders on input in a neighbouring field | move state down | `memo` on every component |
| a wrapper with state over heavy content | pass the content through `children` | nest the content inside the wrapper |
| a component gets the same props and the parent often renders | `memo` + stable props | `memo` with new objects in props |
| a heavy calculation over unchanged data | `useMemo` | recomputing on every render |
| a long list (thousands of rows) | virtualisation (`react-window`) | `memo` on rows |
| slow because of the network | caching and requests ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) | render optimisation |

Comparison with analogues: Manual `memo`/`useMemo`/`useCallback` are easy to forget or place wrongly; React Compiler (a separate build tool) adds them automatically when the purity rules are followed. Other libraries (Solid, Svelte, Vue with reactivity) update only what changed and do not re-call components. Measuring is done with React DevTools Profiler and `<Profiler>`; general JavaScript techniques are in [performance and memory](../../../javascript/modules/19-performance-and-memory/basics.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does variant 1 show if `Expensive` is wrapped in `memo`?
2. Why does `memo` not help if a new object literal is passed in a prop?
3. What should be done before adding `useMemo`?

<details>
<summary>Answers</summary>

1. Zero extra calls: `Expensive` has no props, they are equal on every render and `memo` skips the component. If props changed, moving state would help.
2. `memo` compares props by reference (`Object.is`). A new literal `{}`/`[]` is a new reference on every render which means “props changed”.
3. Measure: find the slow interaction in the Profiler and make sure the cause is extra renders and not the network or a complex calculation.

</details>

## Beginner mistakes

- ❌ Optimising without measuring → ✅ find the slow interaction first.
- ❌ All state in the top component → ✅ keep it where it is used.
- ❌ Thinking that a render always changes the DOM.

## Summary

- A component renders when its state changes, its parent renders or a context it reads changes; rendering is a function call and not a DOM change.
- The cheapest technique is to keep state close to where it is used.
- Elements passed through `children` are not re-called when a wrapper re-renders.
- `memo`, `useMemo` and `useCallback` work only with stable references; measure first and optimise after.
- React Compiler can add memoisation automatically.

**Next:** how to postpone urgent work and not block input during heavy updates — in [module 12](../12-concurrent-features/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: memo](https://react.dev/reference/react/memo)
- [React: useMemo](https://react.dev/reference/react/useMemo)
- [React: useCallback](https://react.dev/reference/react/useCallback)
- [React Compiler: introduction](https://react.dev/learn/react-compiler/introduction)
