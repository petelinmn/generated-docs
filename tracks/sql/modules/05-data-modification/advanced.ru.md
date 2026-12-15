---
title: "Изменение данных: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Изменение данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Upsert: ON CONFLICT

Вставка, которая при конфликте по уникальному ключу ничего не делает:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen again',1,1.50) ON CONFLICT (sku) DO NOTHING RETURNING id;
```

```text
 id
----
(0 rows)
```

(`RETURNING` ничего не вернул: строка не вставлена.) Или обновляет существующую; `EXCLUDED` — значения, которые пытались вставить:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen',5,1.60) ON CONFLICT (sku) DO UPDATE SET qty = items.qty + EXCLUDED.qty, price = EXCLUDED.price RETURNING sku, qty, price;
```

```text
 sku | qty | price
-----+-----+-------
 A1  |  15 |  1.60
(1 row)
```

Операция атомарна: два параллельных upsert не нарушат ограничение и не потеряют обновление, в отличие от «`SELECT`, потом `INSERT`».

## Изменение по другой таблице

Загрузим в `staging` два товара и обновим существующий:

```sql
INSERT INTO staging VALUES ('A1','Pen',20,1.55),('E5','Eraser',7,0.80);
```

```sql
UPDATE items i SET qty = s.qty, price = s.price FROM staging s WHERE s.sku = i.sku RETURNING i.sku, i.qty, i.price;
```

```text
 sku | qty | price
-----+-----+-------
 A1  |  20 |  1.55
(1 row)
```

Добавим только отсутствующие:

```sql
INSERT INTO items (sku,title,qty,price) SELECT sku,title,qty,price FROM staging s WHERE NOT EXISTS (SELECT 1 FROM items i WHERE i.sku = s.sku) RETURNING sku;
```

```text
 sku
-----
 E5
(1 row)
```

Удаление по присоединённой таблице:

```sql
DELETE FROM items i USING staging s WHERE s.sku = i.sku AND s.qty < 10 RETURNING i.sku;
```

```text
 sku
-----
 E5
(1 row)
```

## MERGE

`MERGE` объединяет вставку, обновление и (в 17) удаление по условию. `RETURNING merge_action()` показывает, что сделано с каждой строкой (PostgreSQL 17):

```sql
MERGE INTO items i USING staging s ON s.sku = i.sku
  WHEN MATCHED THEN UPDATE SET qty = i.qty + s.qty
  WHEN NOT MATCHED THEN INSERT (sku,title,qty,price) VALUES (s.sku,s.title,s.qty,s.price)
  RETURNING merge_action(), i.sku, i.qty;
```

```text
 merge_action | sku | qty
--------------+-----+-----
 UPDATE       | A1  |  40
 INSERT       | E5  |   7
(2 rows)
```

`A1` совпал и обновился, `E5` отсутствовал и вставлен.

## Изменяющий CTE

`DELETE ... RETURNING` внутри `WITH` переносит удалённые строки дальше:

```sql
WITH moved AS (DELETE FROM items WHERE sku = 'E5' RETURNING *) SELECT sku, title FROM moved;
```

```text
 sku | title
-----+--------
 E5  | Eraser
(1 row)
```

## Пропуски в identity

```sql
INSERT INTO items (sku, title, price) VALUES ('Z9', 'Z', -1) RETURNING id;
```

```text
 id
----
 10
(1 row)
```

Значения последовательности не откатываются: неудачные вставки и откаты оставляют «дыры», `Z9` получил `id` 10 при малом числе строк. Не полагайтесь на отсутствие пропусков.

## TRUNCATE

```sql
TRUNCATE staging;
SELECT count(*) FROM staging;
```

```text
 count
-------
     0
(1 row)
```

`TRUNCATE` быстро очищает всю таблицу, не сканируя строки; в PostgreSQL он транзакционный, но блокирует таблицу.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
