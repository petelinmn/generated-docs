---
title: "Exercises: TanStack Query"
lang: en
track: react
kind: library
doc: exercises
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# Exercises: TanStack Query

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 A user query

**Task:** load a user by `id`, making no request without an `id`.

<details><summary>Solution</summary>

```tsx
function User({ id }: { id?: number }) {
  const q = useQuery({ queryKey: ['user', id], queryFn: () => fetchUser(id!), enabled: id !== undefined });
  if (id === undefined) return <p>choose a user</p>;
  if (q.isPending) return <p>loading</p>;
  return <p>{q.isError ? q.error.message : q.data.name}</p>;
}
```

</details>

## 2. 🟡 Pages without flicker

**Task:** keep the previous data while changing pages.

<details><summary>Solution</summary>

```tsx
const q = useQuery({
  queryKey: ['items', page],
  queryFn: () => fetchPage(page),
  placeholderData: keepPreviousData,
});
// q.isPlaceholderData is true while the old page is shown
```

</details>
