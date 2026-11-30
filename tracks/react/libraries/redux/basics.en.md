---
title: "Redux Toolkit: basics"
lang: en
track: react
kind: library
doc: basics
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state](../../modules/03-state-and-events/basics.en.md), [context and reducers](../../modules/08-context-and-reducers/basics.en.md) · **Time:** ~3 h

## Why it matters

When distant parts of an application need the same state and change it in many ways, it helps to keep it in one store outside components. Redux enforces a strict flow: a component dispatches an **action**, a **reducer** computes the next state, subscribers receive it. Redux Toolkit (RTK) is the recommended way to write Redux, and `react-redux` connects it to React.

```mermaid
flowchart LR
  C["component"] -- dispatch(action) --> S["store"]
  S --> R["reducer"]
  R --> S
  S -- useSelector --> C
```

## Install and the first slice

```bash
npm install @reduxjs/toolkit react-redux
```

A slice bundles a piece of state, its reducers and action creators:

```ts
import { configureStore, createSlice, type PayloadAction } from '@reduxjs/toolkit';

const todos = createSlice({
  name: 'todos',
  initialState: [] as { id: number; title: string; done: boolean }[],
  reducers: {
    added(state, action: PayloadAction<string>) {
      state.push({ id: state.length + 1, title: action.payload, done: false });
    },
    toggled(state, action: PayloadAction<number>) {
      const todo = state.find((t) => t.id === action.payload);
      if (todo) todo.done = !todo.done;
    },
  },
  selectors: { selectCount: (s) => s.length },
});

const store = configureStore({ reducer: { todos: todos.reducer } });

console.log(JSON.stringify(todos.actions.added('milk')));
const before = store.getState();
store.dispatch(todos.actions.added('milk'));
store.dispatch(todos.actions.toggled(1));
console.log(JSON.stringify(store.getState()), before === store.getState(), before.todos.length);
console.log(todos.selectors.selectCount(store.getState()));
```

```text
{"type":"todos/added","payload":"milk"}
{"todos":[{"id":1,"title":"milk","done":true}]} false 0
1
```

`push` and assignment look like mutation, but the reducer receives an Immer draft: the changes produce a **new** object, and the old `before` stays untouched. Outside a reducer the state is frozen:

```text
TypeError: Cannot add property 1, object is not extensible
```

## React

```tsx
import { Provider, useDispatch, useSelector } from 'react-redux';

type RootState = ReturnType<typeof store.getState>;

function Count() {
  const n = useSelector((s: RootState) => s.todos.length);
  return <p>count {n}</p>;
}
function Add() {
  const dispatch = useDispatch();
  return <button onClick={() => dispatch(todos.actions.added('a'))}>add</button>;
}
export function App() {
  return <Provider store={store}><Count /><Add /></Provider>;
}
```

`useSelector` subscribes a component to the selector result: it re-renders only when the result changes (`===` comparison). An action that changes nothing re-renders no one.

## Beginner mistakes

- ❌ Mutating state outside a reducer → ✅ only through actions.
- ❌ Both modifying the draft and returning a new value → ✅ one or the other.
- ❌ Reassigning `state = ...` → ✅ it changes nothing; return a value.
- ❌ Putting everything in the store → ✅ local form state stays in the component.

## Related materials

- [Context and reducers](../../modules/08-context-and-reducers/overview.en.md)
- [MobX](../mobx/overview.en.md)

## Sources

- [createSlice](https://redux.js.org/toolkit/api/createSlice)
- [configureStore](https://redux.js.org/toolkit/api/configureStore)
- [react-redux hooks](https://redux.js.org/react-redux/api/hooks)
