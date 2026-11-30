---
title: "React Router: продвинутая теория"
lang: ru
track: react
kind: library
doc: advanced
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# React Router: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Loader и action

`loader` загружает данные до показа маршрута, `action` обрабатывает отправку формы:

```tsx
const users: Record<string, string> = { '1': 'Ann' };

function User() {
  const data = useLoaderData() as { name: string };
  const result = useActionData() as { error?: string } | undefined;
  return (
    <>
      <h1>{data.name}</h1>
      <Form method="post"><input name="name" aria-label="name" /><button>save</button></Form>
      {result?.error && <p>{result.error}</p>}
    </>
  );
}

const route = {
  path: 'users/:id',
  Component: User,
  loader: async ({ params }: { params: Record<string, string | undefined> }) => {
    const name = users[params.id!];
    if (!name) throw new Response('no user', { status: 404 });
    return { name };
  },
  action: async ({ request, params }: { request: Request; params: Record<string, string | undefined> }) => {
    const name = String((await request.formData()).get('name'));
    if (!name) return { error: 'required' };
    users[params.id!] = name;
    return null;
  },
};
```

После **каждого** action данные loader перезагружаются — даже когда action вернул ошибку проверки. Поэтому после сохранения экран показывает новое имя без ручного обновления.

## Навигация и перенаправление

`useNavigation().state` равен `loading`, пока грузится следующий маршрут. `redirect('/users/1')` из loader или action переходит по новому адресу.

## Ошибки

Брошенный `Response` или исключение показывает ближайший `ErrorBoundary`; `useRouteError()` даёт `status` и `data`. Внешняя разметка выше по дереву остаётся.

```tsx
function RouteError() {
  const error = useRouteError() as { status?: number; data?: string };
  return <p>error {error.status} {error.data}</p>;   // error 404 no user
}
// { path: 'users/:id', Component: User, ErrorBoundary: RouteError, loader, action }
```

## useFetcher

`useFetcher` вызывает loader или action **без перехода**: кнопка «в избранное», автодополнение.

## Лучшие практики

- Параметры фильтра держите в URL (`useSearchParams`).
- Проверяйте права и данные на сервере: loader на клиенте не защита.

## Частые ошибки

- ❌ Загрузка в `useEffect` там, где подходит loader.
- ❌ Доверять `params` без проверки.

## Связанные материалы

- [Actions в React](../../modules/13-actions/overview.ru.md)
- [Проверка форм](../../recipes/form-validation/overview.ru.md)

## Источники

- [Data Loading](https://reactrouter.com/start/data/data-loading)
- [Actions](https://reactrouter.com/start/data/actions)
