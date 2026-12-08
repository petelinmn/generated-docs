---
title: "13 · Базы данных: продвинутая теория"
lang: ru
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

# 13 · Базы данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Транзакции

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

Транзакция занимает одно соединение до `Commit` или `Rollback`. Не держите её открытой во время сетевых вызовов.

## Исчерпание пула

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

Здесь в пуле одно соединение, поэтому проблема видна сразу. В production с большим пулом тот же код зависает только под нагрузкой — поэтому всегда используйте методы с `Context` и дедлайном.

## Подготовленные запросы и контекст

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

## Своя база на каждое соединение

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

Это особенность SQLite `:memory:`, но она показывает общий принцип: `*sql.DB` может выполнить два запроса на разных соединениях. Всё, что зависит от соединения (временные таблицы, `SET`, блокировки сессии), делайте через `db.Conn` или `tx`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Шаблоны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md)

## Источники

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing a relational database](https://go.dev/doc/tutorial/database-access)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [modernc.org/sqlite](https://pkg.go.dev/modernc.org/sqlite)
