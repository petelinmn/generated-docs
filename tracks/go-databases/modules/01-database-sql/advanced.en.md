---
title: "01 · database/sql: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Parameters and SQL injection

```go
package main

import (
	"database/sql"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func count(db *sql.DB, query string, args ...any) (n int) {
	if err := db.QueryRow(query, args...).Scan(&n); err != nil {
		fmt.Println(err)
	}
	return n
}

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	input := "x' OR '1'='1"
	unsafe := "SELECT count(*) FROM products WHERE name = '" + input + "'"
	fmt.Println("concatenated:", count(db, unsafe))
	fmt.Println("parameter:   ", count(db, "SELECT count(*) FROM products WHERE name = $1", input))
	fmt.Println("list:        ", count(db, "SELECT count(*) FROM products WHERE id = ANY($1)", []int{1, 2, 3}))
}
```

```text
concatenated: 2
parameter:    0
list:         2
```

- Concatenation turned data into part of the query: the condition became always true.
- A parameter travels separately from the text and stays a value.
- A parameter cannot set a table or column name: they are chosen from an allow list in code.
- `= ANY($1)` replaces building `IN (...)`; passing a slice is supported by the pgx driver, not by every one.

## Database errors and the Exec result

```go
package main

import (
	"database/sql"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5/pgconn"
	_ "github.com/jackc/pgx/v5/stdlib"
)

var ErrDuplicate = errors.New("already exists")

func addTag(db *sql.DB, name string) error {
	_, err := db.Exec("INSERT INTO tags (name) VALUES ($1)", name)
	if pgErr, ok := errors.AsType[*pgconn.PgError](err); ok && pgErr.Code == "23505" {
		return fmt.Errorf("tag %q: %w", name, ErrDuplicate)
	}
	return err
}

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()
	db.Exec("DROP TABLE IF EXISTS tags; CREATE TABLE tags (name text PRIMARY KEY)")

	fmt.Println(addTag(db, "green"))
	err := addTag(db, "green")
	fmt.Println(errors.Is(err, ErrDuplicate), err)

	result, _ := db.Exec("UPDATE tags SET name = name WHERE name = $1", "black")
	affected, _ := result.RowsAffected()
	fmt.Println("affected:", affected)
	_, err = result.LastInsertId()
	fmt.Println(err)
}
```

```text
<nil>
true tag "green": already exists
affected: 0
LastInsertId is not supported by this driver
```

- The PostgreSQL error code (SQLSTATE) is more reliable than parsing text.
- A driver error is translated into your own at the boundary of the access layer.
- `LastInsertId` does not work in PostgreSQL: use `RETURNING`.

## A dedicated connection and prepared statements

```go
package main

import (
	"context"
	"database/sql"
	"fmt"

	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	ctx := context.Background()
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	conn, _ := db.Conn(ctx) // one physical connection until Close
	defer conn.Close()
	conn.ExecContext(ctx, "CREATE TEMP TABLE scratch (n int)")
	conn.ExecContext(ctx, "INSERT INTO scratch VALUES (1)")

	var n int
	err := conn.QueryRowContext(ctx, "SELECT count(*) FROM scratch").Scan(&n)
	fmt.Println("same connection:", n, err)
	err = db.QueryRowContext(ctx, "SELECT count(*) FROM scratch").Scan(&n)
	fmt.Println("another one:", err)

	statement, _ := db.PrepareContext(ctx, "SELECT $1::int * 2")
	defer statement.Close()
	for i := range 3 {
		statement.QueryRowContext(ctx, i).Scan(&n)
		fmt.Print(n, " ")
	}
	fmt.Println()
}
```

```text
same connection: 1 <nil>
another one: ERROR: relation "scratch" does not exist (SQLSTATE 42P01)
0 2 4
```

- Temporary tables, `SET`, advisory locks live in a connection: `db.Conn` or a transaction is needed.
- `conn.Close` returns the connection to the pool.
- `PrepareContext` parses a query once for many calls; a `Stmt` is closed.
- pgx caches prepared statements anyway, so an explicit `Prepare` is rarely needed.

## Transactions

`db.BeginTx` holds a connection until `Commit` or `Rollback`; all queries inside go through `tx`, not through `db`. More in [module 04 of the roadmap](../../overview.en.md) and [transactions in SQL](../../../sql/modules/12-transactions-and-isolation/overview.en.md).

## Related materials

- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [PostgreSQL error codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)
