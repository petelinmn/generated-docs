---
title: "React Router"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

## Коротко

React Router сопоставляет URL с компонентами и в режиме данных загружает и изменяет их через loader и action.

## Ключевые идеи

- Вложенные маршруты и `Outlet`.
- Loader до показа, action для форм, затем перезагрузка.
- Ошибки — в `ErrorBoundary` маршрута.
- В v8 импорт из `react-router`.

## Минимальный пример

```ts
const router = createBrowserRouter([{ path: '/', element: <p>home</p> }]);
```

## Когда применять, а когда нет

- ✅ Приложение с несколькими экранами и адресами.
- ❌ Один экран.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, параметры, `Outlet` |
| [2. Продвинутая теория](advanced.ru.md) | loader, action, ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react react-router level 5` |
| 6. Тесты | ещё не созданы — `/learn react react-router level 6` |

## Связанные материалы

- Пререквизиты: [props и композиция](../../modules/02-props-and-composition/overview.ru.md)
- Дальше: [загрузка данных](../../recipes/data-fetching/overview.ru.md)
- [07 · Маршрутизация (Vue)](../../../vue/modules/07-routing/overview.ru.md)
