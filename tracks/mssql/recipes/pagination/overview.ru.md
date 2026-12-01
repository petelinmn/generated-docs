---
title: "Пагинация"
lang: ru
track: mssql
kind: recipe
doc: overview
slug: pagination
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Пагинация

🌐 **Русский** · [English](overview.en.md)

## Коротко

`OFFSET/FETCH` — просто, keyset — быстро на любой глубине.

## Ключевые идеи

- Однозначный `ORDER BY`.
- Большой `OFFSET` дорог.
- Keyset продолжает от ключа.

## Минимальный пример

```sql
SELECT id FROM posts ORDER BY created DESC, id DESC OFFSET 0 ROWS FETCH NEXT 20 ROWS ONLY;
```

## Когда применять, а когда нет

- ✅ `OFFSET` для небольших списков с номерами страниц.
- ❌ `OFFSET` для бесконечной ленты по большой таблице.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | `OFFSET/FETCH` |
| [2. Production](advanced.ru.md) | keyset |
| [3. Масштаб](expert.ru.md) | сравнение и подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql pagination level 6` |

## Связанные материалы

- Пререквизиты: [индексы](../../modules/05-indexes/overview.ru.md)
- Рядом: [пагинация в C#](../../../csharp/recipes/pagination-filtering/overview.ru.md)
