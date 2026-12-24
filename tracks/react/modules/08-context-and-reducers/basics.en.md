---
title: "Context and reducers: basics"
lang: en
track: react
kind: module
doc: basics
slug: 08-context-and-reducers
part: 2
tags: [react, context, use-reducer, state-management, hooks]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Context and reducers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state and events](../03-state-and-events/overview.en.md) · **Time:** ~2 h

## What this module is about

State from [module 03](../03-state-and-events/basics.en.md) suits one component or a pair of neighbours well. An online shop's cart is needed by a badge, a list and a checkout page at once and there are many rules for changing it. By the end of the module the reader can:

- gather update logic into a reducer (`useReducer`) and send actions through `dispatch`;
- pass a value deep down the tree through context (`createContext`, `useContext`);
- wrap access in a custom hook that checks that a provider exists.

## The model: a till and a sign

A **reducer** is a till where the counting rules are written once: a customer (a component) says what they want (an `add` action) and the till by the rules issues a new receipt (a new state). A reducer is a pure function `(state, action) → new state`: no requests, timers or mutation of arguments. A **context** is a sign visible to the whole hall: a value placed by a provider can be read by any component inside it without passing through intermediate props. The combination “reducer + context” gives a small global store.

```mermaid
flowchart TD
  P["CartProvider: useReducer"] -->|"context: lines, dispatch"| B[Badge]
  P --> S[Shelf]
  P --> L[Lines]
  S -- "dispatch(add)" --> P
```

## useReducer

```tsx
type State = { count: number };
type Action = { type: 'inc' } | { type: 'add'; by: number };

function reducer(state: State, action: Action): State {
  switch (action.type) {
    case 'inc': return { count: state.count + 1 };
    case 'add': return { count: state.count + action.by };
  }
}

function Counter() {
  const [state, dispatch] = useReducer(reducer, { count: 0 });
  return <button onClick={() => dispatch({ type: 'inc' })}>{state.count}</button>;
}
```

`dispatch` sends an action; React calls the reducer with the current state and renders with the result. The union type of actions lets TypeScript check each branch.

```tsx
dispatch({ type: 'inc' }); dispatch({ type: 'inc' }); dispatch({ type: 'inc' });
console.log(state.count);   // 0: the current render still has the old state
// next screen: 3, one render
```

## Context

```tsx
const Theme = createContext('light');

function Label() {
  return <b>{useContext(Theme)}</b>;
}

<>
  <Label />
  <Theme value="dark">
    <Label />
    <Theme value="blue"><Label /></Theme>
  </Theme>
</>
// <b>light</b><b>dark</b><b>blue</b>
```

`createContext(default)` creates it, a provider sets the value for the subtree, `useContext` reads the closest one. Since React 19 the context itself is the provider (`<Theme value=...>`); `Theme.Provider` is the older form.

## A scenario: a cart with a reducer and context

