---
title: "05 · sqlc: advanced"
lang: en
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

# 05 · sqlc: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## JOIN and aggregates

A separate schema: orders refer to products.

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

- `sqlc.embed(p)` puts all columns of a table into a nested `Product` struct.
- A gotcha: `Quantity` is generated as `int64`, but for a product without orders `sum` gives `NULL`, and the call fails with `cannot scan NULL into *int64`. The fix belongs in the query: `coalesce(sum(o.quantity), 0)::bigint AS quantity`.

## Checking in CI

`sqlc diff` reports generated files lagging behind SQL; `sqlc vet` runs query check rules. Migrations can be given instead of `schema.sql`: sqlc understands goose and migrate files.

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [Transactions](../04-transactions/overview.en.md)
- [GORM](../06-gorm/overview.en.md)
- [Code generation in Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Embedding structs](https://docs.sqlc.dev/en/stable/howto/embedding.html)
- [sqlc vet](https://docs.sqlc.dev/en/stable/howto/vet.html)
- [Modifying the database schema](https://docs.sqlc.dev/en/stable/howto/ddl.html)
