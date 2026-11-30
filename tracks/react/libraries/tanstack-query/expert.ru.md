---
title: "TanStack Query: экспертная теория"
lang: ru
track: react
kind: library
doc: expert
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Оптимистичное обновление

Через кэш: отменить запросы, сохранить снимок, изменить, при ошибке восстановить.

```ts
useMutation({
  mutationFn: addTodo,
  onMutate: async (title: string) => {
    await queryClient.cancelQueries({ queryKey: ['todos'] });
    const previous = queryClient.getQueryData<string[]>(['todos']);
    queryClient.setQueryData<string[]>(['todos'], (old = []) => [...old, title]);
    return { previous };
  },
  onError: (_e, _title, context) => queryClient.setQueryData(['todos'], context?.previous),
  onSettled: () => queryClient.invalidateQueries({ queryKey: ['todos'] }),
});
```

Проще — через интерфейс: показывать `add.variables`, пока `add.isPending`, без записи в кэш.

## Справочник

| Область | API |
|---|---|
| запросы | `useQuery`, `useQueries`, `useInfiniteQuery` (`initialPageParam`, `getNextPageParam`), `useSuspenseQuery` |
| мутации | `useMutation`: `onMutate`, `onSuccess`, `onError`, `onSettled` |
| клиент | `invalidateQueries`, `setQueryData`, `getQueryData`, `prefetchQuery`, `cancelQueries`, `removeQueries` |
| опции | `staleTime`, `gcTime`, `retry`, `retryDelay`, `enabled`, `select`, `placeholderData`, `refetchInterval`, `refetchOnWindowFocus`, `throwOnError` |
| SSR | `dehydrate`, `HydrationBoundary` |

## Подвохи

- В v5 у `useQuery` нет `onSuccess`/`onError`; у мутаций есть.
- `cacheTime` переименован в `gcTime`, статус `loading` — в `pending`.
- Результат `new QueryClient().getDefaultOptions()` пуст: значения по умолчанию не записаны в опциях.
- `enabled: false` оставляет `isPending: true` — не показывайте по нему вечный спиннер.
- Структурное разделение (structural sharing) сохраняет ссылки на неизменившиеся части.

## Вопросы с собеседований

**1. Чем серверное состояние отличается от клиентского?**

<details><summary>Ответ</summary>

Им владеет сервер, оно асинхронно и устаревает.

</details>

**2. `staleTime` против `gcTime`?**

<details><summary>Ответ</summary>

Когда данные считаются устаревшими против того, сколько хранится неиспользуемый кэш.

</details>

**3. `isPending` против `isFetching`?**

<details><summary>Ответ</summary>

Нет данных против идущего запроса.

</details>

**4. Как обновить список после мутации?**

<details><summary>Ответ</summary>

`invalidateQueries`.

</details>

**5. Что нужно от `queryFn` при HTTP-ошибке?**

<details><summary>Ответ</summary>

Бросить исключение.

</details>

**6. Как сделать зависимый запрос?**

<details><summary>Ответ</summary>

`enabled: !!userId`.

</details>

## Шпаргалка

`useQuery({ queryKey, queryFn })`, `useMutation`, `invalidateQueries`.

## Связанные материалы

- [Конкурентные возможности и Suspense](../../modules/12-concurrent-features/overview.ru.md)

## Источники

- [Optimistic Updates](https://tanstack.com/query/latest/docs/framework/react/guides/optimistic-updates)
- [Migrating to v5](https://tanstack.com/query/latest/docs/framework/react/guides/migrating-to-v5)
