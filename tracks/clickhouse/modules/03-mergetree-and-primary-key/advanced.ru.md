---
title: "MergeTree и первичный ключ: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# MergeTree и первичный ключ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порядок колонок в ключе

Две таблицы с одними данными и разным порядком ключа: 4 сайта и 50 000 пользователей.

```sql
CREATE TABLE by_site (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (site, user_id);

CREATE TABLE by_user (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (user_id, site);

INSERT INTO by_site
SELECT ['shop', 'blog', 'docs', 'news'][number % 4 + 1], intDiv(number, 4) % 50000, 1
FROM numbers(1000000);
INSERT INTO by_user SELECT * FROM by_site;

OPTIMIZE TABLE by_site FINAL;
OPTIMIZE TABLE by_user FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_site WHERE site = 'shop');
SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_user WHERE site = 'shop');
```

```text
┌─table───┬─parts─┬───rows─┬─marks─┐
│ by_site │     1 │ 254528 │    32 │
└─────────┴───────┴────────┴───────┘
┌─table───┬─parts─┬────rows─┬─marks─┐
│ by_user │     1 │ 1000000 │   123 │
└─────────┴───────┴─────────┴───────┘
```

Фильтр по `site`: при `(site, user_id)` читается около четверти, при `(user_id, site)` — всё. Теперь фильтр по пользователю:

```sql
SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_site WHERE user_id = 7);
SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_user WHERE user_id = 7);
```

```text
┌─table───┬─parts─┬──rows─┬─marks─┐
│ by_site │     1 │ 32768 │     4 │
└─────────┴───────┴───────┴───────┘
┌─table───┬─parts─┬─rows─┬─marks─┐
│ by_user │     1 │ 8192 │     1 │
└─────────┴───────┴──────┴───────┘
```

Ключ `(site, user_id)` помогает и здесь, хотя `user_id` — не префикс: первая колонка имеет всего 4 значения, и внутри каждого диапазона можно искать по второй. Обратный порядок такого не даёт для `site`. Отсюда правило: сначала колонки с меньшим числом различных значений — из тех, по которым действительно фильтруют.

## PRIMARY KEY и ORDER BY

`PRIMARY KEY` может быть префиксом `ORDER BY`: индекс в памяти меньше, а сортировка подробнее. Это нужно в основном движкам, которые объединяют строки с одинаковым ключом сортировки.

```sql
CREATE TABLE totals (site String, day Date, page String, hits UInt64)
ENGINE = SummingMergeTree
PRIMARY KEY (site, day)
ORDER BY (site, day, page);
```

## Партиции

`PARTITION BY` делит таблицу на независимые наборы частей: слияния не пересекают границы партиций. Главная польза — быстро удалить или переместить целый период. Запрос с условием по ключу партиционирования пропускает лишние части.

```sql
CREATE TABLE sales (day Date, amount UInt32)
ENGINE = MergeTree
PARTITION BY toYYYYMM(day)
ORDER BY day;

INSERT INTO sales VALUES ('2026-10-05', 10), ('2026-11-05', 20);
INSERT INTO sales VALUES ('2026-11-06', 30);
OPTIMIZE TABLE sales FINAL;

SELECT partition, count() AS parts, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'sales' AND active
GROUP BY partition
ORDER BY partition;

ALTER TABLE sales DROP PARTITION 202610;

SELECT count() AS rows, sum(amount) AS amount FROM sales;
```

```text
┌─partition─┬─parts─┬─rows─┐
│ 202610    │     1 │    1 │
│ 202611    │     1 │    2 │
└───────────┴───────┴──────┘
┌─rows─┬─amount─┐
│    2 │     50 │
└──────┴────────┘
```

`DROP PARTITION` удаляет части целиком — это несравнимо дешевле, чем удалять строки.

## Слишком много частей

Части появляются быстрее, чем сливаются, когда вставки мелкие или партиций слишком много. Пороги считаются по активным частям одной партиции:

```sql
SELECT name, value
FROM system.merge_tree_settings
WHERE name IN ('parts_to_delay_insert', 'parts_to_throw_insert')
ORDER BY name;
```

```text
┌─name──────────────────┬─value─┐
│ parts_to_delay_insert │ 1000  │
│ parts_to_throw_insert │ 3000  │
└───────────────────────┴───────┘
```

После первого порога вставки искусственно замедляются, после второго отклоняются ошибкой `TOO_MANY_PARTS`. Лечат причину: крупнее пакеты, грубее партиционирование.

## Лучшие практики

- Выписать частые запросы до выбора ключа.
- В ключе 2–4 колонки из фильтров, от низкой кардинальности к высокой.
- Партиционировать по месяцу или не партиционировать вовсе.
- Проверять `EXPLAIN indexes = 1` на данных настоящего объёма.
- Следить за числом активных частей.

## Частые ошибки

- Копировать первичный ключ из транзакционной базы: `ORDER BY id`.
- Партиционировать по значению с тысячами вариантов.
- Пытаться «поменять ключ» у готовой таблицы одной командой.
- Лечить медленный запрос регулярным `OPTIMIZE FINAL`.

## Сравнение с другими треками

| | ClickHouse | PostgreSQL |
|---|---|---|
| Первичный индекс | разреженный, по грануле | B-дерево, по строке |
| Уникальность | не гарантируется | гарантируется |
| Порядок строк на диске | по ключу сортировки | произвольный |
| Обновление | новые части, мутации | новая версия строки |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Партиционирование в PostgreSQL](../../../postgresql/modules/10-partitioning/overview.ru.md)

## Источники

- [ClickHouse: Choosing a primary key](https://clickhouse.com/docs/best-practices/choosing-a-primary-key)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: Custom partitioning key](https://clickhouse.com/docs/engines/table-engines/mergetree-family/custom-partitioning-key)
- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
