---
title: "Упражнения: mergeTree и первичный ключ"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Упражнения: mergeTree и первичный ключ

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Прочитать имена частей

**Задача:** Создай таблицу с партиционированием по месяцу, останови слияния, сделай три вставки (январь, февраль, снова январь) и выведи имена активных частей. Объясни номера.

**Ожидаемый результат:**

```text
┌─name─────────┐
│ 202601_1_1_0 │
│ 202601_3_3_0 │
│ 202602_2_2_0 │
└──────────────┘
```

<details><summary>Подсказка</summary>

Номер блока вставки сквозной для таблицы, а не для партиции.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE visits (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
SYSTEM STOP MERGES visits;

INSERT INTO visits VALUES ('2026-01-10');
INSERT INTO visits VALUES ('2026-02-10');
INSERT INTO visits VALUES ('2026-01-11');

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'visits' AND active
ORDER BY name;
```

```text
┌─name─────────┐
│ 202601_1_1_0 │
│ 202601_3_3_0 │
│ 202602_2_2_0 │
└──────────────┘
```

Январские части — блоки 1 и 3, февральская — блок 2; уровень 0, потому что слияний не было.

</details>

## 2. 🟡 Выбрать ключ

**Задача:** Запросы всегда фильтруют по `tenant` (10 значений) и диапазону `id`. Загрузи миллион строк в таблицу с `ORDER BY (tenant, id)` и проверь, что фильтр `tenant = 3 AND id < 1000` читает не более двух гранул.

**Ожидаемый результат:**

```text
┌─at_most_two_granules─┐
│                    1 │
└──────────────────────┘
```

<details><summary>Подсказка</summary>

`marks` в `EXPLAIN ESTIMATE` — это гранулы.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE tenants (tenant UInt8, id UInt32) ENGINE = MergeTree ORDER BY (tenant, id);
INSERT INTO tenants SELECT number % 10, number FROM numbers(1000000);
OPTIMIZE TABLE tenants FINAL;

SELECT marks <= 2 AS at_most_two_granules
FROM (EXPLAIN ESTIMATE SELECT count(id) FROM tenants WHERE tenant = 3 AND id < 1000);
```

```text
┌─at_most_two_granules─┐
│                    1 │
└──────────────────────┘
```

Обе колонки ключа сужают диапазон, поэтому из ~123 гранул остаются одна-две.

</details>

## 3. 🔴 Сменить ключ без потери данных

**Задача:** Есть таблица `old_log` с `ORDER BY id`. Пересоздай её с `ORDER BY (level, id)` под тем же именем и проверь, что строки на месте и ключ новый.

**Ожидаемый результат:**

```text
┌─sorting_key─┬─total_rows─┐
│ level, id   │       1000 │
└─────────────┴────────────┘
```

<details><summary>Подсказка</summary>

`EXCHANGE TABLES a AND b` атомарно меняет имена.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE old_log (id UInt32, level String) ENGINE = MergeTree ORDER BY id;
INSERT INTO old_log SELECT number, if(number % 10 = 0, 'error', 'info') FROM numbers(1000);

CREATE TABLE new_log AS old_log ENGINE = MergeTree ORDER BY (level, id);
INSERT INTO new_log SELECT * FROM old_log;
EXCHANGE TABLES old_log AND new_log;
DROP TABLE new_log;

SELECT sorting_key, total_rows FROM system.tables
WHERE database = currentDatabase() AND name = 'old_log';
```

```text
┌─sorting_key─┬─total_rows─┐
│ level, id   │       1000 │
└─────────────┴────────────┘
```

Пока идёт перенос, новые вставки в старую таблицу нужно остановить или дублировать.

</details>
