---
title: "Exercises: migrations"
lang: en
track: postgresql
kind: recipe
doc: exercises
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: migrations

🌐 [Русский](exercises.ru.md) · **English**

> In an empty database create `CREATE TABLE products (id int PRIMARY KEY, price int); INSERT INTO products SELECT g, g FROM generate_series(1, 100) g;`

## 1. 🟢 A versioned migration

**Task:** add a column `sku` so that a second run cannot apply twice.

<details><summary>Hint</summary>

A version table and one transaction.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE IF NOT EXISTS schema_migrations (version text PRIMARY KEY);
BEGIN;
INSERT INTO schema_migrations VALUES ('002_sku');
ALTER TABLE products ADD COLUMN sku text;
COMMIT;
```

Insert the record first: on a rerun the error happens before the DDL.

</details>

## 2. 🟡 A check without a long lock

**Task:** forbid negative prices.

<details><summary>Hint</summary>

`NOT VALID`, then `VALIDATE`.

</details>

<details><summary>Solution</summary>

```sql
ALTER TABLE products ADD CONSTRAINT price_nonneg CHECK (price >= 0) NOT VALID;
ALTER TABLE products VALIDATE CONSTRAINT price_nonneg;
```

Run them as separate transactions, otherwise the first step's strong lock is held during validation.

</details>

## 3. 🔴 Rename without downtime

**Task:** move from `price` to `price_cents` while old code keeps working.

<details><summary>Hint</summary>

A new column and a sync trigger.

</details>

<details><summary>Solution</summary>

```sql
ALTER TABLE products ADD COLUMN price_cents int;
CREATE FUNCTION sync_price() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF NEW.price_cents IS NULL OR (TG_OP = 'UPDATE' AND NEW.price IS DISTINCT FROM OLD.price) THEN
        NEW.price_cents := NEW.price;
    ELSE
        NEW.price := NEW.price_cents;
    END IF;
    RETURN NEW;
END $$;
CREATE TRIGGER sync_price BEFORE INSERT OR UPDATE ON products
    FOR EACH ROW EXECUTE FUNCTION sync_price();
UPDATE products SET price_cents = price WHERE price_cents IS NULL;
UPDATE products SET price = 500 WHERE id = 1;        -- old code
UPDATE products SET price_cents = 700 WHERE id = 2;  -- new code
SELECT id, price, price_cents FROM products WHERE id IN (1, 2) ORDER BY id;
```

Both rows are consistent: `500 | 500` and `700 | 700`. Once all the code has switched over, the trigger and `price` are removed in a separate release.

</details>
