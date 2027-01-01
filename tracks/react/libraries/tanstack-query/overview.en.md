---
title: "TanStack Query"
lang: en
track: react
kind: library
doc: overview
slug: tanstack-query
part: 2
levels: [1, 2, 3, 4]
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

TanStack Query manages server data in React: cache, retries, background refresh, mutations.

## Key ideas

- The query key describes the data.
- The cache is shown at once while a refresh runs in the background.
- Invalidate after a mutation.
- `status` and `fetchStatus` are different things.

## Minimal example

```ts
const q = useQuery({ queryKey: ['todos'], queryFn: fetchTodos });
```

## When to use and when not

- ✅ Data from an API.
- ❌ Purely client state.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `useQuery`, keys |
| [2. Advanced](advanced.en.md) | staleness, statuses, mutations |
| [3. Expert](expert.en.md) | optimistic updates, reference, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react tanstack-query level 5` |
| 6. Tests | not created yet — `/learn react tanstack-query level 6` |

## Related materials

- Prerequisites: [effects](../../modules/06-effects/overview.en.md)
- Alternatives: [RTK Query](../redux/overview.en.md)
- [09 · Server data (Vue)](../../../vue/modules/09-data-and-async/overview.en.md)