Three components read the cart (a badge, a list, a shelf) and “lifting state” through intermediate props is inconvenient. The update logic is gathered in a reducer and access goes through context ([preparation](../02-props-and-composition/basics.en.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { createContext, useContext, useReducer, type Dispatch, type ReactNode } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

interface Line { sku: string; qty: number }
type Action =
  | { type: 'add'; sku: string }
  | { type: 'remove'; sku: string }
  | { type: 'clear' };

// The reducer is a pure function: (state, action) => new state
function cartReducer(lines: Line[], action: Action): Line[] {
  switch (action.type) {
    case 'add':
      return lines.some((l) => l.sku === action.sku)
        ? lines.map((l) => (l.sku === action.sku ? { ...l, qty: l.qty + 1 } : l))
        : [...lines, { sku: action.sku, qty: 1 }];
    case 'remove':
      return lines.filter((l) => l.sku !== action.sku);
    case 'clear':
      return [];
  }
}

const CartContext = createContext<{ lines: Line[]; dispatch: Dispatch<Action> } | null>(null);

function CartProvider({ children }: { children: ReactNode }) {
  const [lines, dispatch] = useReducer(cartReducer, []);
  return <CartContext value={{ lines, dispatch }}>{children}</CartContext>;
}

// A hook that fails loudly when the provider is missing, instead of silently using a default
function useCart() {
  const cart = useContext(CartContext);
  if (!cart) throw new Error('useCart must be used inside <CartProvider>');
  return cart;
}

function Badge() {
  const { lines } = useCart();
  return <span data-testid="badge">{lines.reduce((sum, l) => sum + l.qty, 0)}</span>;
}

function Shelf() {
  const { dispatch } = useCart();
  return (
    <div>
      {['pen', 'ruler'].map((sku) => <button key={sku} onClick={() => dispatch({ type: 'add', sku })}>add {sku}</button>)}
      <button onClick={() => dispatch({ type: 'clear' })}>clear</button>
    </div>
  );
}

function Lines() {
  const { lines } = useCart();
  return <p data-testid="lines">{lines.map((l) => `${l.sku} x${l.qty}`).join(', ') || 'empty'}</p>;
}

render(<CartProvider><Badge /><Shelf /><Lines /></CartProvider>);
const view = () => console.log(`badge=${screen.getByTestId('badge').textContent}, lines: ${screen.getByTestId('lines').textContent}`);
view();
for (const name of ['add pen', 'add pen', 'add ruler']) fireEvent.click(screen.getByText(name));
view();
fireEvent.click(screen.getByText('clear'));
view();

// Using the hook outside the provider
const spy = console.error; console.error = () => {};        // React logs the error; keep the output short
try { render(<Badge />); } catch (e) { console.log('without provider:', (e as Error).message); }
console.error = spy;
```

```text
badge=0, lines: empty
badge=3, lines: pen x2, ruler x1
badge=0, lines: empty
without provider: useCart must be used inside <CartProvider>
```

### Walkthrough

- The reducer `cartReducer` is a pure function “old state + action → new state”. All the rules for changing the cart are in one place and components only dispatch actions (`dispatch({ type: 'add', sku })`): they are easier to read and test than a scatter of `setState` calls.
- Three clicks (`pen`, `pen`, `ruler`) gave the state `pen x2, ruler x1` and the badge `3`: a repeated `add` increased `qty` of an existing line and did not add a duplicate. `clear` returned an empty cart.
- `CartProvider` puts `{ lines, dispatch }` into context and `useContext` in the `useCart` hook takes the closest value. The components `Badge`, `Shelf` and `Lines` receive no props and still see one cart.
- The `useCart` hook throws if there is no provider: without it a component would silently work with `null` or a default value. The output shows the error text when used outside a provider.
- All consumers of a context re-render on any change of its value: for large amounts of state a context is split or a library is used ([Zustand](../../libraries/zustand/overview.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| many related state transitions | `useReducer` | many `useState` |
| a value needed far down the tree (theme, user, language) | context | a chain of props through ten components |
| often changing large shared state | a library ([Zustand](../../libraries/zustand/overview.en.md), [Redux](../../libraries/redux/overview.en.md)) | one big context |
| a value needed by a neighbour | lifting state and props ([module 02](../02-props-and-composition/basics.en.md)) | context (excessive) |
| server data | a library ([TanStack Query](../../libraries/tanstack-query/overview.en.md)) | a reducer with requests |

Comparison with analogues: `useReducer` is close to Redux in meaning but local to a component; context is not a state manager but a way of **delivering** a value and any change of the value re-renders all consumers. In Angular services and dependency injection play the same role ([Angular](../../../angular/overview.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the scenario show if `l.qty += 1` mutates in place in `add` instead of `map`?
2. What does `useContext(CartContext)` return if there is no provider and `createContext(null)`?
3. Why is a server request not put into a reducer?

<details>
<summary>Answers</summary>

1. The reducer mutates the old state while React compares references: in development strict mode the reducer is called twice and `qty` grows by 2; skipped updates are also possible. A reducer must return new objects.
2. `null`: that is why the `useCart` hook checks this value and throws a clear error.
3. A reducer must be a pure function: React may call it again and a side effect would run twice. A request is made in a handler or an effect and the result is passed to the reducer as an action.

</details>

## Beginner mistakes

- ❌ Changing `state` inside the reducer → ✅ return a new object.
- ❌ A request or a timer inside the reducer → ✅ in the handler or an effect.
- ❌ Forgetting the provider and silently getting the default → ✅ a hook that checks.
- ❌ Context instead of a single prop → ✅ pass the prop.

## Summary

- `useReducer(reducer, initial)` gives state and `dispatch`; a reducer is a pure function returning a new state.
- Actions describe **what happened**; the rules of change are gathered in one place.
- Context (`createContext`, a provider, `useContext`) delivers a value deep down without a chain of props.
- Access is wrapped in a hook that throws if there is no provider.
- Any change of the context value re-renders all consumers; other solutions are used for frequent updates.

**Next:** how to move such logic into custom hooks and reuse it — in [module 09](../09-custom-hooks/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: useReducer](https://react.dev/reference/react/useReducer)
- [React: createContext](https://react.dev/reference/react/createContext)
- [React: useContext](https://react.dev/reference/react/useContext)
- [React: passing data deeply with context](https://react.dev/learn/passing-data-deeply-with-context)
