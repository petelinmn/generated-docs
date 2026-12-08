---
title: "Изменение данных и движки семейства MergeTree: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Изменение данных и движки семейства MergeTree: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Следить за мутациями

Мутации выполняются по очереди и видны в `system.mutations`. Ошибка внутри мутации **не возвращается клиенту** асинхронной команды: мутация остаётся незавершённой и повторяется. Её нужно найти и отменить.

```sql
CREATE TABLE acc (id UInt32, v UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO acc SELECT number, 0 FROM numbers(10);

ALTER TABLE acc UPDATE v = throwIf(id = 5) + 1 WHERE 1;
SELECT sleep(1) FORMAT Null;

SELECT command, is_done, latest_fail_reason != '' AS failing
FROM system.mutations
WHERE database = currentDatabase() AND table = 'acc';

SELECT sum(v) AS total FROM acc;

KILL MUTATION WHERE database = currentDatabase() AND table = 'acc' FORMAT Null;
SELECT count() AS mutations FROM system.mutations
WHERE database = currentDatabase() AND table = 'acc';
```

```text
┌─command──────────────────────────────────┬─is_done─┬─failing─┐
│ (UPDATE v = throwIf(id = 5) + 1 WHERE 1) │       0 │       1 │
└──────────────────────────────────────────┴─────────┴─────────┘
┌─total─┐
│     0 │
└───────┘
┌─mutations─┐
│         0 │
└───────────┘
```

`mutations_sync = 1` ждёт завершения на текущем сервере, `2` — на всех репликах; тогда ошибка дойдёт до клиента.

## Легковесный UPDATE

`UPDATE … SET … WHERE` не переписывает части, а создаёт маленькую **часть-заплатку (patch part)** с изменёнными значениями; запросы накладывают её на лету. Документация помечает возможность как бета. Таблице нужны две служебные колонки, включаемые настройками.

```sql
CREATE TABLE stock (id UInt32, qty UInt32) ENGINE = MergeTree ORDER BY id
SETTINGS enable_block_number_column = 1, enable_block_offset_column = 1;
INSERT INTO stock SELECT number, 10 FROM numbers(1000);

UPDATE stock SET qty = 0 WHERE id = 7;

SELECT qty FROM stock WHERE id = 7;
SELECT startsWith(name, 'patch-') AS patch, rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'stock' AND active
ORDER BY patch;
```

```text
┌─qty─┐
│   0 │
└─────┘
┌─patch─┬─rows─┐
│     0 │ 1000 │
│     1 │    1 │
└───────┴──────┘
```

Такой `UPDATE` рассчитан на небольшую долю строк (ориентир документации — до 10% таблицы). Заплатки добавляют работу каждому чтению, пока слияния не встроят их в обычные части; частые мелкие обновления объединяй в один запрос.

## Признак удаления в ReplacingMergeTree

Второй параметр — колонка `UInt8`: строка с `1` и наибольшей версией означает, что ключ удалён. Так удаление приходит из источника обычной вставкой.

```sql
CREATE TABLE users (id UInt32, name String, ver UInt64, is_deleted UInt8)
ENGINE = ReplacingMergeTree(ver, is_deleted) ORDER BY id;

INSERT INTO users VALUES (1, 'Ann', 1, 0), (2, 'Bob', 1, 0);
INSERT INTO users VALUES (2, '', 2, 1);

SELECT id, name FROM users FINAL;
SELECT count() AS stored FROM users;
```

```text
┌─id─┬─name─┐
│  1 │ Ann  │
└────┴──────┘
┌─stored─┐
│      3 │
└────────┘
```

## Сворачивающие движки

`CollapsingMergeTree(sign)` отменяет строку парой: прежняя версия вставляется со знаком `-1`, новая — с `1`. Агрегаты, умноженные на знак, верны **до и после** слияния без `FINAL`.

