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
updated: 2026-12-08
---

# 13 · Databases: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Queries and safe parameters.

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
