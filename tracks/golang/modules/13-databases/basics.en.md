---
title: "13 · Databases: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-24
---

# 13 · Databases: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The service from [module 12](../12-http-services/basics.en.md) keeps data in memory and loses it on restart. Persistent data lives in a database and Go reaches a relational database through the package `database/sql` and a driver. The module shows queries, handling of missing values, protection from SQL injection and transactions. By the end of the module the reader can:

- connect through `database/sql` and run `Exec`, `QueryRow`, `Query`;
- handle `sql.ErrNoRows` and `NULL` values;
- pass values as parameters and not glue SQL from strings;
- run several operations in a transaction with a rollback.

## The model: a switchboard with a pool of lines

`database/sql` is a single interface to different databases; a concrete database is attached by a **driver** that registers itself through the blank import `_ "modernc.org/sqlite"`. `*sql.DB` is not one connection but a **connection pool**: the library opens and reuses connections itself. An analogy: a telephone exchange with a set of lines: a caller takes a free line and returns it after the call. A `QueryRow` query returns one row and `Query` returns a set of rows (`rows`) that must be closed to return the connection. A **query parameter** (`?` or `$1`) is passed separately from the SQL text and the database never parses it as code. A **transaction** is a group of operations applied as a whole (`Commit`) or cancelled (`Rollback`).

```mermaid
flowchart LR
  APP["handler / service"] --> DB["*sql.DB: pool"]
  DB --> C1["conn 1"]
  DB --> C2["conn 2"]
  C1 --> SQL[("SQLite / PostgreSQL")]
  C2 --> SQL
  APP -->|"BeginTx"| TX["*sql.Tx: one conn"]
  TX -->|"Commit / Rollback"| SQL
```

## Connecting and querying

The driver registers itself through the blank import `_ "modernc.org/sqlite"`. The `open` function at the end of the program creates an in-memory database; the other examples use the same one.

`main.go`:

```go
package main

import (
	"database/sql"
	"errors"
	"fmt"

	_ "modernc.org/sqlite"
)

type User struct {
	ID   int
	Name string
}

func main() {
	db := open(users)
	defer db.Close()

	res, err := db.Exec("INSERT INTO users (name) VALUES (?)", "Eve")
	if err != nil {
		panic(err)
	}
	id, _ := res.LastInsertId()
	fmt.Println("inserted id", id)

	var u User
	err = db.QueryRow("SELECT id, name FROM users WHERE id = ?", 1).Scan(&u.ID, &u.Name)
	fmt.Println(u, err)
	err = db.QueryRow("SELECT id, name FROM users WHERE id = ?", 99).Scan(&u.ID, &u.Name)
	fmt.Println("not found:", errors.Is(err, sql.ErrNoRows))

	rows, err := db.Query("SELECT id, name FROM users ORDER BY id")
	if err != nil {
		panic(err)
	}
	defer rows.Close() // returns the connection to the pool
	for rows.Next() {
		if err := rows.Scan(&u.ID, &u.Name); err != nil {
			panic(err)
		}
		fmt.Println(u.ID, u.Name)
	}
	if err := rows.Err(); err != nil { // Next also stops on errors
		panic(err)
	}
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
inserted id 3
{1 Ann} <nil>
not found: true
1 Ann
2 Bob
3 Eve
```

`sql.Open` does not necessarily connect: call `PingContext` when a service starts.

## NULL

`main.go`:

```go
package main

import (
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func main() {
	db := open(users)
	defer db.Close()
	const q = "SELECT city FROM users WHERE name = 'Bob'"

	var plain string
	fmt.Println(db.QueryRow(q).Scan(&plain))

	var null sql.Null[string]
	var ptr *string
	db.QueryRow(q).Scan(&null)
	db.QueryRow(q).Scan(&ptr)
	fmt.Println(null.Valid, ptr == nil)

	var city string
	db.QueryRow("SELECT COALESCE(city, 'unknown') FROM users WHERE name = 'Bob'").Scan(&city)
	fmt.Println(city)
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
sql: Scan error on column index 0, name "city": converting NULL to string is unsupported
false true
unknown
```

## SQL injection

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

Only values can be parameters. Table and column names cannot: take them from an allow-list. The placeholder syntax depends on the database: `?` in SQLite and MySQL, `$1` in PostgreSQL, `@name` in SQL Server.

> ⚠️ Check: Only the SQLite `?` syntax was run.

## A scenario: a money transfer in a transaction

Two operations — a debit and a credit — must either both happen or neither. A transaction serves this. The program (SQLite in memory, the driver `modernc.org/sqlite`) makes a successful transfer and a transfer with insufficient funds.

