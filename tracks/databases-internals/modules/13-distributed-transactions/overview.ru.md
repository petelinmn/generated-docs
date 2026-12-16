---
title: "Распределённые транзакции"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 13-distributed-transactions
part: 3
levels: [1, 2, 3, 4]
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Распределённые транзакции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Атомарная фиксация на нескольких серверах решается двухфазной фиксацией: голосование, затем решение; после «да» участник блокируется, пока не узнает решение (PostgreSQL: `PREPARE TRANSACTION`, переживает аварийный перезапуск и держит блокировки). Альтернативы: сага с компенсациями, outbox с идемпотентностью, Spanner (TrueTime и ожидание фиксации), Calvin (детерминированный порядок).

## Ключевые идеи

- 2PC: фаза подготовки (голосование) и фаза решения; единогласие даёт фиксацию.
- Участник после «да» не вправе передумать: при отказе координатора он блокируется.
- `PREPARE TRANSACTION` держит блокировки и переживает аварийный перезапуск (проверено).
- Сага: компенсации в обратном порядке; изоляции нет.
- Outbox: событие в той же локальной транзакции; доставка «хотя бы раз» + идемпотентный потребитель.
- Spanner: ожидание фиксации ≈ 2ε даёт внешнюю согласованность.
- Calvin: согласовать порядок, а не результат; транзакции детерминированы.

## Минимальный пример

```sql
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
PREPARE TRANSACTION 'tx1';      -- the promise is on disk, locks are held
COMMIT PREPARED 'tx1';          -- the coordinator's decision
```

```text
BEGIN
UPDATE 1
PREPARE TRANSACTION
COMMIT PREPARED
```

## Когда применять, а когда нет

- ✅ Чтобы понимать цену распределённых транзакций и выбирать между 2PC, сагой и событиями.
- ✅ При проектировании шардирования: какие операции потребуют согласования.
- ❌ Как инструкция по эксплуатации Spanner, Calvin или XA: они описаны по литературе и помечены.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | двухфазная фиксация на Python, `PREPARE TRANSACTION`, блокировки и перезапуск, `pg_prepared_xacts` |
| [2. Продвинутая](advanced.ru.md) | сага, outbox, идемпотентность, TrueTime и ожидание фиксации, Calvin, сравнение подходов |
| [3. Экспертная](expert.ru.md) | анализ отказов 2PC, 2PC и консенсус, Percolator, XA, код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: партиционирование и шардирование](../12-partitioning-and-sharding/overview.ru.md)
- [Следующий модуль: другие индексные структуры](../14-other-index-structures/overview.ru.md)
- [Транзакции и ACID](../06-transactions-and-acid/overview.ru.md)
- [WAL и восстановление](../04-wal-and-recovery/overview.ru.md)
- [Репликация](../11-replication/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Spanner и NewSQL](../../../distributed-systems/modules/14-spanner-and-newsql/overview.ru.md)
