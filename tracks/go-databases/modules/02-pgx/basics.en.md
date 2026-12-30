---
title: "02 · pgx: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-database-sql/basics.en.md) · **Time:** ~2 h

## What this module is about

In `database/sql` every selection is a `Next`/`Scan` loop, and arrays and `jsonb` need workarounds. If the database is PostgreSQL only, the native pgx interface is more convenient. By the end of the module the reader can:

- run queries through `pgx.Conn`;
- collect rows into structs;
- work with arrays, `jsonb` and time;
- recognise "not found".

## Model: a query and a collector

```mermaid
flowchart LR
  Q["conn.Query"] --> R["pgx.Rows"] --> C["pgx.CollectRows(rows, scanner)"] --> S["[]T"]
```

A **collector** (`CollectRows`) walks the rows, converts each with a scanner function and closes the result.

| Scanner | Result |
|---|---|
| `pgx.RowTo[T]` | one column |
| `pgx.RowToStructByName[T]` | a struct by column names |
| `pgx.RowToStructByPos[T]` | a struct by order |
| `pgx.RowToMap` | `map[string]any` |

## Setup

The same PostgreSQL server and module as in [module 01](../01-database-sql/basics.en.md). The outputs were obtained on PostgreSQL 17 and pgx 5.14.

## Queries and types

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID        int
	Name      string
	Tags      []string
	Attrs     map[string]any
	CreatedAt time.Time `db:"created_at"`
}

func main() {
	ctx := context.Background()
	conn, err := pgx.Connect(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close(ctx)

	_, err = conn.Exec(ctx, `DROP TABLE IF EXISTS goods;
		CREATE TABLE goods (
			id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
			name text NOT NULL UNIQUE,
			tags text[] NOT NULL DEFAULT '{}',
			attrs jsonb NOT NULL DEFAULT '{}',
			created_at timestamptz NOT NULL DEFAULT '2026-12-30 09:00+00')`)
	if err != nil {
		log.Fatal(err)
	}
	_, err = conn.Exec(ctx, "INSERT INTO goods (name, tags, attrs) VALUES ($1, $2, $3), ($4, $5, $6)",
		"Sencha", []string{"green", "japan"}, map[string]any{"grams": 100},
		"Assam", []string{"black"}, map[string]any{"grams": 250})
	if err != nil {
		log.Fatal(err)
	}

	rows, _ := conn.Query(ctx, "SELECT id, name, tags, attrs, created_at FROM goods ORDER BY id")
	products, err := pgx.CollectRows(rows, pgx.RowToStructByName[Product])
	if err != nil {
		log.Fatal(err)
	}
	for _, p := range products {
		fmt.Println(p.ID, p.Name, p.Tags, p.Attrs, p.CreatedAt.UTC().Format(time.DateTime))
	}

	rows, _ = conn.Query(ctx, "SELECT name FROM goods WHERE $1 = ANY(tags)", "black")
	names, err := pgx.CollectRows(rows, pgx.RowTo[string])
	fmt.Println(names, err)

	rows, _ = conn.Query(ctx, "SELECT name FROM goods WHERE id = $1", 99)
	_, err = pgx.CollectExactlyOneRow(rows, pgx.RowTo[string])
	fmt.Println(errors.Is(err, pgx.ErrNoRows), err)
}
```

```text
1 Sencha [green japan] map[grams:100] 2026-12-30 09:00:00
2 Assam [black] map[grams:250] 2026-12-30 09:00:00
[Assam] <nil>
true no rows in result set
```

Walkthrough:

- `pgx.Connect` opens one connection; the pool is the subject of module 03.
- `[]string` went into `text[]`, `map` into `jsonb`, and back the same way.
- Numbers inside `map[string]any` arrive as `float64`.
- A field is matched to a column by name ignoring case and underscores; the `db:"created_at"` tag sets the name explicitly and is needed when it differs from the field name.
- A `Query` error may be left unchecked if the rows go straight to a collector: it returns it.
- `CollectExactlyOneRow` returns `pgx.ErrNoRows` when there are no rows, and an error when there is more than one.

## Matching fields to columns

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

type Short struct {
	ID    int
	Name  string
	Extra string
}

func main() {
	ctx := context.Background()
	conn, _ := pgx.Connect(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer conn.Close(ctx)

	rows, _ := conn.Query(ctx, "SELECT id, name FROM goods ORDER BY id LIMIT 1")
	_, err := pgx.CollectRows(rows, pgx.RowToStructByName[Short])
	fmt.Println(err)

	rows, _ = conn.Query(ctx, "SELECT id, name FROM goods ORDER BY id LIMIT 1")
	lax, err := pgx.CollectRows(rows, pgx.RowToStructByNameLax[Short])
	fmt.Printf("%+v %v\n", lax, err)

	var nickname *string
	err = conn.QueryRow(ctx, "SELECT NULL::text").Scan(&nickname)
	fmt.Println(nickname, err)
}
```

```text
cannot find field Extra in returned row
[{ID:1 Name:Sencha Extra:}] <nil>
<nil> <nil>
```

- `RowToStructByName` is strict: an extra field without a column is an error. That catches typos.
- `…Lax` leaves such a field zero.
- `NULL` is read into a pointer.

## When to use

**pgx fits** services on PostgreSQL: performance, types, `COPY`, `LISTEN`.

**Not needed** if the service must work with different databases.

| | `database/sql` + pgx/stdlib | pgx directly |
|---|---|---|
| Interface | standard | its own |
| Collecting into structs | by hand | `CollectRows` |
| Arrays, `jsonb` | limited | directly |
| batch, `COPY`, `LISTEN` | none | available |

## Try it yourself

<details>
<summary>Remove the `db:"created_at"` tag. What happens?</summary>


Nothing changes: without a tag case and underscores are ignored, so `CreatedAt` matches `created_at`.


</details>

<details>
<summary>What does `CollectExactlyOneRow` return if the query gave two rows?</summary>


The `pgx.ErrTooManyRows` error.


</details>

## Beginner mistakes

- ❌ Using one `*pgx.Conn` from several goroutines → ✅ a pool.
- ❌ Not checking the collector's error → ✅ it is the only place where a query error is visible.
- ❌ `SELECT *` with `RowToStructByName` → ✅ list the columns: a new column breaks collection.

## Summary

- `Query` + `CollectRows` replace the reading loop.
- PostgreSQL types map to Go types.
- Strict matching by name protects from mistakes.

**Next:** one connection will not survive parallel queries. A pool and timeouts are needed — [module 03](../03-pool-and-context/overview.en.md).

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [Generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [pgx](https://pkg.go.dev/github.com/jackc/pgx/v5)
- [CollectRows](https://pkg.go.dev/github.com/jackc/pgx/v5#CollectRows)
- [pgtype](https://pkg.go.dev/github.com/jackc/pgx/v5/pgtype)
