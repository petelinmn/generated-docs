---
title: "Транзакции"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 06-transactions
part: 2
levels: [1, 2, 3, 4]
tags: [transaction, isolation-level, mvcc, locks, deadlock]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Транзакции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Транзакция — это группа операторов, которая применяется целиком или не применяется вовсе. PostgreSQL выполняет много транзакций одновременно и разделяет их с помощью MVCC (multiversion concurrency control): писатели создают новые версии строк, читатели видят согласованный снимок. Насколько одна транзакция замечает другую, задаёт уровень изоляции, а конфликты писателей решают блокировки.

## Ключевые идеи

- ACID: атомарность, согласованность, изоляция, долговечность.
- После ошибки транзакция принимает только откат или откат к точке сохранения.
- Уровень по умолчанию — Read Committed: каждый оператор видит то, что было зафиксировано к его началу.
- Repeatable Read держит один снимок на всю транзакцию.
- Serializable отвергает сочетания, которых не дал бы ни один последовательный порядок; приложение повторяет попытку.
- Обычные чтения не блокируются строковыми блокировками; писатели одной строки ждут.
- «Прочитал, посчитал в приложении, записал» теряет обновления, если это не защищено.

## Минимальный пример

```sql
CREATE TABLE accounts (id int PRIMARY KEY, balance int NOT NULL CHECK (balance >= 0));
INSERT INTO accounts VALUES (1, 100), (2, 100);
```

```sql
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance - 500 WHERE id = 2;
-- ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
SELECT 1;
-- ERROR:  current transaction is aborted, commands ignored until end of transaction block
COMMIT;   -- rolls back

SELECT id, balance FROM accounts ORDER BY id;   -- 1 100 | 2 100
```

## Когда применять, а когда нет

- ✅ Несколько изменений, которые должны примениться вместе.
- ✅ Решение на основе только что прочитанных данных.
- ❌ Держать транзакцию открытой в ожидании пользователя или удалённого сервиса.
- ❌ Считать, что уровень по умолчанию защищает любое бизнес-правило.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ACID, `BEGIN`/`COMMIT`, точки сохранения, Read Committed |
| [2. Продвинутая теория](advanced.ru.md) | уровни изоляции, потерянные обновления, блокировки строк, write skew, deadlock |
| [3. Экспертная теория](expert.ru.md) | устройство MVCC, справочник блокировок и настроек, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn postgresql 06-transactions level 5` |
| 6. Тесты | ещё не создан — `/learn postgresql 06-transactions level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [MVCC и VACUUM](../06a-mvcc-and-vacuum/overview.ru.md)
- Пререквизиты: [02 · SQL-запросы](../02-sql-queries/overview.ru.md), [05 · Индексы](../05-indexes/overview.ru.md)
- Дальше: следующий модуль по [дорожной карте PostgreSQL](../../overview.ru.md)
- Взгляд проектировщика: [согласованность и CAP](../../../system-design/modules/07-consistency-and-cap/overview.ru.md), [распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- Из .NET: [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [07 · Представления и функции](../07-views-functions/overview.ru.md)
- [09 · Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)
- [Репликация PostgreSQL](../11-replication/overview.ru.md)
- [Эксплуатация PostgreSQL](../14-operations/overview.ru.md)
- [psycopg: драйвер Python](../../libraries/psycopg/overview.ru.md)
- [Рецепт: миграции схемы](../../recipes/schema-migrations/overview.ru.md)
- [Рецепт: transactional outbox](../../recipes/outbox/overview.ru.md)
- [Проект: сервис склада](../../projects/inventory-service/overview.ru.md)
- [MSSQL: транзакции и блокировки](../../../mssql/modules/06-transactions/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- Изменение данных в ClickHouse: [Изменение данных и движки семейства MergeTree](../../../clickhouse/modules/08-updates-deletes-and-engines/overview.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
- [11 · Надёжность (Rust databases)](../../../rust-databases/modules/11-reliability/overview.ru.md)
- [12 · Конкурентность (SQLAlchemy)](../../../sqlalchemy/modules/12-concurrency/overview.ru.md)
