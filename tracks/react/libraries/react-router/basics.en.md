---
title: "React Router: basics"
lang: en
track: react
kind: library
doc: basics
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# React Router: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [props and composition](../../modules/02-props-and-composition/basics.en.md) · **Time:** ~3 h

React Router maps URLs to components. Since version 8 everything is imported from `react-router` (the `react-router-dom` package is gone), and the DOM `RouterProvider` from `react-router/dom`. React 19.2.7+ and Node 22.22+ are required.

The library has three modes: declarative (`BrowserRouter`), data (`createBrowserRouter`) and framework (a Vite plugin). This is data mode.

```bash
npm install react-router
```

```tsx
import { createBrowserRouter, Link, Outlet, useParams } from 'react-router';
import { RouterProvider } from 'react-router/dom';

function Root() {
  return <><Link to="/users/1">ann</Link><Outlet /></>;
}
function User() {
  const { id } = useParams();
  return <h1>user {id}</h1>;
}

const router = createBrowserRouter([
  { path: '/', Component: Root, children: [
    { index: true, element: <p>home</p> },
    { path: 'users/:id', Component: User },
  ] },
]);

export const App = () => <RouterProvider router={router} />;
```

`Outlet` is where a child route renders, `:id` is a dynamic segment, `index` is the default content.

## Beginner mistakes

- ❌ `<a href>` inside the app → ✅ `<Link>`: no reload.
- ❌ Creating the router inside a component → ✅ outside it.
- ❌ Forgetting `<Outlet />` → ✅ child routes will not show.

## Related materials

- [Props and composition](../../modules/02-props-and-composition/overview.en.md)

## Sources

- [Picking a Mode](https://reactrouter.com/start/modes)
- [Routing](https://reactrouter.com/start/data/routing)
