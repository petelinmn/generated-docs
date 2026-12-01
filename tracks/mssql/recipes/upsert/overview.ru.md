---
title: "Upsert без гонок"
lang: ru
track: mssql
kind: recipe
doc: overview
slug: upsert
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert без гонок

🌐 **Русский** · [English](overview.en.md)

## Коротко

«Обновить или вставить» требует блокировки диапазона, иначе возникает гонка.

## Ключевые идеи

- Проверка отдельно от вставки — ошибка.
- `UPDLOCK, SERIALIZABLE`.
- `MERGE` с `HOLDLOCK`.

## Минимальный пример

```sql
UPDATE counters WITH (UPDLOCK, SERIALIZABLE) SET hits += 1 WHERE name = 'a';
```

## Когда применять, а когда нет

- ✅ Счётчики, синхронизация справочников.
- ❌ Горячий ключ с большим потоком.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | процедура |
| [2. Production](advanced.ru.md) | `MERGE`, пакеты |
| [3. Масштаб](expert.ru.md) | альтернативы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql upsert level 6` |

## Связанные материалы

- Пререквизиты: [транзакции](../../modules/06-transactions/overview.ru.md)
- Рядом: [очередь заданий](../job-queue/overview.ru.md)
