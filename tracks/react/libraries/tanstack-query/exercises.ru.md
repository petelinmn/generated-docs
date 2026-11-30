---
title: "Упражнения: TanStack Query"
lang: ru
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

# Упражнения: TanStack Query

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Запрос пользователя

**Задача:** загрузите пользователя по `id`, не делая запрос без `id`.

<details><summary>Решение</summary>

```tsx
function User({ id }: { id?: number }) {
  const q = useQuery({ queryKey: ['user', id], queryFn: () => fetchUser(id!), enabled: id !== undefined });
  if (id === undefined) return <p>choose a user</p>;
  if (q.isPending) return <p>loading</p>;
  return <p>{q.isError ? q.error.message : q.data.name}</p>;
}
```

</details>

## 2. 🟡 Страницы без мигания

**Задача:** при смене страницы показывайте прежние данные.

<details><summary>Решение</summary>

```tsx
const q = useQuery({
  queryKey: ['items', page],
  queryFn: () => fetchPage(page),
  placeholderData: keepPreviousData,
});
// q.isPlaceholderData is true while the old page is shown
```

</details>
