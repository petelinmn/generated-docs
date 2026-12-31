---
title: "13 · Databases"
lang: en
track: golang
kind: module
doc: overview
slug: 13-databases
part: 2
levels: [1, 2, 3, 4]
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-07
---

# 13 · Databases

🌐 [Русский](overview.ru.md) · **English**

> `database/sql` is the common interface to SQL databases: the driver is plugged in separately and the connection pool is built in. Most trouble comes from unclosed `rows` and transactions.

## In short

Queries, `NULL`, injection, transactions and pool exhaustion were checked by running Go 1.27 with the `modernc.org/sqlite` 1.64.0 driver (pure Go SQLite, no cgo).

## Key ideas

- `*sql.DB` is a connection pool, not a connection.
- Values go as parameters, not concatenation.
- Close `rows`, check `rows.Err()`.
- `defer tx.Rollback()` right after beginning.
- Inside a transaction use only `tx`.

## Minimal example

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func count(db *sql.DB, query string, args ...any) (n int) {
	if err := db.QueryRow(query, args...).Scan(&n); err != nil {
		panic(err)
	}
	return n
}

func main() {
	db := open(users)
	defer db.Close()
	input := "x' OR '1'='1"

	fmt.Println(count(db, "SELECT COUNT(*) FROM users WHERE name = '"+input+"'")) // injected
	fmt.Println(count(db, "SELECT COUNT(*) FROM users WHERE name = ?", input))    // just a value
}

// open creates an in-memory database. One connection: every ":memory:"
// connection would otherwise get its own empty database.
func open(setup string) *sql.DB {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	db.SetMaxOpenConns(1)
	if _, err := db.Exec(setup); err != nil {
		panic(err)
	}
	return db
}

const users = `
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT NOT NULL, city TEXT);
INSERT INTO users (name, city) VALUES ('Ann', 'Oslo'), ('Bob', NULL);`
```

```console
$ go run .
2
0
```

## When to use and when not

| Task | Means |
|---|---|
| Simple queries, full control | `database/sql` |
| PostgreSQL and its features | `pgx` |
| Typed code from SQL | `sqlc` |
| Object mapping | GORM, ent |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | queries, NULL, injection |
| [2. Advanced theory](advanced.en.md) | transactions, the pool, context |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 13-databases level 5` |
| 6. Tests | not created yet — `/learn golang 13-databases level 6` |

## Related materials

- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [12 · HTTP services](../../modules/12-http-services/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md)
- [01 · database/sql (Go databases)](../../../go-databases/modules/01-database-sql/overview.en.md)
- [10 · The data access layer (Go databases)](../../../go-databases/modules/10-design/overview.en.md)
