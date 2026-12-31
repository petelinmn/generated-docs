---
title: "Exercises: 05 · sqlc"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 05 · sqlc

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A new query

**Task:** write a query increasing the stock and returning the new value.

<details>
<summary>Solution</summary>


```sql
-- name: Restock :one
UPDATE products SET stock = stock + sqlc.arg(quantity)
WHERE id = sqlc.arg(id)
RETURNING stock;
```


</details>

## 2. A list by identifiers

**Task:** select products by a list of identifiers.

<details>
<summary>Solution</summary>


```sql
-- name: ProductsByIDs :many
SELECT * FROM products WHERE id = ANY(sqlc.arg(ids)::bigint[]) ORDER BY id;
```


</details>

## 3. A replacement in a test

**Task:** check a handler without a database.

<details>
<summary>Hint</summary>


The `Querier` interface.


</details>

<details>
<summary>Solution</summary>


```go
type fake struct{ db.Querier }

func (fake) GetProduct(context.Context, int64) (db.Product, error) {
	return db.Product{}, pgx.ErrNoRows
}
```

The embedded interface allows implementing only the needed method. The queries themselves are checked on a real database.


</details>
