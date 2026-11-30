---
title: "Redux Toolkit: expert"
lang: en
track: react
kind: library
doc: expert
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`store.dispatch` passes through the middleware chain to the reducer, which returns the next state; then subscribers run. `useSelector` subscribes to the store and re-renders the component when the selected value changes. Immer tracks changes to the draft and copies only the touched branches, so untouched objects keep their reference.

## Reference

### configureStore

| Option | Purpose |
|---|---|
| `reducer` | a function or an object of slices (combined with `combineReducers`) |
| `middleware` | a function of `getDefaultMiddleware`: `.concat`, `.prepend` |
| `enhancers` | `getDefaultEnhancers().concat(...)` |
| `devTools` | `true` by default |
| `preloadedState` | initial state |
| `duplicateMiddlewareCheck` | `true` by default |

Thunk is included by default, plus development checks for accidental mutation and non-serializable values. The old `createStore` is marked deprecated but keeps working.

### createSlice

| Part | Gives |
|---|---|
| `name`, `initialState` (value or function) | action type prefix and the start |
| `reducers` | an object or a `create => ({...})` callback |
| `extraReducers` | react to other actions: `addCase`, `addMatcher`, `addDefaultCase` |
| `selectors` | selectors over the slice state |
| `reducerPath` | key in the root state, defaults to `name` |
| result | `actions`, `reducer`, `caseReducers`, `getInitialState`, `selectors`, `getSelectors`, `injectInto` |

`create.asyncThunk` inside `reducers` needs its own builder:

```ts
import { buildCreateSlice, asyncThunkCreator } from '@reduxjs/toolkit';

const createAppSlice = buildCreateSlice({ creators: { asyncThunk: asyncThunkCreator } });
const counter = createAppSlice({
  name: 'n',
  initialState: { v: 0 },
  reducers: (create) => ({
    get: create.asyncThunk(async () => 7, { fulfilled: (s, a) => { s.v = a.payload; } }),
  }),
});
```

### createAsyncThunk

`thunkAPI` has `dispatch`, `getState`, `extra`, `requestId`, `signal`, `rejectWithValue`, `fulfillWithValue`. Options: `condition` (skip the run), `idGenerator`, `serializeError`, `getPendingMeta`. `promise.abort()` cancels.

### createEntityAdapter and listener middleware

```ts
const adapter = createEntityAdapter<{ id: string; title: string; tags?: { a?: number; b?: number } }>({
  sortComparer: (a, b) => a.title.localeCompare(b.title),
});
const entities = createSlice({
  name: 'e',
  initialState: adapter.getInitialState(),
  reducers: { add: adapter.addOne, upsert: adapter.upsertOne, set: adapter.setOne },
});

const listener = createListenerMiddleware();
const log: string[] = [];
listener.startListening({
  actionCreator: entities.actions.add,
  effect: async (action, api) => { await api.delay(5); log.push('saved ' + action.payload.id); },
});
const store = configureStore({ reducer: entities.reducer, middleware: (g) => g().prepend(listener.middleware) });

store.dispatch(entities.actions.add({ id: '2', title: 'b', tags: { a: 1 } }));
store.dispatch(entities.actions.add({ id: '1', title: 'a' }));
store.dispatch(entities.actions.add({ id: '1', title: 'IGNORED' }));
console.log(JSON.stringify(store.getState()));
store.dispatch(entities.actions.upsert({ id: '2', title: 'b', tags: { b: 2 } }));
console.log(JSON.stringify(store.getState().entities['2']));
store.dispatch(entities.actions.set({ id: '2', title: 'c' }));
console.log(JSON.stringify(store.getState().entities['2']));
await new Promise((r) => setTimeout(r, 30));
console.log(log);
```

```text
{"ids":["1","2"],"entities":{"1":{"id":"1","title":"a"},"2":{"id":"2","title":"b","tags":{"a":1}}}}
{"id":"2","title":"b","tags":{"b":2}}
{"id":"2","title":"c"}
[ 'saved 2', 'saved 1', 'saved 1' ]
```

