---
title: "React Router: базовая теория"
lang: ru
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

# React Router: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [props и композиция](../../modules/02-props-and-composition/basics.ru.md) · **Время:** ~3 ч

React Router связывает URL с компонентами. С версии 8 всё импортируется из `react-router` (пакет `react-router-dom` убран), а `RouterProvider` для DOM — из `react-router/dom`. Нужны React 19.2.7+ и Node 22.22+.

У библиотеки три режима: декларативный (`BrowserRouter`), с данными (`createBrowserRouter`) и фреймворк (плагин Vite). Здесь — режим с данными.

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

`Outlet` — место для дочернего маршрута, `:id` — динамический сегмент, `index` — содержимое по умолчанию.

## Ошибки новичка

- ❌ `<a href>` внутри приложения → ✅ `<Link>`: без перезагрузки.
- ❌ Создавать роутер внутри компонента → ✅ вне его.
- ❌ Забыть `<Outlet />` → ✅ дочерние маршруты не появятся.

## Связанные материалы

- [Props и композиция](../../modules/02-props-and-composition/overview.ru.md)

## Источники

- [Picking a Mode](https://reactrouter.com/start/modes)
- [Routing](https://reactrouter.com/start/data/routing)
