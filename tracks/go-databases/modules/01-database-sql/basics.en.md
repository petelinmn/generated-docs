---
title: "01 · database/sql: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md), [errors in Go](../../../golang/modules/05-errors/basics.en.md) · **Time:** ~2 h

## What this module is about

The online shop "Tea Stall" needs to store products in PostgreSQL. The standard library offers the `database/sql` package for this; the first acquaintance was in [module 13 of the Go track](../../../golang/modules/13-databases/basics.en.md). By the end of the module the reader can:

- connect and run queries;
- read one row and many rows;
- handle `NULL` and "not found";
- avoid losing connections.

## Model: interface, driver, pool

```mermaid
flowchart LR
  A["your code"] --> S["database/sql: *sql.DB (pool)"]
  S --> D["driver: pgx/stdlib"]
  D --> C1["connection"] --> P["PostgreSQL"]
  D --> C2["connection"] --> P
```

A **driver** knows the protocol of a particular database and registers itself on import. The **pool** keeps open connections and hands them out for the duration of a query.

## Setup

A PostgreSQL server in Docker:

```bash
docker run --name learn-godb -e POSTGRES_PASSWORD=postgres -p 127.0.0.1:55432:5432 -d postgres:17-alpine
```

A Go module:

```bash
go mod init learn && go get github.com/jackc/pgx/v5@v5.14
```

The outputs were obtained on PostgreSQL 17 (a portable build without Docker) and pgx 5.14.

## First queries

```go
package main

import (
	"context"
	"database/sql"
	"errors"
	"fmt"
	"log"

	_ "github.com/jackc/pgx/v5/stdlib" // registers the "pgx" driver
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID    int
	Name  string
	Price int
}

func main() {
	ctx := context.Background()
	db, err := sql.Open("pgx", dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if err := db.PingContext(ctx); err != nil { // Open does not connect
		log.Fatal(err)
	}

	_, err = db.ExecContext(ctx, `DROP TABLE IF EXISTS products;
		CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, price int NOT NULL)`)
	if err != nil {
		log.Fatal(err)
	}
	for _, p := range []Product{{Name: "Sencha", Price: 450}, {Name: "Assam", Price: 320}} {
		var id int
		err := db.QueryRowContext(ctx,
			"INSERT INTO products (name, price) VALUES ($1, $2) RETURNING id", p.Name, p.Price).Scan(&id)
		if err != nil {
			log.Fatal(err)
		}
		fmt.Println("inserted", id)
	}

	rows, err := db.QueryContext(ctx, "SELECT id, name, price FROM products WHERE price > $1 ORDER BY id", 100)
	if err != nil {
		log.Fatal(err)
	}
	defer rows.Close()
	for rows.Next() {
		var p Product
		if err := rows.Scan(&p.ID, &p.Name, &p.Price); err != nil {
			log.Fatal(err)
		}
		fmt.Printf("%+v\n", p)
	}
	if err := rows.Err(); err != nil { // iteration may stop because of an error
		log.Fatal(err)
	}

	var name string
	err = db.QueryRowContext(ctx, "SELECT name FROM products WHERE id = $1", 99).Scan(&name)
	fmt.Println(errors.Is(err, sql.ErrNoRows), err)
}
```

```text
inserted 1
inserted 2
{ID:1 Name:Sencha Price:450}
{ID:2 Name:Assam Price:320}
true sql: no rows in result set
```

Walkthrough:

- The blank import `_ ".../stdlib"` is needed only to register the `pgx` driver.
- `ExecContext` is a query with no rows in the answer.
- `QueryRowContext(...).Scan` is one row; `RETURNING` gives the generated `id`.
- `QueryContext` is many rows: `Next`, `Scan`, then `Err`.
- `Scan` receives pointers in column order.
- "Nothing found" is the `sql.ErrNoRows` error, for `QueryRow` only.
- `$1`, `$2` are PostgreSQL notation; other databases differ.

## NULL

```go
package main

import (
	"database/sql"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	const query = "SELECT NULL::text, 7::int"
	var plain string
	var n int
	fmt.Println(db.QueryRow(query).Scan(&plain, &n))

	var a sql.NullString
	var b sql.Null[int]
	err := db.QueryRow(query).Scan(&a, &b)
	fmt.Println(err, a.Valid, b.Valid, b.V)

	var p *string
	err = db.QueryRow(query).Scan(&p, &n)
	fmt.Println(err, p == nil, n)
}
```

```text
sql: Scan error on column index 0, name "text": converting NULL to string is unsupported
<nil> false true 7
<nil> true 7
```

A plain `string` cannot hold the absence of a value. The choice is `sql.NullString`, the generic `sql.Null[T]` or a pointer.

## Unclosed rows

While `Rows` are neither closed nor read to the end, the connection is busy. A pool of one connection shows it at once.

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"time"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()
	db.SetMaxOpenConns(1)

	rows, _ := db.Query("SELECT generate_series(1, 3)")
	rows.Next() // read one row and forget about the rest

	second := func() {
		ctx, cancel := context.WithTimeout(context.Background(), 500*time.Millisecond)
		defer cancel()
		var one int
		err := db.QueryRowContext(ctx, "SELECT 1").Scan(&one)
		fmt.Println("second query:", one, err)
	}
	second()
	fmt.Println("in use:", db.Stats().InUse)
	rows.Close()
	second()
}
```

```text
second query: 0 context deadline exceeded
in use: 1
second query: 1 <nil>
```

In a real service the same mistake looks like "everything hangs under load". The rule: `defer rows.Close()` right after checking the error.

## When to use

**Fits:** simple services, tools, code that may work with different DBMSs, libraries that accept `*sql.DB`.

**Not the best choice:** heavy use of PostgreSQL features (`COPY`, `LISTEN`, batch).

| Option | You write SQL | Types checked | Tied to a DBMS |
|---|---|---|---|
| `database/sql` | yes | at run time | weakly |
| pgx | yes | at run time | PostgreSQL |
| sqlc | yes | at generation | the chosen one |
| GORM | not necessarily | partly at compile time | weakly |

## Try it yourself

<details>
<summary>What does the first example print with the condition `price > 1000`?</summary>


Two `inserted` lines, no product lines and the `ErrNoRows` line: an empty `Query` result is not an error.


</details>

<details>
<summary>What happens if the `_` driver import is removed?</summary>


`sql.Open` returns the error `sql: unknown driver "pgx"`.


</details>

## Beginner mistakes

- ❌ `sql.Open` for every query → ✅ one `*sql.DB` per application.
- ❌ Values inside the SQL text → ✅ parameters.
- ❌ A forgotten `rows.Close()` → ✅ `defer`.
- ❌ A skipped `rows.Err()` → ✅ check after the loop.

## Summary

- `*sql.DB` is a pool.
- `Exec`, `QueryRow`, `Query` are the three main calls.
- `NULL` and "no rows" are handled explicitly.
- Unclosed rows hold a connection.

**Next:** `database/sql` takes only what is common to all databases. PostgreSQL features are opened by the native pgx interface — [module 02](../02-pgx/overview.en.md).

## Related materials

- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing relational databases](https://go.dev/doc/database/)
- [pgx stdlib](https://pkg.go.dev/github.com/jackc/pgx/v5/stdlib)
