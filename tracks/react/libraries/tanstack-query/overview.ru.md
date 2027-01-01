---
title: "TanStack Query"
lang: ru
track: react
kind: library
doc: overview
slug: tanstack-query
part: 2
levels: [1, 2, 3, 4]
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query

🌐 **Русский** · [English](overview.en.md)

## Коротко

TanStack Query управляет серверными данными в React: кэш, повторы, фоновое обновление, мутации.

## Ключевые идеи

- Ключ запроса описывает данные.
- Кэш показывается сразу, обновление идёт в фоне.
- После мутации — инвалидация.
- `status` и `fetchStatus` — разные вещи.

## Минимальный пример

```ts
const q = useQuery({ queryKey: ['todos'], queryFn: fetchTodos });
```

## Когда применять, а когда нет

- ✅ Данные из API.
- ❌ Чисто клиентское состояние.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `useQuery`, ключи |
| [2. Продвинутая теория](advanced.ru.md) | устаревание, статусы, мутации |
| [3. Экспертная теория](expert.ru.md) | оптимистичные обновления, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react tanstack-query level 5` |
| 6. Тесты | ещё не созданы — `/learn react tanstack-query level 6` |

## Связанные материалы

- Пререквизиты: [эффекты](../../modules/06-effects/overview.ru.md)
- Альтернативы: [RTK Query](../redux/overview.ru.md)
- [09 · Данные с сервера (Vue)](../../../vue/modules/09-data-and-async/overview.ru.md)
