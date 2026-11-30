---
title: "Zustand: advanced"
lang: en
track: react
kind: library
doc: advanced
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `useCounter` store comes from [basics](basics.en.md).

## A selector returning a new reference

In Zustand 5 a selector that returns a new array or object every time causes an infinite loop:

```tsx
const [n, label] = useCounter((s) => [s.n, s.label]);
// Error: Maximum update depth exceeded...
```

Wrap it in `useShallow`:

```tsx
import { useShallow } from 'zustand/shallow';

const [label] = useCounter(useShallow((s) => [s.label]));
```

## persist

```ts
import { persist, createJSONStorage } from 'zustand/middleware';

const useSaved = create<{ theme: string; secret: string; set: (t: string) => void }>()(
  persist((set) => ({ theme: 'light', secret: 's', set: (theme) => set({ theme }) }), {
    name: 'prefs',
    storage: createJSONStorage(() => storage),   // localStorage by default
    partialize: (s) => ({ theme: s.theme }),
  }),
);
```

Nothing is written until something changes; after `set('dark')` the storage holds `{"state":{"theme":"dark"},"version":0}`. `partialize` kept `secret` out. For format changes there are `version` and `migrate`. Data read back is not validated: validate it yourself.

## Async

```ts
const useUsers = create<{ names: string[]; load: () => Promise<void> }>()((set) => ({
  names: [],
  load: async () => set({ names: await fetchNames() }),
}));
```

Server data with caching is better kept in [TanStack Query](../tanstack-query/overview.en.md).

## Best practices

- Small selectors; actions inside the store.
- Several stores by domain.
- For SSR and tests, a store per request rather than a module singleton.

## Common mistakes

- ❌ A selector building a new object without `useShallow`.
- ❌ Secrets in `persist`.

## Related materials

- [Performance](../../modules/11-performance/overview.en.md)

## Sources

- [Migrating to v5](https://zustand.docs.pmnd.rs/reference/migrations/migrating-to-v5)
- [persist](https://zustand.docs.pmnd.rs/reference/middlewares/persist)
