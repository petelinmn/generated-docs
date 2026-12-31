---
title: "05 · sqlc: продвинутая теория"
lang: ru
track: go-databases
kind: module
doc: advanced
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## JOIN и агрегаты

Отдельная схема: заказы ссылаются на товары.

```sql
CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id bigserial PRIMARY KEY, product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
```

```sql
-- name: OrdersWithProduct :many
SELECT o.id, o.quantity, sqlc.embed(p)
FROM orders o JOIN products p ON p.id = o.product_id
ORDER BY o.id;

-- name: CountByProduct :many
SELECT p.name, count(o.id) AS orders, sum(o.quantity) AS quantity
FROM products p LEFT JOIN orders o ON o.product_id = p.id
GROUP BY p.name;
```

```bash
sqlc generate
grep -A5 "^type .*Row struct" db/query.sql.go
```

```text
type CountByProductRow struct {
	Name     string
	Orders   int64
	Quantity int64
}

--
type OrdersWithProductRow struct {
	ID       int64
	Quantity int32
	Product  Product
}
```

- `sqlc.embed(p)` кладёт все столбцы таблицы во вложенную структуру `Product`.
- Подвох: `Quantity` сгенерирован как `int64`, но у товара без заказов `sum` даёт `NULL`, и вызов падает с `cannot scan NULL into *int64`. Исправление в запросе: `coalesce(sum(o.quantity), 0)::bigint AS quantity`.

## Проверка в CI

`sqlc diff` сообщает, если сгенерированные файлы отстали от SQL; `sqlc vet` запускает правила проверки запросов. Миграции можно указать вместо `schema.sql`: sqlc понимает файлы goose и migrate.

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Транзакции](../04-transactions/overview.ru.md)
- [GORM](../06-gorm/overview.ru.md)
- [Генерация кода в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [Embedding structs](https://docs.sqlc.dev/en/stable/howto/embedding.html)
- [sqlc vet](https://docs.sqlc.dev/en/stable/howto/vet.html)
- [Modifying the database schema](https://docs.sqlc.dev/en/stable/howto/ddl.html)
