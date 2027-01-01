---
title: "React Router"
lang: en
track: react
kind: library
doc: overview
slug: react-router
part: 2
levels: [1, 2, 3, 4]
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# React Router

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

React Router maps URLs to components and, in data mode, loads and changes data through loaders and actions.

## Key ideas

- Nested routes and `Outlet`.
- A loader before showing, an action for forms, then revalidation.
- Errors go to the route's `ErrorBoundary`.
- In v8 import from `react-router`.

## Minimal example

```ts
const router = createBrowserRouter([{ path: '/', element: <p>home</p> }]);
```

## When to use and when not

- ✅ An application with several screens and addresses.
- ❌ A single screen.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | routes, parameters, `Outlet` |
| [2. Advanced](advanced.en.md) | loaders, actions, errors |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react react-router level 5` |
| 6. Tests | not created yet — `/learn react react-router level 6` |

## Related materials

- Prerequisites: [props and composition](../../modules/02-props-and-composition/overview.en.md)
- Next: [data fetching](../../recipes/data-fetching/overview.en.md)
- [07 · Routing (Vue)](../../../vue/modules/07-routing/overview.en.md)
