---
title: "05 · sqlc"
lang: en
track: go-databases
kind: module
doc: overview
slug: 05-sqlc
part: 2
levels: [1, 2, 3, 4]
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc

🌐 [Русский](overview.ru.md) · **English**

> sqlc reads a schema and SQL queries and generates typed Go code. SQL is written by hand, `Scan` is not.

## In short

The module covers configuring sqlc, query annotations, generated types, transactions and optional filters.

## Key ideas

- The source of truth is SQL: the schema and the queries.
- A `-- name:` comment sets the method name and the kind of result.
- A wrong column name is found at generation time.
- Nullable columns get separate types.
- Generated code is kept in the repository and not edited.

## Minimal example

```sql
-- name: CreateProduct :one
INSERT INTO products (name, price, stock)
VALUES ($1, $2, $3)
RETURNING *;

-- name: GetProduct :one
SELECT * FROM products WHERE id = $1;

-- name: ListProducts :many
SELECT name, price FROM products
WHERE price <= sqlc.arg(max_price)
  AND (sqlc.narg(search)::text IS NULL OR name ILIKE '%' || sqlc.narg(search) || '%')
ORDER BY name;

-- name: TakeStock :execrows
UPDATE products SET stock = stock - sqlc.arg(quantity)
WHERE id = sqlc.arg(id) AND stock >= sqlc.arg(quantity);
```

```bash
sqlc generate
ls db
grep "^func" db/query.sql.go
```

```text
db.go
models.go
querier.go
query.sql.go
func (q *Queries) CreateProduct(ctx context.Context, arg CreateProductParams) (Product, error) {
func (q *Queries) GetProduct(ctx context.Context, id int64) (Product, error) {
func (q *Queries) ListProducts(ctx context.Context, arg ListProductsParams) ([]ListProductsRow, error) {
func (q *Queries) TakeStock(ctx context.Context, arg TakeStockParams) (int64, error) {
```

## When to use it and when not

| Task | Tool |
|---|---|
| a set of queries known in advance | sqlc |
| a query assembled from parts at run time | a query builder or pgx |
| simple CRUD without wanting to write SQL | an ORM |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | schema and queries in SQL, generation, calling the code |
| [2. Advanced](advanced.en.md) | `NULL`, optional filters, transactions, JOIN |
| [3. Expert](expert.en.md) | generation settings, checking in CI, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 05-sqlc level 5` |
| 6. Tests | not created yet — `/learn go-databases 05-sqlc level 6` |

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [Transactions](../04-transactions/overview.en.md)
- [GORM](../06-gorm/overview.en.md)
- [Code generation in Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)
- [02 · Compile-time checked queries (Rust databases)](../../../rust-databases/modules/02-checked-queries/overview.en.md)
- [05 · Diesel (Rust databases)](../../../rust-databases/modules/05-diesel/overview.en.md)
- [07 · Migrations (Go databases)](../07-migrations/overview.en.md)
