---
title: "Exercises: React Router"
lang: en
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

# Exercises: React Router

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 A not-found route

**Task:** show a message for an unknown path.

<details><summary>Solution</summary>

```tsx
const router = createBrowserRouter([
  { path: '/', element: <p>home</p> },
  { path: '*', element: <p>not found</p> },
]);
```

</details>

## 2. 🟡 A filter in the URL

**Task:** a search box whose value lives in `?q=`.

<details><summary>Solution</summary>

```tsx
function Search() {
  const [params, setParams] = useSearchParams();
  const q = params.get('q') ?? '';
  return <input aria-label="search" value={q} onChange={(e) => setParams({ q: e.target.value }, { replace: true })} />;
}
```

`replace: true` keeps every keystroke out of history.

</details>
