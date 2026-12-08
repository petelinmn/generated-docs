---
title: "Изменение данных и движки семейства MergeTree: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Изменение данных и движки семейства MergeTree: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree: части и слияния](../03-mergetree-and-primary-key/basics.ru.md) · **Время:** ~1 ч

## Мутации

`ALTER TABLE … UPDATE` и `ALTER TABLE … DELETE` называются **мутациями**. Сервер переписывает затронутые части в новые. Команда по умолчанию возвращается сразу, а работа идёт в фоне (`mutations_sync = 0`).

```sql
CREATE TABLE tickets (id UInt32, state String) ENGINE = MergeTree ORDER BY id;
INSERT INTO tickets VALUES (1, 'new'), (2, 'new'), (3, 'new');

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'tickets' AND active;

ALTER TABLE tickets UPDATE state = 'done' WHERE id = 2 SETTINGS mutations_sync = 2;
ALTER TABLE tickets DELETE WHERE id = 3 SETTINGS mutations_sync = 2;

SELECT * FROM tickets ORDER BY id;

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'tickets' AND active;
```

```text
┌─name──────┐
│ all_1_1_0 │
└───────────┘
┌─id─┬─state─┐
│  1 │ new   │
│  2 │ done  │
└────┴───────┘
┌─name────────┐
│ all_1_1_0_3 │
└─────────────┘
```

Имя части изменилось: появилась новая часть с номером мутации в конце. Менять колонки, входящие в ключ сортировки или партиционирования, нельзя.

## Легковесный DELETE

`DELETE FROM … WHERE` помечает строки скрытой колонкой. Запросы их сразу не видят, а физически они исчезают при следующих слияниях.

```sql
CREATE TABLE events (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO events SELECT number FROM numbers(100000);

DELETE FROM events WHERE id < 10;

SELECT count() AS visible FROM events;
SELECT sum(rows) AS stored FROM system.parts
WHERE database = currentDatabase() AND table = 'events' AND active;
```

```text
┌─visible─┐
│   99990 │
└─────────┘
┌─stored─┐
│ 100000 │
└────────┘
```

## Новые версии вместо изменений

`ReplacingMergeTree(версия)` при слиянии оставляет из строк с одинаковым `ORDER BY` ту, у которой версия больше. Обновление — это обычная вставка.

```sql
CREATE TABLE profiles (id UInt32, city String, updated UInt32)
ENGINE = ReplacingMergeTree(updated) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1);
INSERT INTO profiles VALUES (1, 'Rome', 2);

SELECT * FROM profiles ORDER BY updated;
SELECT * FROM profiles FINAL;
```

```text
┌─id─┬─city─┬─updated─┐
│  1 │ Oslo │       1 │
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
┌─id─┬─city─┬─updated─┐
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
```

Без `FINAL` видны обе версии, пока фоновое слияние их не объединит. `FINAL` объединяет их во время запроса. Тот же результат можно получить агрегацией:

```sql
SELECT id, argMax(city, updated) AS city
FROM profiles
GROUP BY id;
```

```text
┌─id─┬─city─┐
│  1 │ Rome │
└────┴──────┘
```

## Удалить целый период

Если данные уходят целыми месяцами, партиционируй по месяцу: `DROP PARTITION` удаляет части целиком, ничего не переписывая.

```sql
CREATE TABLE metrics (day Date, v UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(day) ORDER BY day;
INSERT INTO metrics VALUES ('2026-10-15', 1), ('2026-11-15', 2);

ALTER TABLE metrics DROP PARTITION 202610;
SELECT * FROM metrics;
```

```text
┌────────day─┬─v─┐
│ 2026-11-15 │ 2 │
└────────────┴───┘
```

## Ошибки новичка

- Считать, что `ALTER TABLE UPDATE` уже применён, как только команда вернулась.
- Читать `ReplacingMergeTree` без `FINAL` и получить дубли в отчёте.
- Принимать `ORDER BY` за уникальный первичный ключ.
- Удалять старые данные мутацией вместо `DROP PARTITION` или TTL.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Загрузка данных](../05-inserting-data/basics.ru.md) — повторные вставки и дедупликация

## Источники

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Lightweight DELETE](https://clickhouse.com/docs/sql-reference/statements/delete)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
