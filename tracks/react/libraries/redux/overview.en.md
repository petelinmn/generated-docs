---
title: "Redux Toolkit"
lang: en
track: react
kind: library
doc: overview
slug: redux
part: 2
levels: [1, 2, 3, 4]
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Redux keeps application state in one store and changes it only through actions and reducers. Redux Toolkit removes boilerplate, `react-redux` connects the store to components.

## Key ideas

- An action describes an event, a reducer computes the next state.
- Immer lets reducers be written in "mutating" style.
- `useSelector` re-renders only when the result changes.
- Derived data goes through `createSelector`.
- Async: `createAsyncThunk` or RTK Query.

## Minimal example

```ts
const counter = createSlice({ name: 'c', initialState: 0, reducers: { inc: (n) => n + 1 } });
const store = configureStore({ reducer: counter.reducer });
store.dispatch(counter.actions.inc());
```

## When to use and when not

- ✅ Complex shared client state where an action history and debugging matter.
- ❌ A couple of values, or server data only.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | slices, the store, React |
| [2. Advanced](advanced.en.md) | selectors, thunks, RTK Query |
| [3. Expert](expert.en.md) | reference, adapter, listener, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react redux level 5` |
| 6. Tests | not created yet — `/learn react redux level 6` |

## Related materials

- Prerequisites: [context and reducers](../../modules/08-context-and-reducers/overview.en.md)
- Alternatives: [MobX](../mobx/overview.en.md), [Zustand](../zustand/overview.en.md), [TanStack Query](../tanstack-query/overview.en.md)
