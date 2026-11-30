---
title: "TanStack Query: expert"
lang: en
track: react
kind: library
doc: expert
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Optimistic update

Through the cache: cancel queries, snapshot, change, restore on error.

```ts
useMutation({
  mutationFn: addTodo,
  onMutate: async (title: string) => {
    await queryClient.cancelQueries({ queryKey: ['todos'] });
    const previous = queryClient.getQueryData<string[]>(['todos']);
    queryClient.setQueryData<string[]>(['todos'], (old = []) => [...old, title]);
    return { previous };
  },
  onError: (_e, _title, context) => queryClient.setQueryData(['todos'], context?.previous),
  onSettled: () => queryClient.invalidateQueries({ queryKey: ['todos'] }),
});
```

Simpler is the UI approach: render `add.variables` while `add.isPending`, writing nothing to the cache.

## Reference

| Area | API |
|---|---|
| queries | `useQuery`, `useQueries`, `useInfiniteQuery` (`initialPageParam`, `getNextPageParam`), `useSuspenseQuery` |
| mutations | `useMutation`: `onMutate`, `onSuccess`, `onError`, `onSettled` |
| client | `invalidateQueries`, `setQueryData`, `getQueryData`, `prefetchQuery`, `cancelQueries`, `removeQueries` |
| options | `staleTime`, `gcTime`, `retry`, `retryDelay`, `enabled`, `select`, `placeholderData`, `refetchInterval`, `refetchOnWindowFocus`, `throwOnError` |
| SSR | `dehydrate`, `HydrationBoundary` |

## Gotchas

- In v5 `useQuery` has no `onSuccess`/`onError`; mutations do.
- `cacheTime` became `gcTime`, the `loading` status became `pending`.
- `new QueryClient().getDefaultOptions()` is empty: defaults are not written into the options.
- `enabled: false` leaves `isPending: true`: do not show an endless spinner for it.
- Structural sharing keeps references to unchanged parts.

## Interview questions

**1. How does server state differ from client state?**

<details><summary>Answer</summary>

The server owns it, it is asynchronous and goes stale.

</details>

**2. `staleTime` versus `gcTime`?**

<details><summary>Answer</summary>

When data counts as stale versus how long unused cache is kept.

</details>

**3. `isPending` versus `isFetching`?**

<details><summary>Answer</summary>

No data versus a request in flight.

</details>

**4. How do you refresh a list after a mutation?**

<details><summary>Answer</summary>

`invalidateQueries`.

</details>

**5. What must `queryFn` do on an HTTP error?**

<details><summary>Answer</summary>

Throw.

</details>

**6. How do you build a dependent query?**

<details><summary>Answer</summary>

`enabled: !!userId`.

</details>

## Cheat sheet

`useQuery({ queryKey, queryFn })`, `useMutation`, `invalidateQueries`.

## Related materials

- [Concurrent features and Suspense](../../modules/12-concurrent-features/overview.en.md)

## Sources

- [Optimistic Updates](https://tanstack.com/query/latest/docs/framework/react/guides/optimistic-updates)
- [Migrating to v5](https://tanstack.com/query/latest/docs/framework/react/guides/migrating-to-v5)
