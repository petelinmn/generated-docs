---
title: "Redux Toolkit: advanced"
lang: en
track: react
kind: library
doc: advanced
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `todos` store comes from [basics](basics.en.md).

## Typed hooks

Declare them once and import them instead of the plain ones:

```ts
export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
export const useAppSelector = useSelector.withTypes<RootState>();
export const useAppDispatch = useDispatch.withTypes<AppDispatch>();
```

## Selectors and wasted renders

A selector that creates a new array on every call re-renders the component after any action. In development react-redux warns about it:

```tsx
const t = useSelector((s: any) => s.todos.filter((x: any) => !x.done));
// warning: Selector unknown returned a different result when called with the same parameters...
```

Memoize derived data with `createSelector`:

```ts
import { createSelector } from '@reduxjs/toolkit';

const selectOpen = createSelector([(s: RootState) => s.todos], (list) => list.filter((t) => !t.done));
const state = store.getState();
console.log(selectOpen(state) === selectOpen(state), selectOpen.recomputations());
```

```text
true 1
```

When a selector returns an object of existing values, pass `shallowEqual` as the second argument of `useSelector`.

## Async work: createAsyncThunk

`createAsyncThunk` dispatches `pending`, `fulfilled` and `rejected` actions; you write the reducers for them:

```ts
const load = createAsyncThunk('user/load', async (id: number, api) => {
  if (id < 0) return api.rejectWithValue('bad id');
  if (id === 0) throw new Error('boom');
  return { id, name: 'Ann' };
});

const user = createSlice({
  name: 'user',
  initialState: { status: 'idle', name: '', error: '' },
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(load.pending, (s) => { s.status = 'loading'; })
      .addCase(load.fulfilled, (s, a) => { s.status = 'done'; s.name = a.payload.name; })
      .addCase(load.rejected, (s, a) => { s.status = 'error'; s.error = String(a.payload ?? a.error.message); });
  },
});
```

The promise returned by `dispatch` **never rejects**. `await store.dispatch(load(-1))` yields a `user/load/rejected` action with `payload` `'bad id'`; with a `throw` you get `error.message` `'boom'`. To get an exception, call `.unwrap()`:

```ts
try { await store.dispatch(load(-1)).unwrap(); }
catch (e) { console.log('unwrap threw', e); }   // unwrap threw bad id
```

## RTK Query: server data

RTK Query, from the same package, fetches, caches and invalidates data. You describe endpoints and get hooks:

```tsx
import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';

export const api = createApi({
  reducerPath: 'api',
  baseQuery: fetchBaseQuery({ baseUrl: '/api' }),
  tagTypes: ['Post'],
  endpoints: (build) => ({
    posts: build.query<string[], void>({ query: () => 'posts', providesTags: ['Post'] }),
    addPost: build.mutation<null, string>({
      query: (title) => ({ url: 'posts', method: 'POST', body: { title } }),
      invalidatesTags: ['Post'],
    }),
  }),
});
export const { usePostsQuery, useAddPostMutation } = api;

const store = configureStore({
  reducer: { [api.reducerPath]: api.reducer },
  middleware: (gDM) => gDM().concat(api.middleware),
});
```

Two components with `usePostsQuery()` share **one** request. A mutation with `invalidatesTags` makes subscribed queries with that tag load again. Unused data is kept for 60 seconds (`keepUnusedDataFor`). Refetch on window focus and reconnect is off by default and needs `setupListeners`.

## Best practices

- Normalize collections (`createEntityAdapter`) instead of nested arrays.
- Store the minimum; compute derived data with selectors.
- Use RTK Query for server data instead of hand-written `status`/`error`.
- Organize by feature: the slice next to its components.

## Common mistakes

- ❌ Forgetting `api.middleware` → ✅ without it caching does not work properly.
- ❌ `Date`, `Map`, class instances in state → ✅ serializable values only.
- ❌ `await dispatch(...)` with `catch` → ✅ `.unwrap()`.

## Comparison

| | Redux Toolkit | [MobX](../mobx/overview.en.md) | [Zustand](../zustand/overview.en.md) |
|---|---|---|---|
| Model | actions and reducers | observable objects | a store function |
| Changes | only through actions | direct assignment in actions | `set` |
| Subscription | selectors | automatic tracking | selectors |
| Server data | RTK Query | by hand | by hand |

## Related materials

- [TanStack Query](../tanstack-query/overview.en.md)
- [Rendering performance](../../modules/11-performance/overview.en.md)

## Sources

- [createAsyncThunk](https://redux.js.org/toolkit/api/createAsyncThunk)
- [createApi](https://redux.js.org/toolkit/rtk-query/api/createApi)
- [react-redux hooks](https://redux.js.org/react-redux/api/hooks)
