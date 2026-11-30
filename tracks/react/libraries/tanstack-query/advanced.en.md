---
title: "TanStack Query: advanced"
lang: en
track: react
kind: library
doc: advanced
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Staleness and cache

By default data is stale immediately. On a new mount a component shows the cache at once and refetches in the background. `staleTime` postpones the refetch; `gcTime` (5 minutes) is how long unused data lives.

## States

| Field | Meaning |
|---|---|
| `status` | `pending`, `error`, `success`: is there data |
| `fetchStatus` | `fetching`, `paused`, `idle`: is a request running |
| `isPending` | no data yet |
| `isFetching` | a request is running, including background ones |
| `isLoading` | `isPending && isFetching`: the first load |

A disabled query (`enabled: false`) with no data has `status` `pending`, `isLoading` `false`, `fetchStatus` `idle`.

## Mutations and invalidation

```tsx
const queryClient = useQueryClient();
const add = useMutation({
  mutationFn: addTodo,
  onSettled: () => queryClient.invalidateQueries({ queryKey: ['todos'] }),
});
// add.mutate('b'), add.isPending, add.error
```

Invalidation marks data stale and refetches active queries. During the refetch `status` stays `success` while `isFetching` is `true`: old data stays on screen.

## Errors and retries

A query retries 3 times by default (4 attempts in all) with growing delays. In tests set `retry: false`.

## Best practices

- A query key factory in one place.
- `staleTime` to match the nature of the data.
- `placeholderData: keepPreviousData` when changing pages.

## Common mistakes

- ❌ `if (isFetching) return <Spinner />` → ✅ the screen flickers on background refresh.
- ❌ `refetch` instead of invalidation after a mutation.

## Related materials

- [RTK Query](../redux/advanced.en.md)
- [Caching in system design](../../../system-design/modules/03-caching/overview.en.md)

## Sources

- [Important Defaults](https://tanstack.com/query/latest/docs/framework/react/guides/important-defaults)
- [Migrating to v5](https://tanstack.com/query/latest/docs/framework/react/guides/migrating-to-v5)
