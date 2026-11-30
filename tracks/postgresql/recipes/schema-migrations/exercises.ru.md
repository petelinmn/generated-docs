---
title: "Упражнения: миграции"
lang: ru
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

# Упражнения: миграции

🌐 **Русский** · [English](exercises.en.md)

> В пустой базе создайте `CREATE TABLE products (id int PRIMARY KEY, price int); INSERT INTO products SELECT g, g FROM generate_series(1, 100) g;`

## 1. 🟢 Версионированная миграция

**Задача:** добавьте столбец `sku` так, чтобы повторный запуск не прошёл дважды.

<details><summary>Подсказка</summary>

Таблица версий и одна транзакция.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE IF NOT EXISTS schema_migrations (version text PRIMARY KEY);
BEGIN;
INSERT INTO schema_migrations VALUES ('002_sku');
ALTER TABLE products ADD COLUMN sku text;
COMMIT;
```

Отметку вставляйте первой: при повторе ошибка случится до DDL.

</details>

## 2. 🟡 Проверка без долгой блокировки

**Задача:** запретите отрицательные цены.

<details><summary>Подсказка</summary>

`NOT VALID`, затем `VALIDATE`.

</details>

<details><summary>Решение</summary>

```sql
ALTER TABLE products ADD CONSTRAINT price_nonneg CHECK (price >= 0) NOT VALID;
ALTER TABLE products VALIDATE CONSTRAINT price_nonneg;
```

Выполняйте разными транзакциями, иначе сильная блокировка первого шага держится и во время проверки.

</details>

## 3. 🔴 Переименование без простоя

**Задача:** перейдите с `price` на `price_cents`, сохранив работу старого кода.

<details><summary>Подсказка</summary>

Новый столбец и триггер синхронизации.

</details>

<details><summary>Решение</summary>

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

Обе строки согласованы: `500 | 500` и `700 | 700`. После перевода всего кода триггер и `price` удаляют отдельным релизом.

</details>
