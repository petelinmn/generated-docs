---
title: "05 · sqlc: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pgx/basics.en.md), [module 04](../04-transactions/basics.en.md) · **Time:** ~1.5 h

## What this module is about

With pgx every "Tea Stall" query needs a struct, an argument list and a `Scan`. A column was added, the `Scan` was forgotten, and the error surfaces at run time. **sqlc** writes this code from SQL itself and checks queries against the schema in advance. By the end of the module the reader can:

- describe a schema and queries;
- generate code and call it;
- use it in a transaction.

## Model: a translator at build time

**Code generation** is a program writing source code before compilation.

```mermaid
flowchart LR
  S[schema.sql] --> C[sqlc generate]
  Q[query.sql] --> C
  C --> G["db/*.go"]
  G --> A[your program]
```

Unlike an ORM, nothing is built at run time: the program contains ordinary pgx calls.

## Setup

Install sqlc and create a module:

```bash
go install github.com/sqlc-dev/sqlc/cmd/sqlc@v1.32.0
go mod init demo
go get github.com/jackc/pgx/v5
```

PostgreSQL is the same as in [module 01](../01-database-sql/basics.en.md), on port 55432.

Three files in the module root. `sqlc.yaml`:

```yaml
version: "2"
sql:
  - engine: "postgresql"
    schema: "schema.sql"
    queries: "query.sql"
    gen:
      go:
        package: "db"
        out: "db"
        sql_package: "pgx/v5"
        emit_interface: true
```

`schema.sql`:

```sql
CREATE TABLE products (
    id          bigserial PRIMARY KEY,
    name        text NOT NULL UNIQUE,
    price       int  NOT NULL,
    stock       int  NOT NULL DEFAULT 0,
    description text
);
```

`query.sql`:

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

## Generation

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

- `:one` means the method returns one row, `:many` a slice, `:execrows` the number of changed rows; there is also `:exec`.
- `emit_interface` added the `Querier` interface in `querier.go`: handy to replace in tests.

The table model:

```bash
sed -n '/^import/,$p' db/models.go
```

```text
import (
	"github.com/jackc/pgx/v5/pgtype"
)

type Product struct {
	ID          int64
	Name        string
	Price       int32
	Stock       int32
	Description pgtype.Text
}
```

`description` allows `NULL`, so its type is `pgtype.Text` with a `Valid` field.

## Calling

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"os"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgtype"
	"github.com/jackc/pgx/v5/pgxpool"

	"demo/db"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	schema, err := os.ReadFile("schema.sql")
	if err != nil {
		log.Fatal(err)
	}
	if _, err := pool.Exec(ctx, "DROP TABLE IF EXISTS products; "+string(schema)); err != nil {
		log.Fatal(err)
	}

	queries := db.New(pool)
	for _, p := range []db.CreateProductParams{
		{Name: "Sencha", Price: 450, Stock: 5},
		{Name: "Assam", Price: 300, Stock: 2},
		{Name: "Puer", Price: 900, Stock: 1},
	} {
		created, err := queries.CreateProduct(ctx, p)
		if err != nil {
			log.Fatal(err)
		}
		fmt.Println(created.ID, created.Name, created.Description.Valid)
	}

	all, err := queries.ListProducts(ctx, db.ListProductsParams{MaxPrice: 500})
	fmt.Println(all, err)
	found, err := queries.ListProducts(ctx, db.ListProductsParams{
		MaxPrice: 1000, Search: pgtype.Text{String: "en", Valid: true},
	})
	fmt.Println(found, err)

	_, err = queries.GetProduct(ctx, 99)
	fmt.Println("not found:", errors.Is(err, pgx.ErrNoRows))

	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		q := queries.WithTx(tx)
		for _, id := range []int64{1, 2} {
			rows, err := q.TakeStock(ctx, db.TakeStockParams{ID: id, Quantity: 3})
			if err != nil {
				return err
			}
			if rows == 0 {
				return fmt.Errorf("product %d: not enough stock", id)
			}
		}
		return nil
	})
	fmt.Println(err)
	first, _ := queries.GetProduct(ctx, 1)
	fmt.Println("stock of 1:", first.Stock)
}
```

```text
1 Sencha false
2 Assam false
3 Puer false
[{Assam 300} {Sencha 450}] <nil>
[{Sencha 450}] <nil>
not found: true
product 2: not enough stock
stock of 1: 5
```

Walkthrough:

- Arguments are fields of a `...Params` struct: the order cannot be mixed up.
- `sqlc.narg` is an optional parameter: without a value the search condition is off.
- `GetProduct` returns `pgx.ErrNoRows`, like pgx itself.
- `queries.WithTx(tx)` gives the same methods inside a transaction. The second product was short, and the write-off of the first was rolled back: the stock is 5.

## An error is found before running

If a query names a non-existent field (`title` instead of `name`):

```sql
-- name: GetProduct :one
SELECT id, title FROM products WHERE id = $1;
```

```text
# package db
query.sql:2:12: column "title" does not exist
```

Generation stopped — a program with such a query will not be built from updated code.

## When to use

| Criterion | pgx by hand | sqlc | GORM |
|---|---|---|---|
| who writes SQL | you | you | the library |
| query checking | at run time | at generation | at run time |
| mapping code | by hand | generated | reflection |
| dynamic queries | free | limited | convenient |

## Try it yourself

<details>
<summary>Add an `origin text NOT NULL` column to `schema.sql` and regenerate. What stops building?</summary>


Nothing fails at generation, but an `INSERT` without `origin` is a run time error: sqlc does not check that all `NOT NULL` columns are filled. An `Origin` field appears in the `Product` model.


</details>

<details>
<summary>What changes if `sqlc.narg` is replaced with `sqlc.arg`?</summary>


The parameter becomes a required `string`, and you have to treat the empty string as "no filter" yourself.


</details>

## Beginner mistakes

- ❌ Editing files in `db/` → ✅ change the SQL and generate again.
- ❌ Forgetting to regenerate after a schema change → ✅ `sqlc diff` in CI.
- ❌ `SELECT *` where two fields are needed → ✅ list them: you get an exact type.
- ❌ Calling `queries` inside a transaction → ✅ `queries.WithTx(tx)`.

## Summary

- SQL stays SQL, the mapping code is generated.
- The annotation sets the kind of result.
- Wrong names are caught in advance.
- Transactions go through `WithTx`.

**Next:** another approach where SQL is not written at all: [module 06](../06-gorm/overview.en.md).

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [Transactions](../04-transactions/overview.en.md)
- [GORM](../06-gorm/overview.en.md)
- [Code generation in Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [sqlc: getting started with PostgreSQL](https://docs.sqlc.dev/en/stable/tutorials/getting-started-postgresql.html)
- [Query annotations](https://docs.sqlc.dev/en/stable/reference/query-annotations.html)
- [Macros](https://docs.sqlc.dev/en/stable/reference/macros.html)
