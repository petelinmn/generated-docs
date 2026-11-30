---
title: "React Router: экспертная теория"
lang: ru
track: react
kind: library
doc: expert
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# React Router: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Тестирование: memory router

`createMemoryRouter(routes, { initialEntries: ['/'] })` не трогает адресную строку; `router.navigate(path)` и `router.state.location` управляют и проверяют.

## Справочник

| Что | API |
|---|---|
| объект маршрута | `path`, `index`, `children`, `Component`/`element`, `loader`, `action`, `ErrorBoundary`, `shouldRevalidate`, `lazy`, `handle`, `middleware` |
| сегменты | `:id`, `*` (всё остальное), маршрут без `path` как общий макет |
| хуки | `useParams`, `useSearchParams`, `useLocation`, `useNavigate`, `useNavigation`, `useLoaderData`, `useActionData`, `useFetcher`, `useSubmit`, `useRouteError` |
| компоненты | `Link`, `NavLink`, `Form`, `Outlet` |

## Переход с v7

Пакет `react-router-dom` удалён; прежние future-флаги стали поведением по умолчанию; в `meta` и `useMatches` поле `data` заменено на `loaderData`.

## Подвохи

- Все loader страницы перезапускаются после action; ограничивайте через `shouldRevalidate`.
- Loader вложенных маршрутов выполняются параллельно, поэтому дочерний не может ждать результата родительского напрямую.
- Брошенный `Response` — это ошибка, а `redirect` — переход.
- Клиентские маршруты требуют, чтобы сервер отдавал `index.html` для любых путей.

## Вопросы с собеседований

**1. Чем loader лучше `useEffect`?**

<details><summary>Ответ</summary>

Данные грузятся при навигации, параллельно, без водопада от рендеров и без гонок в компоненте.

</details>

**2. Что происходит после action?**

<details><summary>Ответ</summary>

Перезагружаются данные loader.

</details>

**3. `useFetcher` против `Form`?**

<details><summary>Ответ</summary>

Без изменения URL и истории.

</details>

**4. Как показать 404 для отсутствующей записи?**

<details><summary>Ответ</summary>

Бросить `Response` со статусом и обработать в `ErrorBoundary`.

</details>

**5. Подвох: защищает ли проверка в loader?**

<details><summary>Ответ</summary>

Нет, клиент можно обойти.

</details>

## Шпаргалка

`createBrowserRouter`, `RouterProvider`, `loader`, `action`, `Outlet`.

## Связанные материалы

- [Серверный рендеринг](../../modules/14-server-rendering/overview.ru.md)

## Источники

- [Upgrading from v7](https://reactrouter.com/upgrading/v7)
- [Route Object](https://reactrouter.com/start/data/route-object)
- [Error Boundaries](https://reactrouter.com/how-to/error-boundary)
