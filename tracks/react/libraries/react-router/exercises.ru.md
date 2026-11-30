---
title: "Упражнения: React Router"
lang: ru
track: react
kind: library
doc: exercises
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# Упражнения: React Router

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Маршрут «не найдено»

**Задача:** покажите сообщение для неизвестного пути.

<details><summary>Решение</summary>

```tsx
const router = createBrowserRouter([
  { path: '/', element: <p>home</p> },
  { path: '*', element: <p>not found</p> },
]);
```

</details>

## 2. 🟡 Фильтр в адресе

**Задача:** поле поиска, значение которого живёт в `?q=`.

<details><summary>Решение</summary>

```tsx
function Search() {
  const [params, setParams] = useSearchParams();
  const q = params.get('q') ?? '';
  return <input aria-label="search" value={q} onChange={(e) => setParams({ q: e.target.value }, { replace: true })} />;
}
```

`replace: true` не засоряет историю каждым символом.

</details>
