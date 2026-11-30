---
title: "Zustand: expert"
lang: en
track: react
kind: library
doc: expert
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A store is an object with `getState`, `setState`, `subscribe`, `getInitialState`; the hook subscribes through `useSyncExternalStore`. That is why an unstable selector result loops.

## A store per subtree

```tsx
import { createContext, useContext, useState } from 'react';
import { createStore, useStore } from 'zustand';

const makeStore = (start: number) => createStore<{ v: number }>()(() => ({ v: start }));
const Ctx = createContext<ReturnType<typeof makeStore> | null>(null);

function Provider({ start, children }: { start: number; children: React.ReactNode }) {
  const [store] = useState(() => makeStore(start));
  return <Ctx.Provider value={store}>{children}</Ctx.Provider>;
}
function V() {
  const v = useStore(useContext(Ctx)!, (s) => s.v);
  return <p>v{v}</p>;
}
// <Provider start={1}><V/></Provider> and <Provider start={2}><V/></Provider> show v1 and v2
```

## Reference

| API | Purpose |
|---|---|
| `create` (`zustand`) | a hook store |
| `createStore` (`zustand/vanilla`), `useStore` | a store not bound to React |
| `set(partial, replace?)` | merge or replace (`replace: true` needs the full state) |
| `get` | read inside actions |
| `useShallow` (`zustand/shallow`) | shallow comparison of the result |
| `createWithEqualityFn` (`zustand/traditional`) | your own comparison |
| `persist`, `devtools`, `immer`, `subscribeWithSelector` | middleware |

`devtools` needs `@redux-devtools/extension`, `immer` needs `immer`. v5 removed default exports and `create` takes no equality function.

## Gotchas

- A selector with a new reference loops forever (v4 only re-rendered).
- `persist` does not write the initial state on creation.
- A module store survives between tests: reset with `setState(getInitialState(), true)`.
- On a server a module store is shared by all requests.

## Trade-offs and alternatives

Less code than [Redux Toolkit](../redux/overview.en.md) but less structure; unlike [MobX](../mobx/overview.en.md), subscriptions are chosen by hand with selectors.

## Interview questions

**1. Is a provider needed?**

<details><summary>Answer</summary>

No, as long as the store is global.

</details>

**2. What does `set` do with an object?**

<details><summary>Answer</summary>

Shallow-merges it.

</details>

**3. Why does `[s.a, s.b]` loop?**

<details><summary>Answer</summary>

A new array each time; use `useShallow`.

</details>

**4. When provide the store through context?**

<details><summary>Answer</summary>

Several instances, SSR, test isolation.

</details>

**5. How do you persist part of the state?**

<details><summary>Answer</summary>

`persist` with `partialize`.

</details>

## Cheat sheet

`create<T>()(...)`, selectors, `useShallow`, `persist`.

## Related materials

- [Context and reducers](../../modules/08-context-and-reducers/overview.en.md)

## Sources

- [createStore](https://zustand.docs.pmnd.rs/reference/apis/create-store)
- [Migrating to v5](https://zustand.docs.pmnd.rs/reference/migrations/migrating-to-v5)
- [devtools](https://zustand.docs.pmnd.rs/reference/middlewares/devtools)
- [immer](https://zustand.docs.pmnd.rs/reference/middlewares/immer)