| Adapter method | When the `id` exists |
|---|---|
| `addOne`, `addMany` | does nothing |
| `setOne`, `setMany`, `setAll` | replaces |
| `upsertOne`, `upsertMany` | shallow merge |
| `updateOne`, `updateMany` | shallow change of the existing item |
| `removeOne`, `removeMany`, `removeAll` | removes |

Selectors: `selectIds`, `selectEntities`, `selectAll`, `selectTotal`, `selectById`.

`listenerApi`: `dispatch`, `getState`, `getOriginalState`, `delay`, `take`, `condition`, `fork`, `cancelActiveListeners`, `unsubscribe`, `signal`. Add the middleware with `.prepend`, before the serializability check.

### RTK Query

`build.query`, `build.mutation`, `build.infiniteQuery`; `providesTags` and `invalidatesTags`; `keepUnusedDataFor` 60; `refetchOnMountOrArgChange`, `refetchOnFocus`, `refetchOnReconnect` are `false`. One `createApi` per base URL: tags do not cross api boundaries.

### Development checks

By default `useSelector` checks selector stability and identity selectors once (`stabilityCheck`, `identityFunctionCheck`: `'never'`, `'once'`, `'always'`). The serializability check is configured with `ignoredActions`, `ignoredPaths`.

## Gotchas

### Mutating and returning at once

```text
[Immer] An immer producer returned a new value *and* modified its draft.
```

### Reassigning state

`reassign(state) { state = { n: 5 }; }` changes nothing: state stays `{ n: 0 }`.

### Non-serializable values

Dispatching `new Date(0)` logs two warnings: one for the action (`payload`), one for the state.

### A listener sees no-op actions too

In the example above `saved 1` prints twice: the adapter ignored the duplicate, but the action was still dispatched and the effect ran.

### upsert is shallow

The nested `tags` object was replaced, not merged.

## Trade-offs and alternatives

Redux buys predictability, an action log and step-by-step debugging with more code. For server data alone use [TanStack Query](../tanstack-query/overview.en.md); for small client state, [Zustand](../zustand/overview.en.md) or context.

## Interview questions

**1. The three principles of Redux?**

<details><summary>Answer</summary>

A single source of truth, read-only state changed by actions, changes made by pure reducers.

</details>

**2. Why must a reducer be pure?**

<details><summary>Answer</summary>

The result depends only on the input: predictability and replay.

</details>

**3. How does RTK allow "mutation"?**

<details><summary>Answer</summary>

Immer: you change a draft and a new immutable state is produced.

</details>

**4. What is middleware?**

<details><summary>Answer</summary>

A layer between `dispatch` and the reducer: logging, thunks, async.

</details>

**5. How does `useSelector` decide to re-render?**

<details><summary>Answer</summary>

It compares results with `===` (or your function).

</details>

**6. Trick: does the `dispatch(thunk())` promise reject on error?**

<details><summary>Answer</summary>

No, use `.unwrap()`.

</details>

**7. Why `createSelector`?**

<details><summary>Answer</summary>

Memoized derived data and stable references.

</details>

**8. Why normalize?**

<details><summary>Answer</summary>

No duplicates, fast access by `id`, simple updates.

</details>

**9. When is Redux unnecessary?**

<details><summary>Answer</summary>

Local state, rare global values, purely server data.

</details>

**10. RTK Query versus a thunk?**

<details><summary>Answer</summary>

It manages cache, statuses, deduplication and invalidation itself.

</details>

**11. May state hold a promise or function?**

<details><summary>Answer</summary>

Better not: they are not serializable and break debugging and persistence.

</details>

## Cheat sheet

- `createSlice` → `actions`, `reducer`.
- `configureStore` + `Provider`.
- `useSelector`, `useDispatch`, `.withTypes`.
- `createAsyncThunk` / `createApi`; `.unwrap()`.

## Related materials

- [MobX](../mobx/overview.en.md)
- [Event sourcing](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md)

## Sources

- [createEntityAdapter](https://redux.js.org/toolkit/api/createEntityAdapter)
- [createListenerMiddleware](https://redux.js.org/toolkit/api/createListenerMiddleware)
- [Serializability middleware](https://redux.js.org/toolkit/api/serializabilityMiddleware)
- [createStore](https://redux.js.org/api/createstore)
