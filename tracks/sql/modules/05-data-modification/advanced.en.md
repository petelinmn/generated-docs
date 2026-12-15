---
title: "Data modification: advanced"
lang: en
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

# Data modification: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Upsert: ON CONFLICT

An insert that does nothing on a unique-key conflict:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen again',1,1.50) ON CONFLICT (sku) DO NOTHING RETURNING id;
```

```text
 id
----
(0 rows)
```

(`RETURNING` returned nothing: the row was not inserted.) Or updates the existing one; `EXCLUDED` holds the values that were attempted:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen',5,1.60) ON CONFLICT (sku) DO UPDATE SET qty = items.qty + EXCLUDED.qty, price = EXCLUDED.price RETURNING sku, qty, price;
```

```text
 sku | qty | price
-----+-----+-------
 A1  |  15 |  1.60
(1 row)
```

The operation is atomic: two concurrent upserts will not violate the constraint or lose an update, unlike "`SELECT`, then `INSERT`".

## Changing by another table

Load two products into `staging` and update an existing one:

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

Add only the missing ones:

```sql
INSERT INTO items (sku,title,qty,price) SELECT sku,title,qty,price FROM staging s WHERE NOT EXISTS (SELECT 1 FROM items i WHERE i.sku = s.sku) RETURNING sku;
```

```text
 sku
-----
 E5
(1 row)
```

Deleting by a joined table:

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

`MERGE` combines insert, update and (in 17) delete by condition. `RETURNING merge_action()` shows what was done to each row (PostgreSQL 17):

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

`A1` matched and was updated, `E5` was absent and inserted.

## A data-modifying CTE

`DELETE ... RETURNING` inside `WITH` carries the deleted rows further:

```sql
WITH moved AS (DELETE FROM items WHERE sku = 'E5' RETURNING *) SELECT sku, title FROM moved;
```

```text
 sku | title
-----+--------
 E5  | Eraser
(1 row)
```

## Gaps in identity

```sql
INSERT INTO items (sku, title, price) VALUES ('Z9', 'Z', -1) RETURNING id;
```

```text
 id
----
 10
(1 row)
```

Sequence values are not rolled back: failed inserts and rollbacks leave "holes"; `Z9` got `id` 10 with few rows. Do not rely on the absence of gaps.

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

`TRUNCATE` quickly empties the whole table without scanning rows; in PostgreSQL it is transactional but locks the table.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
