---
title: "01 · database/sql"
lang: en
track: go-databases
kind: module
doc: overview
slug: 01-database-sql
part: 1
levels: [1, 2, 3, 4]
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql

🌐 [Русский](overview.ru.md) · **English**

> `database/sql` is Go's common interface to relational databases. A driver plugs in the particular database, and `*sql.DB` is not a connection but a pool of connections.

## In short

The module covers connecting, running queries, reading rows and `NULL`, parameters, database errors and the main trap — unclosed rows.

## Key ideas

- `sql.Open` does not connect: `PingContext` checks.
- One `*sql.DB` is created per application.
- Values are passed as parameters, not concatenated.
- `Rows` are closed and `rows.Err()` is checked.
- `NULL` needs a special type or a pointer.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| Portable code, any DBMS | `database/sql` |
| PostgreSQL only, its features needed | [pgx](../02-pgx/overview.en.md) |
| Many similar queries | sqlc ([module 05](../05-sqlc/overview.en.md)) |
| Models and relations without SQL | GORM ([module 06](../06-gorm/overview.en.md)) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | drivers, queries, `Scan`, `NULL`, closing rows |
| [2. Advanced](advanced.en.md) | parameters, database errors, prepared statements, a dedicated connection |
| [3. Expert](expert.en.md) | how `*sql.DB` works, type conversions, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 01-database-sql level 5` |
| 6. Tests | not created yet — `/learn go-databases 01-database-sql level 6` |

## Related materials

- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