```go
package main

import (
	"context"
	"database/sql"
	"errors"
	"fmt"

	_ "modernc.org/sqlite"
)

var errInsufficient = errors.New("insufficient funds")

// transfer moves cents between accounts atomically.
func transfer(ctx context.Context, db *sql.DB, from, to string, cents int) (err error) {
	tx, err := db.BeginTx(ctx, nil)
	if err != nil {
		return err
	}
	defer func() { // roll back on any failure; harmless after Commit
		if err != nil {
			tx.Rollback()
		}
	}()

	if _, err = tx.ExecContext(ctx, "UPDATE accounts SET cents = cents - ? WHERE name = ?", cents, from); err != nil {
		return err
	}
	var left int
	if err = tx.QueryRowContext(ctx, "SELECT cents FROM accounts WHERE name = ?", from).Scan(&left); err != nil {
		return err
	}
	if left < 0 {
		return errInsufficient
	}
	if _, err = tx.ExecContext(ctx, "UPDATE accounts SET cents = cents + ? WHERE name = ?", cents, to); err != nil {
		return err
	}
	return tx.Commit()
}

func balances(db *sql.DB) string {
	rows, err := db.Query("SELECT name, cents FROM accounts ORDER BY name")
	if err != nil {
		panic(err)
	}
	defer rows.Close()
	out := ""
	for rows.Next() {
		var name string
		var cents int
		rows.Scan(&name, &cents)
		out += fmt.Sprintf("%s=%d ", name, cents)
	}
	return out
}

func main() {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	defer db.Close()
	db.SetMaxOpenConns(1)
	db.Exec(`CREATE TABLE accounts (name TEXT PRIMARY KEY, cents INTEGER NOT NULL);
	         INSERT INTO accounts VALUES ('ann', 100), ('bob', 50);`)

	ctx := context.Background()
	fmt.Println(transfer(ctx, db, "ann", "bob", 30), balances(db))
	err = transfer(ctx, db, "ann", "bob", 500)
	fmt.Println(err, errors.Is(err, errInsufficient), balances(db))
}
```

```text
<nil> ann=70 bob=80 
insufficient funds true ann=70 bob=80
```

### Walkthrough

- `BeginTx` opens a transaction and all `tx.ExecContext` and `tx.QueryRowContext` work inside it; changes are visible to others only after `Commit`.
- The first transfer of 30 cents went through: `ann=70 bob=80`.
- The second transfer of 500: after the debit the balance is negative, the function returns `errInsufficient`, the deferred function calls `Rollback` and the balances stayed the same (`ann=70 bob=80`) though the `UPDATE` had already run.
- The pattern "a named result `err` + a `defer` with a rollback" guarantees a rollback on any early `return`; `Rollback` after a successful `Commit` is harmless.
- All calls take `ctx`: cancelling the context aborts the query ([module 10](../10-synchronization-and-context/basics.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| read one row | `QueryRow` + `Scan`, a `sql.ErrNoRows` check | `Query` without closing |
| substitute a user value | a `?` / `$1` parameter | gluing a string with input |
| several dependent changes | a transaction with a rollback | separate `Exec` calls |
| a field may be `NULL` | `sql.Null[T]`, a pointer or `COALESCE` | `Scan` into a plain `string` |
| complex queries, migrations, many entities | code generation (`sqlc`) or an ORM | a manual `Scan` in every place |

Comparison with analogues: `database/sql` is closer to ADO.NET than to [EF Core](../../../csharp/modules/15-ef-core/overview.en.md): queries are written by hand and there is no ORM. Compared with the [DB-API in Python](../../../python/modules/20-databases/overview.en.md) parameters and transactions are similar. The theory of transactions is in [PostgreSQL](../../../postgresql/modules/06-transactions/overview.en.md) and access patterns in [software design](../../../software-design/modules/09-data-access-patterns/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `db.Query("SELECT * FROM ?", "users")` return?
2. Does `sql.Open("sqlite", "file:/no/such/dir/x.db")` return an error?
3. What ends up in the table if the call of `Rollback` is removed from the second transfer of the scenario?

<details>
<summary>Answers</summary>

1. A syntax error (`near "?": syntax error`): only values are passed as parameters and table and column names are not; they are taken from an allow-list.
2. No: `sql.Open` only prepares the pool and does not connect; the error appears at the first query or at `Ping`.
3. The program hangs: the transaction is not closed and the only connection of the pool is held by it so the next query (`balances`) waits for it forever and the runtime reports `all goroutines are asleep - deadlock!` (checked by running). That is why a rollback is mandatory on any early exit.

</details>

## Summary

- `database/sql` is a common interface; a driver is attached by a blank import and `*sql.DB` is a connection pool.
- `QueryRow(...).Scan` reads one row (`sql.ErrNoRows` — no row) and `Query` returns `rows`: close them and check `rows.Err()`.
- `NULL` is read into `sql.Null[T]`, into a pointer or handled in the query with `COALESCE`; `Scan` into a plain type fails with an error.
- Values are passed as parameters; table and column names cannot be parameters; the placeholder syntax depends on the database.
- A transaction: `BeginTx`, operations through `tx`, `Commit`; the rollback (`Rollback`) goes through `defer` on any error.

**Next:** how to keep a log and configure a service — `log/slog`, flags and environment variables — in [module 14](../14-logging-and-configuration/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [12 · HTTP services](../../modules/12-http-services/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md)

## Sources

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing a relational database](https://go.dev/doc/tutorial/database-access)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [modernc.org/sqlite](https://pkg.go.dev/modernc.org/sqlite)
