---
title: "13 · Databases: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-08
---

# 13 · Databases: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Transactions and the connection pool.

## Transactions

`main.go`:

```go
package main

import (
	"context"
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

const accounts = `
CREATE TABLE accounts (id INTEGER PRIMARY KEY, balance INTEGER NOT NULL CHECK (balance >= 0));
INSERT INTO accounts VALUES (1, 100), (2, 0);`

// inTx runs fn in a transaction: commit on success, rollback otherwise.
func inTx(ctx context.Context, db *sql.DB, fn func(*sql.Tx) error) error {
	tx, err := db.BeginTx(ctx, nil)
	if err != nil {
		return err
	}
	defer tx.Rollback() // no effect after a successful Commit
	if err := fn(tx); err != nil {
		return err
	}
	return tx.Commit()
}

func transfer(ctx context.Context, db *sql.DB, from, to, amount int) error {
	return inTx(ctx, db, func(tx *sql.Tx) error {
		if _, err := tx.ExecContext(ctx, "UPDATE accounts SET balance = balance + ? WHERE id = ?", amount, to); err != nil {
			return fmt.Errorf("credit: %w", err)
		}
		if _, err := tx.ExecContext(ctx, "UPDATE accounts SET balance = balance - ? WHERE id = ?", amount, from); err != nil {
			return fmt.Errorf("debit: %w", err)
		}
		return nil
	})
}

func balances(db *sql.DB) (a, b int) {
	db.QueryRow("SELECT balance FROM accounts WHERE id = 1").Scan(&a)
	db.QueryRow("SELECT balance FROM accounts WHERE id = 2").Scan(&b)
	return a, b
}

func main() {
	db := open(accounts)
	defer db.Close()
	ctx := context.Background()

	fmt.Println(transfer(ctx, db, 1, 2, 30))
	fmt.Println(balances(db))
	fmt.Println(transfer(ctx, db, 1, 2, 500) != nil)
	fmt.Println(balances(db)) // the credit was rolled back too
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
<nil>
70 30
true
70 30
```

A transaction occupies one connection until `Commit` or `Rollback`. Do not keep it open across network calls.

## Pool exhaustion

`main.go`:

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"time"

	_ "modernc.org/sqlite"
)

func try(db *sql.DB, label string) {
	ctx, cancel := context.WithTimeout(context.Background(), 100*time.Millisecond)
	defer cancel()
	var n int
	err := db.QueryRowContext(ctx, "SELECT COUNT(*) FROM users").Scan(&n)
	fmt.Println(label, n, err)
}

func main() {
	db := open(users)
	defer db.Close()

	rows, _ := db.Query("SELECT name FROM users") // holds the only connection
	fmt.Println("in use:", db.Stats().InUse)
	try(db, "rows open:")
	rows.Close()
	try(db, "rows closed:")

	tx, _ := db.Begin()
	try(db, "db inside tx:") // waits for a second connection
	tx.Rollback()
	fmt.Println("waits:", db.Stats().WaitCount)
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
in use: 1
rows open: 0 context deadline exceeded
rows closed: 2 <nil>
db inside tx: 0 context deadline exceeded
waits: 2
```

The pool here has one connection, so the problem shows immediately. With a large production pool the same code hangs only under load — which is why you always use the `Context` methods with a deadline.

## Prepared statements and context

`main.go`:

```go
package main

import (
	"context"
	"database/sql"
	"errors"
	"fmt"

	_ "modernc.org/sqlite"
)

func main() {
	db := open(users)
	defer db.Close()
	ctx := context.Background()

	stmt, err := db.PrepareContext(ctx, "INSERT INTO users (name) VALUES (?)")
	if err != nil {
		panic(err)
	}
	defer stmt.Close()
	for _, name := range []string{"Cid", "Dee"} {
		if _, err := stmt.ExecContext(ctx, name); err != nil {
			panic(err)
		}
	}
	res, _ := db.ExecContext(ctx, "UPDATE users SET city = ? WHERE city IS NULL", "Rome")
	n, _ := res.RowsAffected()
	fmt.Println("updated:", n)

	cancelled, cancel := context.WithCancel(ctx)
	cancel()
	_, err = db.ExecContext(cancelled, "DELETE FROM users")
	fmt.Println(errors.Is(err, context.Canceled))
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
updated: 3
true
```

## A database per connection

`main.go`:

```go
package main

import (
	"context"
	"database/sql"
	"fmt"

	_ "modernc.org/sqlite"
)

func main() {
	db, err := sql.Open("sqlite", ":memory:")
	if err != nil {
		panic(err)
	}
	defer db.Close()
	ctx := context.Background()

	first, _ := db.Conn(ctx)
	second, _ := db.Conn(ctx)
	_, err = first.ExecContext(ctx, "CREATE TABLE t (x)")
	fmt.Println("first:", err)
	_, err = second.ExecContext(ctx, "SELECT * FROM t")
	fmt.Println("second:", err)
}
```

```console
$ go run .
first: <nil>
second: SQL logic error: no such table: t (1)
```

This is specific to SQLite `:memory:`, but it shows the general rule: `*sql.DB` may run two statements on different connections. Anything tied to a connection (temporary tables, `SET`, session locks) goes through `db.Conn` or `tx`.

## Related materials

- [Expert theory](expert.en.md)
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
