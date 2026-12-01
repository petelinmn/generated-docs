---
title: "Очередь заданий в таблице"
lang: ru
track: mssql
kind: recipe
doc: overview
slug: job-queue
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Очередь заданий в таблице

🌐 **Русский** · [English](overview.en.md)

## Коротко

Таблица как очередь: воркеры захватывают строки без взаимных ожиданий.

## Ключевые идеи

- `UPDLOCK` + `READPAST`.
- Аренда вместо долгой транзакции.
- Минимум один раз — обработчик идемпотентен.

## Минимальный пример

```sql
SELECT TOP (1) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK) WHERE status = 'new' ORDER BY id;
```

## Когда применять, а когда нет

- ✅ Умеренный поток и атомарность с данными.
- ❌ Большой поток и много подписчиков.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | захват задания |
| [2. Production](advanced.ru.md) | аренда, повторы, идемпотентность |
| [3. Масштаб](expert.ru.md) | подвохи и альтернативы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql job-queue level 6` |

## Связанные материалы

- Пререквизиты: [транзакции](../../modules/06-transactions/overview.ru.md)
- Рядом: [upsert](../upsert/overview.ru.md)
- Аналог: [очереди в RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Рецепт: очередь задач с повторами](../../../rabbitmq/recipes/task-queue-with-retries/overview.ru.md)
