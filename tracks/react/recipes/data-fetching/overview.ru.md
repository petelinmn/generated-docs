---
title: "Загрузка данных"
lang: ru
track: react
kind: recipe
doc: overview
slug: data-fetching
part: 2
levels: [1, 2, 3, 4]
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Загрузка данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Рецепт загрузки: три состояния, отмена старых запросов, а для production — библиотека с кэшем.

## Ключевые идеи

- Очистка эффекта отменяет запрос.
- Проверяйте `r.ok`.
- Кэш и повторы — задача библиотеки.

## Минимальный пример

```ts
useEffect(() => { const c = new AbortController(); fetch(url, { signal: c.signal }); return () => c.abort(); }, [url]);
```

## Когда применять, а когда нет

- ✅ Свой хук — учебные и единичные случаи.
- ❌ Свой хук — много запросов и общий кэш.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | хук с отменой |
| [2. Production](advanced.ru.md) | выбор инструмента |
| [3. Масштаб](expert.ru.md) | водопады, Strict Mode, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react data-fetching level 5` |
| 6. Тесты | ещё не созданы — `/learn react data-fetching level 6` |

## Связанные материалы

- Пререквизиты: [эффекты](../../modules/06-effects/overview.ru.md)
- Библиотеки: [TanStack Query](../../libraries/tanstack-query/overview.ru.md)
