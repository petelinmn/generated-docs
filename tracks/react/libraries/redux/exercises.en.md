---
title: "Exercises: Redux Toolkit"
lang: en
track: react
kind: library
doc: exercises
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Exercises: Redux Toolkit

🌐 [Русский](exercises.ru.md) · **English**

> Check solutions with `console.log` on the store, without UI.

## 1. 🟢 A counter with a step

**Task:** a slice with a value and an `addedBy(n)` action.

<details><summary>Solution</summary>

```ts
import { configureStore, createSlice, type PayloadAction } from '@reduxjs/toolkit';

const counter = createSlice({
  name: 'counter',
  initialState: { value: 0 },
  reducers: { addedBy(s, a: PayloadAction<number>) { s.value += a.payload; } },
});
const store = configureStore({ reducer: counter.reducer });
store.dispatch(counter.actions.addedBy(5));
console.log(store.getState().value);
```

</details>

## 2. 🟡 A memoized cart total

**Task:** a total selector that recomputes only when items change.

<details><summary>Solution</summary>

```ts
import { createSelector } from '@reduxjs/toolkit';

const state = { items: [{ price: 2, qty: 3 }], theme: 'dark' };
const selectTotal = createSelector(
  [(s: typeof state) => s.items],
  (items) => items.reduce((sum, i) => sum + i.price * i.qty, 0),
);
console.log(selectTotal(state), selectTotal({ ...state, theme: 'light' }), selectTotal.recomputations());
```

Output `6 6 1`: changing the theme did not touch `items`.

</details>

## 3. 🔴 Cancel a stale search

**Task:** a new search request cancels the previous one.

<details><summary>Solution</summary>

```ts
import { configureStore, createListenerMiddleware, createSlice, type PayloadAction } from '@reduxjs/toolkit';

const search = createSlice({
  name: 'search',
  initialState: { query: '', result: '' },
  reducers: {
    typed(s, a: PayloadAction<string>) { s.query = a.payload; },
    found(s, a: PayloadAction<string>) { s.result = a.payload; },
  },
});
const listener = createListenerMiddleware();
listener.startListening({
  actionCreator: search.actions.typed,
  effect: async (action, api) => {
    api.cancelActiveListeners();
    await api.delay(20);
    api.dispatch(search.actions.found('result for ' + action.payload));
  },
});
const store = configureStore({ reducer: search.reducer, middleware: (g) => g().prepend(listener.middleware) });
store.dispatch(search.actions.typed('re'));
store.dispatch(search.actions.typed('react'));
setTimeout(() => console.log(store.getState().result), 60);
```

It prints `result for react`: the first effect was cancelled during `delay`.

</details>