```sql
CREATE TABLE balance (account UInt32, amount Int64, sign Int8)
ENGINE = CollapsingMergeTree(sign) ORDER BY account;

INSERT INTO balance VALUES (1, 100, 1);
INSERT INTO balance VALUES (1, 100, -1), (1, 150, 1);

SELECT account, sum(amount * sign) AS amount, sum(sign) AS rows
FROM balance
GROUP BY account
HAVING rows > 0;
```

```text
┌─account─┬─amount─┬─rows─┐
│       1 │    150 │    1 │
└─────────┴────────┴──────┘
```

Требование: писатель должен знать прежнее значение строки. Если строки могут приходить не по порядку, берут `VersionedCollapsingMergeTree(sign, version)`:

```sql
CREATE TABLE vbalance (account UInt32, amount Int64, sign Int8, version UInt32)
ENGINE = VersionedCollapsingMergeTree(sign, version) ORDER BY account;

INSERT INTO vbalance VALUES (1, 100, -1, 1);
INSERT INTO vbalance VALUES (1, 100, 1, 1), (1, 150, 1, 2);

SELECT account, amount, version FROM vbalance FINAL;
```

```text
┌─account─┬─amount─┬─version─┐
│       1 │    150 │       2 │
└─────────┴────────┴─────────┘
```

## Частичные обновления

`CoalescingMergeTree` объединяет строки с одним ключом, беря для каждой колонки последнее значение, отличное от `NULL`. Можно присылать только изменившиеся поля.

```sql
CREATE TABLE device (id UInt32, firmware Nullable(String), battery Nullable(UInt8))
ENGINE = CoalescingMergeTree ORDER BY id;

INSERT INTO device VALUES (1, 'v2', NULL);
INSERT INTO device VALUES (1, NULL, 80);

SELECT * FROM device FINAL;
```

```text
┌─id─┬─firmware─┬─battery─┐
│  1 │ v2       │      80 │
└────┴──────────┴─────────┘
```

## Сколько стоит FINAL

`FINAL` сливает части по ключу сортировки во время запроса: читает колонки ключа и версии, даже если они не нужны в ответе. Чтобы он был дешевле:

- фильтруй по префиксу ключа сортировки;
- не дроби таблицу на лишние партиции;
- если строка никогда не меняет партицию, включи `do_not_merge_across_partitions_select_final`;
- не запускай `OPTIMIZE … FINAL` по расписанию на большой таблице: это переписывание всей партиции.

## Лучшие практики

- Проектируй под вставки: новая версия строки вместо изменения.
- Версия должна расти монотонно и приходить из источника.
- Ключ партиции строки не должен меняться.
- Следи за `system.mutations` в мониторинге.
- Одна мутация на много строк лучше многих мутаций по одной.

## Частые ошибки

- `ReplacingMergeTree` без колонки версии при вставках не по порядку.
- Не заметить застрявшую мутацию: за ней стоят все следующие.
- Рассчитывать на `OPTIMIZE FINAL` как на гарантию уникальности.
- Писать пару `-1 / 1` с неточными прежними значениями: суммы уедут навсегда.

## Сравнение с другими треками

| | Мутация | `DELETE FROM` | `UPDATE` (заплатки) | Новая версия |
|---|---|---|---|---|
| Когда видно | после переписывания | сразу | сразу | сразу с `FINAL` |
| Цена записи | высокая | средняя | низкая | как вставка |
| Цена чтения | нет | маска | наложение заплаток | `FINAL` или `argMax` |
| Частота | редко | редко | умеренно | постоянно |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Материализованные представления](../06-materialized-views-and-projections/advanced.ru.md) — они не видят изменений

## Источники

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Avoid mutations](https://clickhouse.com/docs/best-practices/avoid-mutations)
- [ClickHouse: Lightweight UPDATE](https://clickhouse.com/docs/sql-reference/statements/update)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
- [ClickHouse: CollapsingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/collapsingmergetree)
- [ClickHouse: VersionedCollapsingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/versionedcollapsingmergetree)
- [ClickHouse: CoalescingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/coalescingmergetree)
