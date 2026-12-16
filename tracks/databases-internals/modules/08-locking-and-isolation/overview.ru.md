---
title: "Блокировки и изоляция"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 08-locking-and-isolation
part: 2
levels: [1, 2, 3, 4]
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Блокировки и изоляция

🌐 **Русский** · [English](overview.en.md)

## Коротко

Блокировки согласуют писателей: разделяемая (S) и исключительная (X) совместимы только S с S, а строгая двухфазная блокировка даёт сериализуемость ценой ожиданий. PostgreSQL хранит блокировки строк в самой версии строки и берёт блокировки таблиц; взаимные блокировки находятся в графе ожиданий. Перекос записи, который пропускает изоляция снимков, предотвращают `SERIALIZABLE` (SSI), `FOR UPDATE` или ограничения.

## Ключевые идеи

- Блокировки S/X: совместимы только S с S; строгая 2PL держит их до конца транзакции.
- `FOR UPDATE`, `SKIP LOCKED`, `NOWAIT` — очереди задач без ожидания.
- Блокировки строк PostgreSQL не видны в `pg_locks`: они в `xmax` версии.
- Ожидающий `ALTER TABLE` блокирует и последующие чтения: нужен `lock_timeout`.
- Взаимная блокировка = цикл в графе ожиданий; единый порядок блокировок предотвращает её.
- Перекос записи: на `REPEATABLE READ` дежурных 0; `SERIALIZABLE` отменяет вторую транзакцию.
- Оптимистичная блокировка (`version`) против пессимистичной (`FOR UPDATE`).

## Минимальный пример

```sql
BEGIN;
SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1
  FOR UPDATE SKIP LOCKED;    -- take a job nobody else holds
-- ... process the job ...
COMMIT;
```

```text
BEGIN
 id
----
  1
(1 row)

COMMIT
```

## Когда применять, а когда нет

- ✅ Чтобы строить очереди задач, защищать инварианты и понимать взаимные блокировки.
- ✅ При планировании миграций схемы на живой базе (блокировки таблиц).
- ❌ Как справочник по блокировкам MySQL или SQL Server: их поведение дано по документации и помечено.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | менеджер блокировок S/X, строгая 2PL, `FOR UPDATE`/`SKIP LOCKED`/`NOWAIT`, `pg_locks`, очередь `ALTER TABLE`, advisory-блокировки |
| [2. Продвинутая](advanced.ru.md) | взаимные блокировки, граф ожиданий, перекос записи, SSI, способы защиты инвариантов, оптимистичная блокировка |
| [3. Экспертная](expert.ru.md) | режимы блокировок таблиц и строк, гранулярность, SSI изнутри, сравнение СУБД, код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: MVCC](../07-mvcc/overview.ru.md)
- [Следующий модуль: соединения и оптимизатор](../09-joins-and-optimizer/overview.ru.md)
- [Транзакции и ACID](../06-transactions-and-acid/overview.ru.md)
- [SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Распределённые транзакции](../13-distributed-transactions/overview.ru.md)
- [Операционные системы: синхронизация](../../../operating-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
