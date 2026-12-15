---
title: "Изменение данных: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Изменение данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблица `items` со столбцом `id` типа identity, уникальным `sku` и `NOT NULL`-полями; `staging` — временная таблица для загрузки.

## INSERT

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen',10,1.50), ('B2','Book',5,12.00), ('C3','Lamp',2,30.00) RETURNING id, sku;
```

```text
 id | sku
----+-----
  1 | A1
  2 | B2
  3 | C3
(3 rows)
```

Один запрос добавил три строки, `RETURNING` вернул сгенерированные `id`. Пропущенные столбцы получают `DEFAULT`:

```sql
INSERT INTO items (sku, title, price) VALUES ('D4','Cable',3.00) RETURNING *;
```

```text
 id | sku | title | qty | price | updated_at
----+-----+-------+-----+-------+------------
  4 | D4  | Cable |   0 |  3.00 |
(1 row)
```

`qty` стало 0, `updated_at` — `NULL`. Столбец `GENERATED ALWAYS AS IDENTITY` нельзя задать вручную без `OVERRIDING SYSTEM VALUE`:

```sql
INSERT INTO items (id, sku, title, price) VALUES (100,'X','x',1);
```

```text
ERROR:  cannot insert a non-DEFAULT value into column "id"
DETAIL:  Column "id" is an identity column defined as GENERATED ALWAYS.
HINT:  Use OVERRIDING SYSTEM VALUE to override.
```

Нарушение уникальности отвергается:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen again',1,1.50);
```

```text
ERROR:  duplicate key value violates unique constraint "items_sku_key"
DETAIL:  Key (sku)=(A1) already exists.
```

## UPDATE

```sql
UPDATE items SET qty = qty - 1 WHERE sku = 'B2' RETURNING sku, qty;
```

```text
 sku | qty
-----+-----
 B2  |   4
(1 row)
```

Без `WHERE` меняются все строки:

```sql
UPDATE items SET price = price * 1.1 RETURNING sku, price;
```

```text
 sku | price
-----+-------
 C3  | 33.00
 D4  |  3.30
 A1  |  1.76
 B2  | 13.20
(4 rows)
```

## DELETE

```sql
DELETE FROM items WHERE qty = 0 RETURNING sku;
```

```text
 sku
-----
 D4
(1 row)
```

## Транзакция и откат

```sql
BEGIN;
DELETE FROM items;
SELECT count(*) FROM items;
ROLLBACK;
SELECT count(*) FROM items;
```

```text
 count
-------
     0
(1 row)

 count
-------
     4
(1 row)
```

Внутри транзакции `DELETE` опустошил таблицу (0 строк), `ROLLBACK` вернул данные (4 строки).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
