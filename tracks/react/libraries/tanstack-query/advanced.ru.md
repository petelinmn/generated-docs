---
title: "TanStack Query: продвинутая теория"
lang: ru
track: react
kind: library
doc: advanced
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Устаревание и кэш

По умолчанию данные считаются устаревшими сразу. При новом монтировании компонент мгновенно показывает кэш и перезапрашивает в фоне. `staleTime` отодвигает повторный запрос; `gcTime` (5 минут) определяет, сколько живут неиспользуемые данные.

## Состояния

| Поле | Значение |
|---|---|
| `status` | `pending`, `error`, `success` — есть ли данные |
| `fetchStatus` | `fetching`, `paused`, `idle` — идёт ли запрос |
| `isPending` | данных ещё нет |
| `isFetching` | запрос идёт, в том числе фоновый |
| `isLoading` | `isPending && isFetching` — первая загрузка |

У отключённого запроса (`enabled: false`) без данных: `status` `pending`, `isLoading` `false`, `fetchStatus` `idle`.

## Мутации и инвалидация

```tsx
const queryClient = useQueryClient();
const add = useMutation({
  mutationFn: addTodo,
  onSettled: () => queryClient.invalidateQueries({ queryKey: ['todos'] }),
});
// add.mutate('b'), add.isPending, add.error
```

Инвалидация помечает данные устаревшими и перезагружает активные запросы. Во время перезагрузки `status` остаётся `success`, а `isFetching` равен `true`: старые данные не пропадают.

## Ошибки и повторы

Запрос по умолчанию повторяется 3 раза (всего 4 попытки) с растущей задержкой. В тестах ставьте `retry: false`.

## Лучшие практики

- Фабрика ключей в одном месте.
- `staleTime` под природу данных.
- `placeholderData: keepPreviousData` при смене страницы.

## Частые ошибки

- ❌ `if (isFetching) return <Spinner />` → ✅ экран мигает при фоновом обновлении.
- ❌ `refetch` вместо инвалидации после мутации.

## Связанные материалы

- [RTK Query](../redux/advanced.ru.md)
- [Кэширование в system design](../../../system-design/modules/03-caching/overview.ru.md)

## Источники

- [Important Defaults](https://tanstack.com/query/latest/docs/framework/react/guides/important-defaults)
- [Migrating to v5](https://tanstack.com/query/latest/docs/framework/react/guides/migrating-to-v5)
