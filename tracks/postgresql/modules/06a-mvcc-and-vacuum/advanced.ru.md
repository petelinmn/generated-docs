---
title: "MVCC и VACUUM: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# MVCC и VACUUM: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Долгая транзакция держит мусор

`VACUUM` не может удалить версию, которую ещё может увидеть чей-то снимок. Первый сеанс:

```sql
BEGIN ISOLATION LEVEL REPEATABLE READ;
SELECT sum(qty) FROM stock;   -- 200000
SELECT pg_sleep(8);
SELECT sum(qty) FROM stock;   -- still 200000
COMMIT;
```

Второй сеанс во время паузы:

```sql
UPDATE stock SET qty = qty + 1 WHERE id <= 10000;
SELECT sum(qty) FROM stock;   -- 210000
VACUUM (VERBOSE) stock;
```

```text
tuples: 0 removed, 109040 remain, 10000 are dead but not yet removable
```

Первый сеанс видит прежнюю сумму, поэтому 10000 старых версий убрать нельзя. Горизонт очистки общий для базы: мешает и транзакция, которая эту таблицу не читала.

| Кто держит горизонт | Где смотреть |
|---|---|
| долгие и `idle in transaction` | `pg_stat_activity.backend_xmin`, `xact_start` |
| слоты репликации | `pg_replication_slots.xmin`, `catalog_xmin` |
| подготовленные транзакции | `pg_prepared_xacts` |
| `hot_standby_feedback` на реплике | `pg_stat_replication.backend_xmin` |

Защита — `idle_in_transaction_session_timeout` (по умолчанию 0, выключен).

## Когда срабатывает autovacuum

Таблица очищается, когда мёртвых строк больше, чем `autovacuum_vacuum_threshold + autovacuum_vacuum_scale_factor × reltuples`, то есть по умолчанию 50 + 20 %. Для таблицы в 100 млн строк это 20 млн мёртвых версий. Крупным таблицам порог задают отдельно:

```sql
ALTER TABLE stock SET (autovacuum_vacuum_scale_factor = 0.01,
                       autovacuum_vacuum_threshold = 1000);
```

| Параметр | По умолчанию в 17 |
|---|---|
| `autovacuum_naptime` | 60 с |
| `autovacuum_max_workers` | 3 |
| `autovacuum_vacuum_cost_delay` | 2 мс |
| `vacuum_cost_limit` | 200 |
| `autovacuum_analyze_scale_factor` | 0.1 |
| `autovacuum_vacuum_insert_threshold` / `_scale_factor` | 1000 / 0.2 |

Если autovacuum не успевает, повышают `vacuum_cost_limit` или снижают задержку: лимит делится между работающими воркерами.

## HOT-обновления

HOT (heap-only tuple) — новая версия на той же странице без новых записей в индексах. Условия: не изменены индексированные столбцы (кроме сводных индексов вроде BRIN) и на странице есть место.

```sql
CREATE TABLE hot (id int PRIMARY KEY, qty int, tag text)
  WITH (fillfactor = 80, autovacuum_enabled = false);
CREATE INDEX ON hot (tag);
INSERT INTO hot SELECT g, 0, 't' FROM generate_series(1,1000) g;
UPDATE hot SET qty = 1 WHERE id <= 20;
UPDATE hot SET tag = 'u' WHERE id BETWEEN 500 AND 519;
SELECT pg_sleep(1.5);
SELECT n_tup_upd, n_tup_hot_upd FROM pg_stat_user_tables WHERE relname = 'hot';
```

```text
 n_tup_upd | n_tup_hot_upd
-----------+---------------
        40 |            20
```

Обновления `qty` стали HOT, обновления индексированного `tag` — нет. `fillfactor` оставляет на странице запас.

## Карта видимости и index-only scan

`VACUUM` отмечает страницы, где все версии видны всем. Тогда индексу не нужно заглядывать в таблицу:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM stock WHERE id < 1000;
```

```text
 Index Only Scan using stock_pkey on stock (actual rows=999 loops=1)
   Index Cond: (id < 1000)
   Heap Fetches: 0
```

После `UPDATE stock SET qty=qty WHERE id < 1000` тот же план показывает `Heap Fetches: 1990`: страницы больше не «все видимы». План получен при выключенных `enable_seqscan` и `enable_bitmapscan`.

## Лучшие практики

- Следить за `n_dead_tup`, возрастом транзакций и `age(datfrozenxid)`.
- Держать транзакции короткими.
- Настраивать пороги для крупных и горячих таблиц, а не глобально.
- Массовые удаления заменять [секционированием](../10-partitioning/overview.ru.md) и удалением секции.

## Частые ошибки

- ❌ Увеличить `autovacuum_max_workers` и не поднять лимит стоимости.
- ❌ Искать причину в autovacuum, когда её держит забытый `BEGIN`.
- ❌ Индексировать часто меняющийся столбец без нужды.

## Сравнение с другими треками

В [Oracle](../../../oracle/overview.ru.md) старые версии лежат в undo, в SQL Server — в хранилище версий `tempdb` (или в самой базе при ADR): таблица не распухает, но свои ограничения есть у этих хранилищ.

## Связанные материалы

- [Репликация](../11-replication/overview.ru.md)

## Источники

- [Autovacuum settings](https://www.postgresql.org/docs/17/runtime-config-autovacuum.html)
- [HOT](https://www.postgresql.org/docs/17/storage-hot.html)
- [Visibility map](https://www.postgresql.org/docs/17/storage-vm.html)
